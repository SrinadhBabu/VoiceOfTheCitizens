using System;
using System.Collections.Generic;
namespace CivicVoice {
public sealed partial class Council {
 public readonly string[] Services={"Schools","Parks","Fire stations","Police stations","Healthcare sites","Homeless households"};
 public readonly string[] Titles={"Open another school","Create a public park","Add a fire station","Add a police station","Expand healthcare","Reduce homelessness"};
 public readonly string[] Advice={"Build a school and let construction finish.","Build a new park. Upgrades do not add a site.","Build a fire station and let construction finish.","Build a police station and let construction finish.","Finish a new clinic or hospital.","Try zoning affordable homes near jobs and transit."};
 readonly int[] ratio={4500,2500,12000,16000,10000};
 public readonly int[] Counts=new int[6],Target=new int[6],Retry=new int[6];
 public readonly List<string> Log=new List<string>();
 public int Approval=60,Pending=-1,Remaining,Round,Goal,Start,Population,Health,Happiness,Resolved;
 public bool Accepted,Deferred;
 public string Report="Waiting for city data";
 int next;
 public void Tick(int population,int health,int happy,int[] counts){
  if(population<=0)return;
  Round++;Debate();React(counts,happy);Population=population;Health=health;Happiness=happy;
  Array.Copy(counts,Counts,6);
  for(int i=0;i<5;i++)Target[i]=1+(population-1)/ratio[i];
  Target[5]=Math.Max(10,population/500);
  if(Pending>=0){
   if(Pending==5?Counts[5]<=Goal:Counts[Pending]>=Goal){Resolved++;Close(Accepted?6:2,"Completed");return;}
   if(--Remaining<=0)Close(Accepted?-6:-2,Accepted?"Missed":"Expired");
   return;
  }
  if(Round<next&&Approval>=30)return;
  if(population<200){Report="First review at 200 residents";return;}
  double best=0;
  for(int i=0;i<6;i++){
   if(Round<Retry[i]&&Approval>=30)continue;
   double urgency=i==5?(Counts[i]-Target[i])/(double)Math.Max(1,Counts[i]):1.0-Counts[i]/(double)Target[i];
   if(urgency>best){best=urgency;Pending=i;}
  }
  if(Pending<0){Report="No new requests this round";return;}
  Start=Counts[Pending];Goal=Pending==5?Math.Max(Target[5],Start-Math.Max(1,Start/10)):Start+1;
  Remaining=Trust<35?16:Trust>=75?28:24;Accepted=Deferred=false;Report="A new petition is ready";Post(Pending,0,Titles[Pending]+". Can we count on City Hall?");
 }
 public void Accept(){if(Pending>=0&&!Accepted){Accepted=true;Post(Pending,1,"We have a promise on record. "+Titles[Pending]+".");Report="Commitment recorded";}}
 public void Later(){if(Pending>=0&&!Accepted&&!Deferred&&CanDelay){Deferred=true;Post(Pending,0,"Eight more rounds? We will be watching.");Remaining+=8;Report="Extended by 8 rounds";}}
 public void Reject(){if(Pending>=0&&!Accepted)Close(-3,"Declined");}
 void Close(int points,string reason){
  int old=Approval;Shift(points);
  int delta=Approval-old;
  Report=reason+"   "+(delta>0?"+":"")+delta+" approval";
  if(points<0){Cause=Pending;Unrest=Limit(Unrest+(Accepted?18:10));}else if(Cause==Pending){Cause=12;Unrest=Math.Max(0,Unrest-12);} Verdict(reason,delta); Log.Insert(0,"R"+Round+"   "+Services[Pending]+"   /   "+Report);
  if(Log.Count>6)Log.RemoveAt(6);
  Retry[Pending]=Round+12;next=Round+3;Pending=-1;Accepted=Deferred=false;
 }
}}





