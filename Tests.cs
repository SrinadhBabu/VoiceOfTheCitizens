using System;
using CivicVoice;
class Checks {
 static int checks;
 static void Check(bool result,string reason){if(!result)throw new Exception(reason);checks++;}
 static void Main(){
  for(int mask=0;mask<64;mask++)for(int act=0;act<5;act++)for(int d=0;d<2;d++){
   Council c=new Council();int[] n={50,50,50,50,50,0};
   for(int k=0;k<6;k++)if((mask&(1<<k))>0)n[k]=k==5?240:1;
   c.Tick(60674,72,53,n);
   Check(c.Target[0]==14&&c.Target[1]==25&&c.Target[5]==121,"targets");
   if(mask==0){Check(c.Pending==-1,"balanced");continue;}
   int p=c.Pending;Check(p>=0&&(mask&(1<<p))>0,"selection");
   if(d==1){c.Later();c.Later();}
   Check(c.Remaining==24+d*8,"timing");
   if(act<=1){c.Accept();c.Reject();c.Later();Check(c.Accepted,"promise lock");}
   if(act==2)c.Reject();
   for(int i=0;i<24+d*8&&c.Pending>=0;i++){
    if(i==23+d*8&&(act==0||act==3))n[p]=c.Goal;
    c.Tick(60674,72,53,n);
   }
   Check(c.Pending==-1&&c.Approval==new int[]{66,54,57,62,58}[act]&&c.Log.Count==1,"final score");
  }
  Council city=new Council();var a=new int[6];city.Tick(199,0,0,a);Check(city.Pending==-1,"small town");
  for(int j=0;j<500;j++){city.Tick(200,10,10,a);city.Reject();}
  Check(city.Approval==0&&city.Log.Count==6,"limit");
  int peak=0;for(int j=0;j<500;j++){city.Tick(200,10,10,a);if(city.Pending>=0){city.Accept();a[city.Pending]=1;city.Tick(200,10,10,a);peak=Math.Max(peak,city.Approval);Array.Clear(a,0,6);}}
  Check(peak==100,"maximum");Check(city.Approval==99,"one point lost after final facility closure");Console.WriteLine(checks+" checks passed, 640 scenarios plus long-run tests");
 }
}

