using System;
using System.IO;
using CivicVoice;
class MandateTests {
 static int passed;
 static void Test(bool ok,string what){if(!ok)throw new Exception(what);passed++;}
 static void Main(){
  var s=new Council();var date=new DateTime(2024,1,1);
  s.Identify("Lyon");s.Tick(500000,70,75,new int[6]);
  Test(s.Interval==8192,"large city");s.Mode=0;Test(s.Interval==16384,"eco");s.Mode=2;Test(s.Interval==4096,"immersive");
  Test(s.Review(date)==0&&s.Election==2028,"calendar");
  s.Act(0);s.Kept=s.Resolved=2;s.District("West",5,0);s.District("East",1,80);
  Test(s.Scores[0]>s.Scores[1],"local factors");s.Review(date.AddYears(4));
  Test(s.Wins==1&&s.Votes.Count==2&&s.Pledge==0&&s.Legacy==10,"election");
  s.Approval=8;s.Defeat=true;s.ClearDistricts();s.Review(date.AddYears(8));
  Test(s.Losses==1&&s.Ban>s.Round,"defeat");s.Act(4);Test(s.Policy==0,"caretaker");
  for(int i=0;i<16;i++){s.Round++;s.CheckUnrest();}
  Test(s.Strike==1&&s.Unrest==100&&s.GrowthPercent<0,"unrest");s.Act(1);Test(s.Unrest==90,"settlement");
  s.Approval=90;for(int i=0;i<20;i++){s.Round++;s.CheckUnrest();}
  Test(s.Strike==0&&s.Unrest<30,"recovery");
  s.Act(4);s.Act(5);Test(s.Policy==1,"meeting cooldown");s.Round+=6;s.Act(5);Test(s.Policy==2,"referendum");
  Test(s.Review(date.AddYears(9))==0,"preview");s.Treasury=s.Growth=true;
  Test(s.Review(date.AddYears(9).AddDays(7))!=0,"budget");Test(s.Review(date.AddYears(9).AddDays(7))==0,"duplicate charge");
  string root=Path.Combine(Path.GetTempPath(),Guid.NewGuid().ToString("N"));
  try{
   Test(s.Store(root),"write");var restored=s.Restore(root);
   Test(restored!=s&&restored.Policy==2&&restored.Wins==1&&!restored.Treasury&&!restored.Growth,"safe restore");
   s=restored;
   var timer=System.Diagnostics.Stopwatch.StartNew();
   for(int i=0;i<100000;i++){
    s.Round++;s.Approval=i%101;s.Trust=(i/2)%101;s.CheckUnrest();
    s.Review(date.AddDays(i*7));if(i%10==0)s.Act(i%7);
    if(s.News.Count>40||s.Votes.Count>64||s.Feed.Count>36||Math.Abs(s.Balance)>5000||Math.Abs(s.GrowthPercent)>10)throw new Exception("bounds");
   }
   Console.WriteLine("100000 civic reviews in "+timer.ElapsedMilliseconds+" ms, no Unity calls");
   Test(s.Store(root)&&s.Restore(root)!=s,"long career");
  }finally{foreach(string file in Directory.GetFiles(Path.GetDirectoryName(s.FileFor(root))))File.Delete(file);Directory.Delete(Path.GetDirectoryName(s.FileFor(root)));Directory.Delete(root);}
  Console.WriteLine(passed+" mandate checks passed");
 }
}

