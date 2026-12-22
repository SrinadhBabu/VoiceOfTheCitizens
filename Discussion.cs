using System;
using System.IO;
using System.Collections.Generic;
namespace CivicVoice {
 public sealed class Reply {
  public int Author,Parent;
  public string Text;
 }
 public partial class Message {
  public int Up,Down,Mine;
  public readonly List<Reply> Replies=new List<Reply>();
  public int Likes {get{return Up+(Mine==1?1:0);}}
  public int Dislikes {get{return Down+(Mine==-1?1:0);}}
  public void Vote(int value){if(value==1||value==-1)Mine=Mine==value?0:value;}
  public bool Comment(int author,int parent,string text){
   if(author<0||author>10||parent< -1||parent>=Replies.Count||Replies.Count>=10||string.IsNullOrWhiteSpace(text))return false;
   text=text.Replace('\n',' ').Replace('\r',' ').Trim();
   if(text.Length>80)return false;
   Replies.Add(new Reply{Author=author,Parent=parent,Text=text});return true;
  }
}
 public sealed partial class Council {
  public int CurrentYear;
  public void Debate(){var recent=new HashSet<string>();for(int j=0;j<Feed.Count&&j<6;j++)foreach(var a in Feed[j].Replies)recent.Add(a.Text);
   for(int i=0;i<Feed.Count;i++){
    var p=Feed[i];int last=p.Replies.Count-1;
    if(last>=0&&p.Replies[last].Author==10&&last<9){
     int id=(Round+i)%10;
     if(p.Replies[last].Parent>=0)id=p.Replies[p.Replies[last].Parent].Author;
     if(id==10)id=(Round+i)%10;
     p.Respond(id,last,true,recent);continue;
    }
    p.Discuss(Round,Trust,recent);
   }
  }
  public int Forecast(int adjustment){
   if(Scores.Count==0)return Limit(Poll+adjustment);
   int sum=0;foreach(int n in Scores)sum+=Limit(n+adjustment);return sum/Scores.Count;
  }
  public void SaveThreads(BinaryWriter w){
   w.Write("T4");w.Write(LastOrder);w.Write(LastDebate);w.Write(CrowdLimit);w.Write(Adaptive);w.Write(Cause);w.Write(CurrentYear);w.Write(Feed.Count);
   foreach(var p in Feed){
    w.Write(p.Previewed);w.Write(p.Up);w.Write(p.Down);w.Write(p.Mine);w.Write(p.Replies.Count);
    foreach(var a in p.Replies){w.Write(a.Author);w.Write(a.Parent);w.Write(a.Text);}
   }
  WriteCity(w);}
  public void LoadThreads(BinaryReader r){
   string tag=r.ReadString();if(tag=="T4"){LastOrder=Num(r,-20,Round);EmergencyUntil=LastOrder+4;LastDebate=Num(r,-1,10004);CrowdLimit=Num(r,6,16);Adaptive=r.ReadBoolean();}if(tag=="T3"||tag=="T4")Cause=Num(r,0,12);else if(tag!="T2")throw new InvalidDataException();
   CurrentYear=Num(r,0,9999);Num(r,Feed.Count,Feed.Count);
   foreach(var p in Feed){
    if(tag=="T4")p.Previewed=Num(r,0,10);p.Up=Num(r,0,10000);p.Down=Num(r,0,10000);p.Mine=Num(r,-1,1);
    for(int i=Num(r,0,10);i>0;i--)if(!p.Comment(Num(r,0,10),Num(r,-1,p.Replies.Count-1),r.ReadString()))throw new InvalidDataException();
   }
   if(r.BaseStream.Position<r.BaseStream.Length)ReadCity(r);else LastKept=Kept;if(r.BaseStream.Position!=r.BaseStream.Length)throw new InvalidDataException();
  }
 }
}






