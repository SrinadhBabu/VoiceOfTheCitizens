using System;
using System.Text;
using Colossal.UI.Binding;
namespace CivicVoice {
public partial class Message {
 public static readonly string[] Authors={"Jo","Ari","Lee","Robin","Dev","Sam","Ira","Theo","Lin","Anya","Mayor"};
 public void Arrive(Council s){
  if(Up==0){Up=1+(Body.Length+Turn)%4;Down=Math.Max(Down,(Turn+Body.Length)%3);}
  if(Replies.Count>0)return;
  var seen=s.RecentLines();
  int a=(Turn+Body.Length)%10;
  Respond(a,-1,false,seen);Respond((a+3)%10,0,false,seen);
 }
 public bool Send(Council s,int parent,string body){
  if(Replies.Count>=9||!Comment(10,parent,body))return false;
  s.Answer30(this,parent,body.Trim());return true;
 }
}
public sealed partial class Council {
 public System.Collections.Generic.HashSet<string> RecentLines(){
  var seen=new System.Collections.Generic.HashSet<string>();
  for(int i=0;i<Feed.Count&&i<8;i++)foreach(var r in Feed[i].Replies)seen.Add(r.Text);return seen;
 }
}
public partial class CityTalkBindings:Game.UI.UISystemBase {
 ValueBinding<string> threads;
 protected override void OnCreate(){
  base.OnCreate();
  AddBinding(threads=new ValueBinding<string>("civicVoice30","threads",""));
  AddBinding(new TriggerBinding<string>("civicVoice30","act",Act));
 }
 void Act(string line){World.GetExistingSystemManaged<CouncilSystem>()?.React30(line);}
 protected override void OnUpdate(){
  base.OnUpdate();
  var system=World.GetExistingSystemManaged<CouncilSystem>();
  threads.Update(system==null?"":system.Payload30());
 }
}
public partial class CouncilSystem {
 bool dirty30=true;
 string cached30="";
 static string Key30(Entry e){return e.id.Index+":"+e.id.Version;}
 public string Payload30(){
  if(panel==null||shown.Count==0)return "";
  if(!dirty30)return cached30;
  dirty30=false;var b=new StringBuilder();
  foreach(var e in shown){
   var p=e.post;if(!panel.State.Feed.Contains(p))continue;
   b.Append(Key30(e)).Append('|').Append(p.Dislikes).Append('|').Append(p.Mine).Append('|').Append(panel.State.Districts.Contains(p.Place)?1:0);
   foreach(var r in p.Replies){
    b.Append('|').Append(Message.Authors[r.Author]);
    if(r.Parent>=0)b.Append(" to ").Append(Message.Authors[p.Replies[r.Parent].Author]).Append(" #").Append(r.Parent+1);
    b.Append(": ").Append(r.Text.Replace('|','/').Replace('\n',' ').Replace('\r',' '));
   }
   b.Append('\n');
  }
  return cached30=b.ToString();
 }
 public void React30(string line){
  if(panel==null||string.IsNullOrEmpty(line)||line.Length>150)return;
  var args=line.Split(new[]{'|'},4);if(args.Length<2)return;
  foreach(var e in shown){
   if(Key30(e)!=args[0]||!EntityManager.Exists(e.id)||!panel.State.Feed.Contains(e.post))continue;
   var p=e.post;
   if(args[1]=="down")p.Vote(-1);
   else if(args[1]=="map")panel.Locate30(p.Place);
   else if(args[1]=="reply"&&args.Length==4&&int.TryParse(args[2],out int parent))p.Send(panel.State,parent,args[3]);
   dirty30=true;lastPump=-1000;outgoing.RefreshReplies();break;
  }
 }
}
}
