using System;
using CivicVoice;
class Stress {
 static void Main(){
 var r=new Random(101); var s=new Council();int[] n=new int[6];int count=0;
 for(int i=0;i<100000;i++){
 for(int j=0;j<6;j++) n[j]=r.Next(j==5?250:32);
 s.Tick(r.Next(1,150000),60,70,n);
 s.TaxReview(new int[]{r.Next(-10,31),r.Next(31),r.Next(31),r.Next(31)});if(s.Feed.Count>36||s.Trend.Count>24||s.Trust<0||s.Trust>100)throw new Exception("Memory bounds");if(s.Pending>=0){
 int a=r.Next(4);if(a==0)s.Accept();if(a==1)s.Later();if(a==2)s.Reject();
 if(s.Pending>=0)count++;
 }
 if(s.Approval<0||s.Approval>100||s.Log.Count>6||s.Pending>5||s.Pending < -1||(s.Pending>=0&&(s.Remaining<1||s.Remaining>36)))throw new Exception("Invalid state");
 }
 Console.WriteLine("Passed 100000 randomized rounds, "+count+" rounds with open petitions");
 }}

