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
  static readonly string[] feedback={"Will the next school be close enough to walk to?","I'd love a park within walking distance.","Emergency response times matter on my street.","What about the night shift in our neighborhood?","Can we get appointments closer to home?","Can families afford to stay here?","Will this change my commute?","How will small shops cover their costs?","Please include factory workers in the discussion.","How does this affect local jobs?","What does this mean for our district?"};
  public void Discuss(int round,int trust){
   int age=round-Turn;
   if(age<1||age>6)return;
   int group=Math.Max(0,Array.IndexOf(Council.Groups,Group));
   int seed=(Body.Length+group*7+Turn%97+age*13)%100;
   int support=Tone<0?100-trust:Tone>0?trust:55;
   if(seed<support)Up+=1+seed%4;else Down+=1+seed%3;
   int speaker=(group+age+seed%3)%10;
   if(speaker==group)speaker=(speaker+1)%10;
   if(age==1&&Replies.Count==0){
    string q=feedback[group];
    if(Body.Contains("   Approval "))q="Will the council explain these numbers at the next hearing?";
    else if(Body.IndexOf("tax",StringComparison.OrdinalIgnoreCase)>=0)q="How much of this will go back into services?";
    else if(Body.Contains("wins"))q="Which promise comes first in the new term?";
    else if(Body.Contains("strike")||Body.Contains("walk out"))q="When can workers meet with the council?";
    Comment(speaker,-1,q);
   }else if(age==3&&Replies.Count>0&&Replies.Count<4){
    if(speaker==Replies[0].Author)speaker=(speaker+1)%10;
    Comment(speaker,0,trust<40?"I want a deadline in writing before I believe them.":Tone<0?"Let's take this to the next hearing.":"Let's check the next weekly report together.");
   }
  }
 }
 public sealed partial class Council {
  public int CurrentYear;
  public void Debate(){
   for(int i=0;i<Feed.Count;i++){
    var p=Feed[i];int last=p.Replies.Count-1;
    if(last>=0&&p.Replies[last].Author==10&&last<9){
     int id=(Round+i)%10;
     if(p.Replies[last].Parent>=0)id=p.Replies[p.Replies[last].Parent].Author;
     if(id==10)id=(Round+i)%10;
     p.Comment(id,last,Trust>=50?"Thanks for answering, Mayor. When can we see the results?":"We heard you, Mayor. We'd like to see action this time.");
    }
    p.Discuss(Round,Trust);
   }
  }
  public int Forecast(int adjustment){
   if(Scores.Count==0)return Limit(Poll+adjustment);
   int sum=0;foreach(int n in Scores)sum+=Limit(n+adjustment);return sum/Scores.Count;
  }
  public void SaveThreads(BinaryWriter w){
   w.Write("T3");w.Write(Cause);w.Write(CurrentYear);w.Write(Feed.Count);
   foreach(var p in Feed){
    w.Write(p.Up);w.Write(p.Down);w.Write(p.Mine);w.Write(p.Replies.Count);
    foreach(var a in p.Replies){w.Write(a.Author);w.Write(a.Parent);w.Write(a.Text);}
   }
  }
  public void LoadThreads(BinaryReader r){
   string tag=r.ReadString();if(tag=="T3")Cause=Num(r,0,12);else if(tag!="T2")throw new InvalidDataException();
   CurrentYear=Num(r,0,9999);Num(r,Feed.Count,Feed.Count);
   foreach(var p in Feed){
    p.Up=Num(r,0,10000);p.Down=Num(r,0,10000);p.Mine=Num(r,-1,1);
    for(int i=Num(r,0,10);i>0;i--)if(!p.Comment(Num(r,0,10),Num(r,-1,p.Replies.Count-1),r.ReadString()))throw new InvalidDataException();
   }
   if(r.BaseStream.Position!=r.BaseStream.Length)throw new InvalidDataException();
  }
 }
}



