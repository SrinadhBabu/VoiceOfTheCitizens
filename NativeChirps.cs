using System.Collections.Generic;
using Unity.Entities;
using Unity.Collections;
using Game.Prefabs;
using Game.Common;
using Game.SceneFlow;
using Colossal.Localization;
using Chirp=Game.Triggers.Chirp;
using Flags=Game.Triggers.ChirpFlags;
namespace CivicVoice {
public sealed class ChirpQueue {
 public readonly List<Message> Pending=new List<Message>();
 Message head;
 public Message Preview;
 public string PreviewBody;
 int lastRound=-1; public void RefreshReplies(){lastRound=-1;}
 public void Replies(Council s){
  if(lastRound==s.Round||Preview!=null)return;
  lastRound=s.Round;
  for(int i=0;i<s.Feed.Count;i++){
   var p=s.Feed[i];int age=s.Round-p.Turn;
   if(p.Replies.Count<1)continue;bool mayor=p.Replies.Exists(r=>r.Author==10);if(!mayor&&(age<1||age>6||p.Replies.Count<2)||p.Body.Contains("   Approval "))continue;
   var a=p.Replies[p.Replies.Count-1];
   if(a.Author==10||p.Previewed>=p.Replies.Count)continue;
   if(p.Previewed>0&&p.Replies.Count-p.Previewed<3&&(a.Parent<0||p.Replies[a.Parent].Author!=10))continue;
   Preview=p;PreviewBody=Message.Authors[a.Author]+" to "+(a.Parent>=0?Message.Authors[p.Replies[a.Parent].Author]:p.Group)+" [R"+p.Turn+"] "+a.Text;
   p.Previewed=p.Replies.Count;break;
  }
 }
 public void Watch(List<Message> feed,bool reset){
  if(reset){Pending.Clear();Preview=null;lastRound=-1;}
  int end=head==null?feed.Count:feed.IndexOf(head);
  if(end<0)end=feed.Count;
  if(!reset)for(int i=end-1;i>=0;i--){
   if(feed[i].Body.Contains("   Approval "))continue;
   if(Pending.Count==8)Pending.RemoveAt(0);
   Pending.Add(feed[i]);
  }
  head=feed.Count==0?null:feed[0];
 }
}
public partial class CityTalkDelivery:Game.GameSystemBase {
 protected override void OnUpdate(){World.GetExistingSystemManaged<CouncilSystem>()?.DeliverBeforeUI();}
}
public partial class BeforeCouncilSave:Game.GameSystemBase {
 protected override void OnUpdate(){World.GetExistingSystemManaged<CouncilSystem>()?.Before30();}
}
public partial class CouncilSystem {
 EntityQuery templates,residents;
 readonly ChirpQueue outgoing=new ChirpQueue();
 Council watched;
 class Entry {public string key,body;public Entity id;public Message post;public bool liked,reply;public int mine,replyCount;}
 readonly List<Entry> shown=new List<Entry>();
 MemorySource source;string locale;
 int failures; Entity cachedTemplate;string cachedKey;
 int nextChirp,serial;
 void SetupChirps(){
  templates=GetEntityQuery(ComponentType.ReadOnly<ChirpData>(),ComponentType.ReadOnly<PrefabData>());
  residents=GetEntityQuery(ComponentType.ReadOnly<Game.Citizens.Citizen>(),ComponentType.Exclude<Deleted>(),ComponentType.Exclude<Game.Tools.Temp>());
 }
 internal void ClearChirps(){
  foreach(var e in shown)if(EntityManager.HasComponent<Chirp>(e.id))EntityManager.DestroyEntity(e.id);
  shown.Clear();
 }
 void ForgetChirps(){
  shown.Clear();lastHead=null;lastPump=-1000;watched=null;failures=0;cachedTemplate=Entity.Null;nextChirp=0;
  if(source!=null&&GameManager.instance!=null)GameManager.instance.localizationManager.RemoveSource(locale,source);
  source=null;
 }
 int lastPump=-1000,lastRound30=-1;
 internal void DeliverBeforeUI(){
  if(panel==null||suspended||panel.State.Round==0)return;
  if(ticks>=lastPump&&ticks-lastPump<64&&watched==panel.State&&outgoing.Pending.Count==0&&panel.State.Feed.Count>0&&lastHead==panel.State.Feed[0])return;
  if(ticks==lastPump&&watched==panel.State&&lastHead==(panel.State.Feed.Count==0?null:panel.State.Feed[0]))return;
  if(outgoing.Pending.Count>0&&ticks<nextChirp&&ticks>=lastPump&&ticks-lastPump<64)return;
  lastPump=ticks;lastHead=panel.State.Feed.Count>0?panel.State.Feed[0]:null;PumpChirps();
 }
 Message lastHead;
 void PumpChirps(){
  if(panel==null||failures>0&&ticks<nextChirp)return;
  try{
   var s=panel.State;if(lastRound30!=s.Round){lastRound30=s.Round;dirty30=true;}
   if(!s.Alerts){if(shown.Count>0)ClearChirps();outgoing.Watch(s.Feed,true);s.Delivery="Off";return;}if(s!=watched){ClearChirps();outgoing.Watch(s.Feed,true);watched=s;nextChirp=ticks;}
   else {outgoing.Watch(s.Feed,false);outgoing.Replies(s);}
   for(int i=shown.Count-1;i>=0;i--){
    var e=shown[i];
    if(!EntityManager.Exists(e.id)||!EntityManager.HasComponent<Chirp>(e.id)||EntityManager.HasComponent<Deleted>(e.id)){shown.RemoveAt(i);dirty30=true;continue;}
    var data=EntityManager.GetComponentData<Chirp>(e.id);
    bool liked=(data.m_Flags&Flags.Liked)!=0;
    if(liked!=e.liked){e.post.Mine=liked?1:0;dirty30=true;}if(e.post.Mine!=e.mine||e.post.Replies.Count!=e.replyCount){dirty30=true;e.mine=e.post.Mine;e.replyCount=e.post.Replies.Count;}
    e.liked=e.post.Mine==1;
    if(liked!=e.liked||data.m_Likes!=(uint)e.post.Up){
     data.m_Flags=e.liked?data.m_Flags|Flags.Liked:data.m_Flags&~Flags.Liked;
     data.m_Likes=data.m_TargetLikes=(uint)e.post.Up;
     EntityManager.SetComponentData(e.id,data);
    }
   }
   if(outgoing.Pending.Count>0)s.Delivery=outgoing.Pending.Count+" queued";bool preview=outgoing.Pending.Count==0||outgoing.Preview!=null&&serial%3==2;if(ticks<nextChirp||preview&&outgoing.Preview==null)return;
   nextChirp=ticks+(s.Mode==0?768:384);
   var msg=preview?outgoing.Preview:outgoing.Pending[0];
   if(!s.Feed.Contains(msg)){if(preview)outgoing.Preview=null;else outgoing.Pending.RemoveAt(0);return;}
   var ps=World.GetExistingSystemManaged<PrefabSystem>();
   Entity template=cachedTemplate;string key=cachedKey;if(template==Entity.Null||!EntityManager.Exists(template))
   using(var arr=templates.ToEntityArray(Allocator.Temp)){
    for(int i=0;i<arr.Length;i++){
     CitizenChirpPrefab prefab;RandomLocalization loc;
     if(ps.TryGetPrefab<CitizenChirpPrefab>(arr[i],out prefab)&&prefab.TryGet<RandomLocalization>(out loc)&&!string.IsNullOrEmpty(loc.m_LocalizationID)){
      cachedTemplate=template=arr[i];cachedKey=key=loc.m_LocalizationID;break;
     }
    }
   }
   if(template==Entity.Null){s.Delivery="No template";panel.State.Notice="No citizen chirp template found. Read CityTalk in City Hall.";return;}
   Entity sender=Entity.Null;
   using(var chunks=residents.ToArchetypeChunkArray(Allocator.Temp)){
    if(chunks.Length==0){s.Delivery="Waiting for residents";return;}
    var chunk=chunks[serial%chunks.Length];
    var handle=EntityManager.GetEntityTypeHandle();
    sender=chunk.GetNativeArray(handle)[serial%chunk.Count];
   }
   if(shown.Count>=8){
    EntityManager.DestroyEntity(shown[0].id);shown.RemoveAt(0);
   }
   var lm=GameManager.instance.localizationManager;
   int index=1700000000+(serial++%1000000);
   var dict=new Dictionary<string,string>();
   foreach(var entry in shown)dict[entry.key]=entry.body;
   msg.Arrive(s);var item=new Entry{post=msg,reply=preview,liked=msg.Mine==1,key=key+":"+index,body=("#CityTalk  "+(preview?outgoing.PreviewBody:msg.Body+"  [R"+msg.Turn+"]")).Replace("<","(").Replace(">",")").Replace("{","(").Replace("}",")")};
   dict[item.key]=item.body;
   if(source!=null)lm.RemoveSource(locale,source);
   locale=lm.activeLocaleId;source=new MemorySource(dict);lm.AddSource(locale,source);
   var frame=World.GetExistingSystemManaged<Game.Simulation.SimulationSystem>().frameIndex;
   var id=EntityManager.CreateEntity(typeof(Chirp),typeof(PrefabRef),typeof(RandomLocalizationIndex),typeof(Game.Triggers.ChirpEntity),typeof(Created));
   try{
    EntityManager.SetComponentData(id,new PrefabRef{m_Prefab=template});
    EntityManager.GetBuffer<RandomLocalizationIndex>(id).Add(new RandomLocalizationIndex(index));
    EntityManager.SetComponentData(id,new Chirp(sender,frame){m_Likes=(uint)msg.Up,m_TargetLikes=(uint)msg.Up,m_Flags=item.liked?Flags.Liked:(Flags)0,m_InactiveFrame=frame+4096});
    item.id=id;shown.Add(item);dirty30=true;failures=0;s.Delivered++;if(preview)outgoing.Preview=null;else outgoing.Pending.RemoveAt(0);s.Delivery="Created "+s.Delivered+" / "+outgoing.Pending.Count+" queued";
   }catch{EntityManager.DestroyEntity(id);throw;}
  }catch(System.Exception ex){failures++;nextChirp=ticks+System.Math.Min(8192,512*failures);panel.State.Delivery="Retry "+failures+" / "+ex.GetType().Name;if(failures==1)UnityEngine.Debug.LogException(ex);panel.State.Notice="Chirper unavailable. Read CityTalk in City Hall.";}
 }
}
}







