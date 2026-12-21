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
 public void Watch(List<Message> feed,bool reset){
  if(reset)Pending.Clear();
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
public partial class BeforeCouncilSave:Game.GameSystemBase {
 protected override void OnUpdate(){World.GetExistingSystemManaged<CouncilSystem>()?.ClearChirps();}
}
public partial class CouncilSystem {
 EntityQuery templates,residents;
 readonly ChirpQueue outgoing=new ChirpQueue();
 Council watched;
 class Entry {public string key,body;public Entity id;public Message post;public bool liked;}
 readonly List<Entry> shown=new List<Entry>();
 MemorySource source;string locale;
 bool stopped;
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
  shown.Clear();watched=null;stopped=false;nextChirp=0;
  if(source!=null&&GameManager.instance!=null)GameManager.instance.localizationManager.RemoveSource(locale,source);
  source=null;
 }
 void PumpChirps(){
  if(panel==null||stopped)return;
  try{
   var s=panel.State;
   if(s!=watched){ClearChirps();outgoing.Watch(s.Feed,true);watched=s;}
   else outgoing.Watch(s.Feed,false);
   for(int i=shown.Count-1;i>=0;i--){
    var e=shown[i];
    if(!EntityManager.HasComponent<Chirp>(e.id)||EntityManager.HasComponent<Deleted>(e.id)){shown.RemoveAt(i);continue;}
    var data=EntityManager.GetComponentData<Chirp>(e.id);
    bool liked=(data.m_Flags&Flags.Liked)!=0;
    if(liked!=e.liked)e.post.Mine=liked?1:0;
    e.liked=e.post.Mine==1;
    if(liked!=e.liked||data.m_Likes!=(uint)e.post.Up){
     data.m_Flags=e.liked?Flags.Liked:(Flags)0;
     data.m_Likes=data.m_TargetLikes=(uint)e.post.Up;
     EntityManager.SetComponentData(e.id,data);
    }
   }
   if(ticks<nextChirp||outgoing.Pending.Count==0)return;
   nextChirp=ticks+1024;
   var msg=outgoing.Pending[0];
   if(!s.Feed.Contains(msg)){outgoing.Pending.RemoveAt(0);return;}
   var ps=World.GetExistingSystemManaged<PrefabSystem>();
   Entity template=Entity.Null;string key=null;
   using(var arr=templates.ToEntityArray(Allocator.Temp)){
    for(int i=0;i<arr.Length;i++){
     CitizenChirpPrefab prefab;RandomLocalization loc;
     if(ps.TryGetPrefab<CitizenChirpPrefab>(arr[i],out prefab)&&prefab.TryGet<RandomLocalization>(out loc)&&!string.IsNullOrEmpty(loc.m_LocalizationID)){
      template=arr[i];key=loc.m_LocalizationID;break;
     }
    }
   }
   if(template==Entity.Null){panel.State.Notice="No citizen chirp template found. Read CityTalk in City Hall.";return;}
   Entity sender=Entity.Null;
   using(var chunks=residents.ToArchetypeChunkArray(Allocator.Temp)){
    if(chunks.Length==0)return;
    var chunk=chunks[serial%chunks.Length];
    var handle=GetEntityTypeHandle();
    sender=chunk.GetNativeArray(handle)[serial%chunk.Count];
   }
   if(shown.Count>=8){
    EntityManager.DestroyEntity(shown[0].id);shown.RemoveAt(0);
   }
   var lm=GameManager.instance.localizationManager;
   int index=1700000000+(serial++%1000000);
   var dict=new Dictionary<string,string>();
   foreach(var entry in shown)dict[entry.key]=entry.body;
   var item=new Entry{post=msg,liked=msg.Mine==1,key=key+":"+index,body=("#CityTalk  "+msg.Body).Replace("<","(").Replace(">",")").Replace("{","(").Replace("}",")")};
   dict[item.key]=item.body;
   if(source!=null)lm.RemoveSource(locale,source);
   locale=lm.activeLocaleId;source=new MemorySource(dict);lm.AddSource(locale,source);
   var frame=World.GetExistingSystemManaged<Game.Simulation.SimulationSystem>().frameIndex;
   var id=EntityManager.CreateEntity(typeof(Chirp),typeof(PrefabRef),typeof(RandomLocalizationIndex),typeof(Game.Triggers.ChirpEntity),typeof(Created));
   try{
    EntityManager.SetComponentData(id,new PrefabRef{m_Prefab=template});
    EntityManager.GetBuffer<RandomLocalizationIndex>(id).Add(new RandomLocalizationIndex(index));
    EntityManager.SetComponentData(id,new Chirp(sender,frame){m_Likes=(uint)msg.Up,m_TargetLikes=(uint)msg.Up,m_Flags=item.liked?Flags.Liked:(Flags)0,m_InactiveFrame=frame+1});
    item.id=id;shown.Add(item);outgoing.Pending.RemoveAt(0);
   }catch{EntityManager.DestroyEntity(id);throw;}
  }catch(System.Exception ex){stopped=true;UnityEngine.Debug.LogException(ex);panel.State.Notice="Chirper unavailable. Read CityTalk in City Hall.";}
 }
}
}


