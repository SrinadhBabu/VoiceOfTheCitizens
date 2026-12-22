using System;
using System.IO;
using CivicVoice;
class CityTests{
 static int checks;
 static void Check(bool x){if(!x)throw new Exception("Failure "+checks);checks++;}
 static void Main(){
  for(int i=0;i<=16;i++){Check(Council.SiteShare(i,true,true)+Council.SiteShare(i,true,false)==i);Check(Council.SiteShare(i,false,true)==i);}
  var c=new Council{Population=10000,Round=10,Approval=20,Unrest=72,Trust=20,Pending=1,Policy=1,Broken=1};
  c.CivicCycle();Check(c.RecallAt==14&&c.Inquiry==16&&c.Signatures>0);
  c.Action20(1);Check(!c.BlockWindow(30));c.Action20(2);Check(c.Inquiry==0&&c.Trust==24);
  c.Action20(4);c.Action20(5);Check(c.PressUntil==0&&c.Trust==26);
  c.Round=14;c.CivicCycle();Check(c.Losses==1&&c.Ban==22&&c.HistoryVotes.Count==1);
  c.Round=24;c.Approval=90;c.Trust=90;c.Health=90;c.Happiness=90;c.Unrest=0;c.Action20(0);Check(c.Policy==2);
  c.Kept=1;c.Resolved=1;c.CivicCycle();Check(c.Celebrating);
  c.Election=2030;c.CurrentYear=2029;for(int i=0;i<6;i++)c.District("D"+i,4,0);
  c.CountVotes(10);Check(c.Counted==2);c.CountVotes(11);Check(c.Counted==4);c.CountVotes(12);Check(c.Counted==6);
  int score=c.CountSum/6;c.Scores[0]=0;c.Review(new DateTime(2030,1,1));Check(c.LastVote==score&&c.Counted==0);
  c.Figures=false;c.Closures=false;c.Alerts=false;c.RecallEnabled=false;
  string root=Path.Combine(Path.GetTempPath(),Guid.NewGuid().ToString());
  Check(c.Store(root));var copy=new Council().Restore(root);Check(copy.Round==c.Round&&copy.HistoryVotes.Count==2&&!copy.Figures&&!copy.Alerts&&!copy.Closures&&!copy.RecallEnabled);
  File.Delete(c.FileFor(root));Directory.Delete(Path.GetDirectoryName(c.FileFor(root)));Directory.Delete(root);
  var p=new Council{Round=2,Approval=15,Unrest=80};p.CivicCycle();p.Approval=50;p.Round++;p.CivicCycle();Check(p.RecallAt==0&&p.Losses==0);
  for(int i=0;i<10000;i++){p.Round++;p.CivicCycle();}Check(p.Tension.Count==24);
  Console.WriteLine(checks+" Living City checks passed");
 }
}
