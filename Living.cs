using System;
using UnityEngine;
namespace CivicVoice {
public sealed partial class Council {
 public string Delivery="Waiting for a city",Headline="Watching local conditions";
 public bool Polling;public int Jobless=-1;
 public void Jobs(int count){
  if(count<0)return;
  if(Jobless>=0&&count-Jobless>=Math.Max(10,Population/500))Signal("Jobs","Unemployment rose. Workers want a jobs hearing.",-2);
  Jobless=count;
 }
 public int Delivered,CrowdLimit=16,EmergencyUntil,LastDebate=-1,LastOrder=-20,LastPulse=-8,LastIssue=-8;
 public bool Adaptive=true;
 public int MemoryVote {get{return Math.Max(-6,Math.Min(6,Kept-2*Broken));}}
 public int HousingStress {get{return Limit(100*Math.Max(0,Counts[5]-Target[5])/Math.Max(1,Counts[5]));}}
 public bool Campaign {get{return Election>0&&CurrentYear==Election-1;}}
 public int CrowdBudget {get{return Math.Min(CrowdLimit,Mode==0?6:Mode==1?12:16);}}
 public void Broadcast(){
  if(Round<=LastPulse)return;
  LastPulse=Round;
  int i=Round%6;
  if(Districts.Count>0&&i%2==0){
   int d=Round/2%Districts.Count;
   Post(6,Math.Sign(Scores[d]-50),Districts[d]+" polls at "+Scores[d]+"%. "+Complaints[d]);return;
  }
  if(i==0)Post(10,0,City+" residents are discussing "+Trending()+". #TownHall");
  if(i==1)Post(0,0,"We have "+Counts[0]+" schools in "+City+". How far do your children travel?");
  if(i==2)Post(5,HousingStress>0?-1:0,Counts[5]+" households lack a home. Can we discuss rents? #Housing");
  if(i==3)Post(7,Trade<45?-1:1,"Local business confidence is "+Trade+"/100. What would help your shop?");
  if(i==4)Post(4,0,"Our city has "+Counts[4]+" healthcare sites. Are appointments easy to get?");
  if(i==5)Post(10,Math.Sign(MemoryVote),"The mayor has kept "+Kept+" promises and missed "+Broken+". #Accountability");
 }
 public void LivingReview(){
  if(Round==1||Round-LastPulse>=7)Broadcast();
  if(Round-LastIssue<8)return;
  LastIssue=Round;
  if(Policy==1&&Trust<35&&Broken>0){Headline="Grant inquiry opens after a missed pledge";Trust=Limit(Trust-2);Shift(-2);}else if(Broken>Kept&&Trust<40){Headline="Reporters question missed deadlines";Trust=Limit(Trust-1);}
  else if(HousingStress>=35){Headline="Housing groups demand rent relief";Cause=5;Unrest=Limit(Unrest+6);}
  else if(Strike!=0)Headline="Workers seek a settlement";
  else if(Campaign)Headline="" + Leaders[Rival]+" challenges the mayor to a debate";
  else if(Kept>Broken&&Approval>=65){Headline="Residents celebrate completed projects";Unrest=Limit(Unrest-3);}
  else return;
  string update=Headline+" in "+City+".";if(!Feed.Exists(post=>post.Body==update))Print("Local news",update,Headline.StartsWith("Residents celebrate")?1:-1);
 }
 public void DebateMayor(){
  if(!Campaign||LastDebate==Election||Ban>Round)return;
  LastDebate=Election;int delta=Trust>=50&&MemoryVote>=0?3:-3;
  Shift(delta);Print("Debate","Civic List vs Reform. Voters "+(delta>0?"back":"question")+" the mayor's record. Approval "+Signed(delta),Math.Sign(delta));
 }
 public void Emergency(){
  if(Unrest<50||Round-LastOrder<20||Ban>Round)return;
  LastOrder=Round;EmergencyUntil=Round+4;Trust=Limit(Trust-8);Unrest=Limit(Unrest-15);
  Print("Emergency","Emergency order for four rounds. Public trust falls by eight.",-1);
 }
}
public sealed partial class Panel {
 int districtPage,cap=16;float avgFrame=.016f;
 void LivePanel(Council s){
  Text(22,218,320,"CITY PULSE   /   "+s.Headline,13,mint,true,36);
  if(Btn(354,220,159,30,"Post local update",slate,white,13))s.Broadcast();
  Text(22,256,490,"Record "+SignedBallot(s.MemoryVote)+" poll pts    /    Housing pressure "+s.HousingStress+"%    /    Unrest "+s.Unrest,14,white);
  Text(22,283,490,s.Campaign?"Campaign year   /   Civic List vs Reform":"District support   /   Select a tile for details",14,gold,true);
  districtPage=Mathf.Clamp(districtPage,0,Mathf.Max(0,(s.Scores.Count-1)/12));
  for(int i=0;i<12&&districtPage*12+i<s.Scores.Count;i++){
   int j=districtPage*12+i,v=s.Scores[j];
   if(Btn(22+i%6*75,311+i/6*32,72,29,(j+1)+"  "+v+"%",Color.Lerp(rose,mint,v*.01f),navy,12)){area=j;tab=6;}
  }
  if(s.Scores.Count==0)Text(24,315,420,"Create districts to see local support.",14,muted);
  if(Btn(478,311,34,29,"<",slate,white))districtPage--;
  if(Btn(478,343,34,29,">",slate,white))districtPage++;
  bool debate=s.Campaign&&s.LastDebate!=s.Election&&s.Ban<=s.Round;
  if(Btn(22,379,217,34,debate?"Hold debate  /  +/-3 approval":"Debate in campaign year",slate,debate?mint:muted,13))s.DebateMayor();
  bool ready=s.Unrest>=50&&s.Round-s.LastOrder>=20&&s.Ban<=s.Round;
  if(Btn(245,379,268,34,ready?"Emergency  /  -15 unrest, -8 trust":s.Round<s.EmergencyUntil?"Emergency order in effect":"Order needs 50 unrest + cooldown",slate,ready?gold:muted,13))s.Emergency();
  if(Btn(22,420,155,32,"Crowd cap  "+s.CrowdLimit,slate,mint,13))s.CrowdLimit=s.CrowdLimit==16?6:s.CrowdLimit==6?10:16;
  if(Btn(183,420,155,32,"Adaptive  "+(s.Adaptive?"on":"off"),slate,mint,13))s.Adaptive=!s.Adaptive;
  if(Btn(344,420,169,32,"Negotiate / -1 approval",slate,white,13))s.Act(1);
  Text(22,457,490,"Chirper   "+s.Delivery+"    /    "+Mathf.RoundToInt(1f/avgFrame)+" FPS   /   crowd budget "+Math.Min(cap,s.CrowdBudget),13,white);
  Text(22,484,492,"Kept +1, broken -2 to polls (+/-6 max). Housing shows the share above target.",12,muted);
 }
}
}



