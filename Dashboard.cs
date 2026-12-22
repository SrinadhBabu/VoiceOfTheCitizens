using UnityEngine;
using System;
using Unity.Entities;
using System.Collections.Generic;
namespace CivicVoice {
public sealed partial class Panel {
 public Entity Site;
 public readonly List<Entity> Localities=new List<Entity>();
 public readonly List<Vector3> Centers=new List<Vector3>();
 public Action<Entity> Focus30;
 public void Locate30(string name){
  if(State==null||string.IsNullOrEmpty(name))return;
  int i=State.Districts.IndexOf(name);
  if(i>=0&&i<Localities.Count){Focus30?.Invoke(Localities[i]);area=i;}
 }
 int page30,profile30,inbox30,district30;
 static readonly string[] menus={"Today","Ballots","Locals","People","Inbox","Rules","Live"};
 void Draw30(Council s){
  for(int j=0;j<menus.Length;j++)if(Btn(20+j*71,220,68,29,menus[j],j==page30?mint:slate,j==page30?navy:white,12))page30=j;
  if(page30==0){
   Text(22,254,492,Short(s.City)+"   /   "+s.CityIdentity,16,gold,true);
   Text(22,281,492,s.Lead,14,white);
   Text(22,308,492,s.News.Count==0?"The Gazette • awaiting first edition":s.News[0],14,mint,true,49);
   if(Btn(22,360,235,30,HasHall?SiteName:"No active site",slate,mint,13)&&HasHall)Focus30?.Invoke(Site);
   if(Btn(265,360,248,30,Branch!=null&&Branch.HasHall?"Welfare office":"No second site",slate,mint,13)&&Branch!=null&&Branch.HasHall)Focus30?.Invoke(Branch.Site);
   if(Btn(22,398,235,32,"City overlay  "+(s.Overlay?"On":"Off"),slate,white))s.Overlay=!s.Overlay;
   if(Btn(265,398,248,32,"Election night",slate,white))page30=7;
   Text(22,435,492,s.General?"General strike in progress":s.Memorial?"Vigil in progress":"Protest duration   "+s.ProtestAge+" reviews",14,muted);
  }else if(page30==1){
   if(Btn(22,258,492,33,Council.CampaignNames[s.Issue]+"    /    Change proposal",slate,mint))s.Issue=(s.Issue+1)%5;
   if(Btn(22,298,238,33,"Poll voters",slate,white))s.Decision30(0);
   if(Btn(268,298,246,33,"Consult residents",slate,white))s.Decision30(1);
   if(Btn(22,338,238,33,"Hold referendum",slate,white))s.Decision30(2);
   if(Btn(268,338,246,33,"Fund public choice",slate,white))s.Decision30(3);
   if(Btn(22,378,238,33,"Seek party alliance",slate,white))s.Decision30(4);
   if(Btn(268,378,246,33,s.RumorEnd>0?"Correct rumor by R"+s.RumorEnd:"No rumor",slate,gold))s.Decision30(5);
   Text(22,416,490,"Weekly cost "+s.CivicCost+(s.Treasury?" live":" preview")+"   /   Ally "+(s.Alliance<0?"None":Council.Parties[s.Alliance]),14,muted);
  }else if(page30==2){
   if(s.Districts.Count==0)Text(22,270,490,"Create a district to survey local needs.",15,white);
   else{
    int n=s.Districts.Count;district30=Mathf.Clamp(district30,0,n-1);
    if(Btn(22,261,45,31,"<",slate,mint))district30=(district30+n-1)%n;
    if(Btn(467,261,45,31,">",slate,mint))district30=(district30+1)%n;
    int k=district30;
    if(Btn(73,261,388,31,s.Districts[k],slate,white))Locate30(s.Districts[k]);
    Row(300,"Annual delegate • "+Council.Leaders[Council.Partner(s.Delegates[k])]+"   "+s.DelegateVote[k]+"%",Council.CampaignNames[s.Delegates[k]]+"   /   "+s.Scores[k]+"% mayor support");
    Row(369,s.Means[k]<0?"Lower income sample":s.Means[k]>0?"Higher income sample":"Mixed or unmeasured",s.Gentrifying[k]?"Rising land values • displacement risk":s.Complaints[k]);
   }
  }else if(page30==3){
   if(Btn(22,260,492,32,people[profile30]+"   /   Next resident",slate,mint))profile30=(profile30+1)%10;
   Text(22,298,490,"Posts "+s.Mentions[profile30]+"   /   Rapport "+s.Affinity[profile30]+"   /   "+(s.Mentions[profile30]>=3?"Influencer":"Resident"),14,gold);
   Text(22,319,490,"Family   "+citizen[Council.Kin30(profile30)]+"    /    Friend   "+citizen[Council.Friend30(profile30)],12,muted);Text(22,344,490,s.Diary[profile30]??"No community dispatch yet.",14,white,false,60);
   Text(22,394,490,"Mayor's last answer   /   "+(s.LastAnswer[profile30]??"None"),14,muted,false,61);
  }else if(page30==4){
   inbox30=Mathf.Clamp(inbox30,0,Math.Max(0,(s.Inbox.Count-1)/3));
   if(Btn(22,258,235,28,"Newer",slate,mint))inbox30=Math.Max(0,inbox30-1);
   if(Btn(265,258,247,28,"Older",slate,mint)&&3*(inbox30+1)<s.Inbox.Count)inbox30++;
   for(int i=0;i<3&&3*inbox30+i<s.Inbox.Count;i++){int j=3*inbox30+i;if(Btn(22,293+54*i,490,50,s.Inbox[j],slate,white,13))Locate30(s.Origins[j]);}
   if(s.Inbox.Count==0)Text(22,304,480,"No alerts yet.",16,muted);
  }else if(page30==5){
   if(Btn(22,260,492,31,"Event spacing   /   "+s.Period+" reviews",slate,mint))s.Period=s.Period==5?10:s.Period==10?2:5;
   if(Btn(22,298,492,31,"Difficulty   /   "+levels[s.Difficulty],slate,white))s.Difficulty=(s.Difficulty+1)%3;
   if(Btn(22,336,492,31,"Performance   /   "+modes[s.Mode],slate,white))s.Mode=(s.Mode+1)%3;
   Text(22,375,492,"Frame average "+(avgFrame*1000).ToString("F1")+" ms    /    Review "+s.ReviewMs.ToString("F2")+" ms",14,mint);
   Text(22,409,492,"Adaptive crowd cap "+Math.Min(cap,s.CrowdBudget)+" across both sites",14,white);
  }else if(page30==6){
   Text(22,256,492,"Experimental • Use a copy. Changes can persist in saves.",14,rose,true);
   if(Btn(22,288,238,31,"Visitor trips "+(s.Travel?"on":"off"),slate,white))s.Travel=!s.Travel;
   if(Btn(268,288,245,31,"Patrol requests "+(s.Police?"on":"off"),slate,white))s.Police=!s.Police;
   if(Btn(22,327,238,31,"Relocation "+(s.Economy?"on":"off"),slate,white))s.Economy=!s.Economy;
   if(Btn(268,327,245,31,"Transit strike "+(s.SlowTransit?"on":"off"),slate,white))s.SlowTransit=!s.SlowTransit;
   if(Btn(22,365,238,31,"Crime pressure "+(s.CrimeImpact?"on":"off"),slate,white))s.CrimeImpact=!s.CrimeImpact;
   Text(22,404,490,s.NativeStatus,13,muted,false,51);
  }else{
   Text(22,262,490,"ELECTION NIGHT   /   "+s.Counted+" of "+s.VoteTotal+" counted",16,gold,true);
   int pct=s.Counted>0?s.CountSum/s.Counted:s.LastVote;
   Fill(22,300,490,14,rose);Fill(22,300,pct*4.9f,14,mint);
   Text(22,322,492,"Mayor "+pct+"%   /   Opposition "+(100-pct)+"%",15,white);
   for(int j=0;j<3&&j<s.Counted;j++){int k=s.Counted-1-j;Text(22,349+j*24,490,s.DistrictName(k)+"   "+s.Ballots[k]+"%",14,muted);}
   if(Btn(22,425,490,29,"Full results",slate,mint)){tab=7;ballotTab=2;}
  }
  Fill(20,462,496,53,slate);Text(28,464,478,s.Update30,13,white,false,49);
 }
 void Overlay30(float scale){
  if(!State.Overlay||Event.current.type!=EventType.Repaint)return;
  var c=Camera.main;if(c==null)return;
  for(int i=0;i<Centers.Count&&i<State.Scores.Count;i++){
   var pt=c.WorldToScreenPoint(Centers[i]);if(pt.z<=0||pt.x<0||pt.y<0||pt.y>Screen.height||pt.x>Screen.width)continue;
   bool march=State.Unrest>=30&&i==State.FocusArea;bool fair=State.Celebrating&&i==State.FestivalArea;int v=State.Scores[i];float x=pt.x/scale-55,y=(Screen.height-pt.y)/scale;
   if(march||fair){Fill(x,y-25,156,25,navy);Text(x+4,y-25,150,march?"MARCH ORIGIN":"FESTIVAL",12,gold,true);}Fill(x,y,156,27,Color.Lerp(rose,mint,v*.01f));Text(x+4,y,150,Short(State.Districts[i])+" "+v+"%",12,navy,true);
  }
 }
}
}
