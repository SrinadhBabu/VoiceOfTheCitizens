using System;
using System.IO;
using CivicVoice;
class ThreadTests{
 static int count;
 static void Check(bool b){if(!b)throw new Exception("Failed check "+(count+1));count++;}
 static void Main(){
  var c=new Council();int[] n={4,4,4,4,4,0};c.Identify("Brightwater");c.Tick(1100,70,60,n);
  var p=c.Feed[0];p.Vote(1);Check(p.Likes==1);p.Vote(-1);Check(p.Likes==0&&p.Dislikes==1);p.Vote(-1);Check(p.Dislikes==0);
  c.Tick(1100,70,60,n);Check(p.Replies.Count==1&&p.Up+p.Down>0);
  Check(!p.Comment(10,5,"invalid")&&!p.Comment(10,-1," ")&&!p.Comment(10,-1,new string('x',81)));
  Check(p.Comment(10,0,"We will discuss this at the hearing."));
  c.Tick(1100,70,60,n);Check(p.Replies[2].Parent==1&&p.Replies[2].Author==p.Replies[0].Author);
  for(int j=0;j<20;j++)p.Comment(10,-1,"local");Check(p.Replies.Count==10);
  p.Vote(1);c.Review(new DateTime(2026,1,1));c.District("North",4,0);c.District("South",0,30);c.Act(0);
  int forecast=c.Forecast(-8);c.Review(new DateTime(2030,1,1));Check(c.LastVote==forecast&&c.Votes.Count==2);
  string root=Path.Combine(Path.GetTempPath(),Guid.NewGuid().ToString("N"));
  try{
   Check(c.Store(root));var d=c.Restore(root);Check(d!=c&&d.CurrentYear==2030);
   var q=d.Feed[d.Feed.Count-1];Check(q.Mine==1&&q.Replies.Count==10&&q.Replies[2].Parent==1);
   for(int i=0;i<50;i++)d.Print("Update","New story",1);
   Check(d.Feed.Count==36&&!d.Feed.Contains(q)&&d.Feed[0].Mine==0);
   Console.WriteLine(count+" discussion and forecast checks passed");
  }finally{File.Delete(c.FileFor(root));Directory.Delete(Path.GetDirectoryName(c.FileFor(root)));Directory.Delete(root);}
 }
}
