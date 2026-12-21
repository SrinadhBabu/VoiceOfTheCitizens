using System;
using System.Collections.Generic;
using System.IO;
using CivicVoice;
class LivingTests{
 static int n;
 static void Test(bool ok){if(!ok)throw new Exception("Failed "+n);n++;}
 static void Main(){
  var c=new Council();var q=new ChirpQueue();q.Watch(c.Feed,true);
  int[] counts={4,4,4,4,4,0};
  c.Tick(1000,60,70,counts);c.LivingReview();q.Watch(c.Feed,false);
  Test(q.Pending.Count>0);q.Pending.Clear();
  c.Print("Tax","The residential tax rate increased.",-1);
  var p=c.Feed[0];var authors=new HashSet<int>();var texts=new HashSet<string>();
  for(int i=1;i<=6;i++){c.Round++;c.Debate();q.Replies(c);}
  Test(p.Replies.Count==6);Test(q.Preview!=null);
  foreach(var a in p.Replies){Test(authors.Add(a.Author));Test(texts.Add(a.Text));}
  for(int i=0;i<2;i++){
   Test(p.Comment(10,0,"Please come to the next meeting."));
   c.Round++;c.Debate();var r=p.Replies[p.Replies.Count-1];
   Test(r.Author==p.Replies[0].Author&&r.Parent==p.Replies.Count-2&&texts.Add(r.Text));
  }
  q.Watch(c.Feed,true);Test(q.Preview==null&&q.Pending.Count==0);
  int before=c.Feed.Count;c.LivingReview();Test(c.Feed.Count>before);
  c.Election=2030;c.CurrentYear=2029;c.Trust=75;c.DebateMayor();int score=c.Approval;c.DebateMayor();Test(c.Approval==score);
  c.Unrest=80;c.Emergency();c.Emergency();Test(c.Unrest==65&&c.Trust==67);
  c.Mode=0;Test(c.CrowdBudget==6);c.Broken=8;Test(c.MemoryVote==-6);
  c.Jobs(10);int old=c.Approval;c.Jobs(40);Test(c.Approval==old-2);
  var buffer=new MemoryStream();c.SaveThreads(new BinaryWriter(buffer));buffer.Position=0;
  var copy=new Council{Round=c.Round};foreach(var item in c.Feed)copy.Feed.Add(new Message());
  copy.LoadThreads(new BinaryReader(buffer));Test(copy.LastDebate==2030&&copy.LastOrder==c.Round);
    var many=new Council();
  for(int j=0;j<6;j++)many.Print("Tax","Tax change "+j,-1);
  for(int j=1;j<=6;j++){many.Round=j;many.Debate();}
  foreach(var post in many.Feed){
   var unique=new HashSet<string>();
   foreach(var a in post.Replies)Test(unique.Add(a.Text));
   Test(post.Replies.Count==6);
  }
  Console.WriteLine(n+" living democracy checks passed");
 }
}

