using System;
using System.IO;
using CivicVoice;
class Reactions {
 static int checks;
 static void Test(bool ok,string msg){if(!ok)throw new Exception(msg);checks++;}
 static void Main(){
  int[] n={10,10,10,10,10,0}, t={10,10,10,10};
  var c=new Council();c.Identify("São Paulo");c.Tick(5000,50,50,n);c.TaxReview(t);
  Test(c.City=="São Paulo"&&c.Approval==60,"baseline");
  t[0]=15;c.TaxReview(t);Test(c.Approval==55&&c.Feed[1].Group=="Residents","tax reaction");
  t[0]=10;c.TaxReview(t);Test(c.Approval==60,"reverse");
  for(int i=0;i<4;i++){t[i]=30;c.TaxReview(t);t[i]=20;c.TaxReview(t);t[i]=10;c.TaxReview(t);}
  Test(c.Approval==60,"no tax farming");
  n[1]++;c.Tick(5000,50,50,n);Test(c.Approval==61,"park");
  n[1]--;c.Tick(5000,50,50,n);Test(c.Approval==60,"closure");
  n[5]=55;c.Tick(5000,50,50,n);Test(c.Pending==5&&c.Approval==58,"housing");
  c.Accept();n[5]=c.Goal;c.Tick(5000,50,50,n);Test(c.Kept==1&&c.Trust==70,"kept");
  var a=new Council();a.Trust=34;a.Tick(5000,50,50,new int[6]);a.Later();Test(a.Remaining==16&&!a.Deferred,"low trust");
  a.Accept();for(int i=0;i<16;i++)a.Tick(5000,50,50,new int[6]);Test(a.Broken==1&&a.Trust==18,"miss");
  var b=new Council();b.Trust=75;b.Tick(5000,50,50,new int[6]);b.Later();Test(b.Remaining==36,"high trust");
  b.Approval=31;b.Reject();Test(!b.CanDelay&&b.Mood=="PROTEST","protest");
  b.Tick(5000,50,50,new int[6]);Test(b.Pending>=0,"early petition");b.Accept();
  int[] meet=new int[6];meet[b.Pending]=1;b.Tick(5000,50,50,meet);Test(b.CanDelay,"end protest");
  string root=Path.Combine(Path.GetTempPath(),Guid.NewGuid().ToString("N"));
  try{
   Test(c.Store(root)&&c.Store(root),"save and replace");
   var d=new Council();d.Tick(1000,70,70,n);d.Identify("Tokyo");Test(d.Restore(root)==d,"isolation");
   d.Identify("São Paulo");var e=d.Restore(root);
   Test(e!=d&&e.Trust==70&&e.Feed.Count==c.Feed.Count&&e.Population==1000&&e.Log.Count==1,"restore");
   File.WriteAllText(c.FileFor(root),"bad");Test(d.Restore(root)==d,"damaged file");
   a.Identify("東京");Test(a.Store(root)&&a.Restore(root).Broken==1,"international name");
   b.Identify("A/B");Test(b.FileFor(root)!=a.FileFor(root),"paths");
  }finally{if(Directory.Exists(root))Directory.Delete(root,true);}
  Console.WriteLine(checks+" new feature checks passed");
 }
}
