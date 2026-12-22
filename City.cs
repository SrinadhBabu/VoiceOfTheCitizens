using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
namespace CivicVoice {
public sealed partial class Council {
 public static readonly string[] Parties={"Green","People's","Business","Infrastructure","Citizens First"};
 public static readonly string[] Leaders={"Mira Shah","Leo Park","Ana Silva","Sam Reed","Zoe Khan"};
 public static readonly string[] Priorities={"Parks","Homes","Trade","Mobility","Health"};
 public int Bloc(int i){
  switch(i){
   case 0:return Limit(50+10*(Counts[1]-Target[1])-(Cause==6?20:0));
   case 1:return Limit(Trust-HousingStress/2);
   case 2:return Trade;
   case 3:return Limit(Approval-(Cause==7||Cause==8?25:0));
   default:return Limit((Health+Happiness)/2-Strike*15);
  }
 }
 public int Rival {get{int k=0;for(int i=1;i<5;i++)if(Bloc(i)<Bloc(k))k=i;return k;}}
 public int Signatures,PetitionStart=-1,LastEvent=-20,RecallAt,RecallLock,Inquiry,Parade,LastKept,LastViral=-10,LastSpeech=-10,PressUntil,LastInquiry,Patrol,LastMotion=-10;
 public int Counted,VoteTotal,CountSum;
 public bool Figures=true,Closures=true,Alerts=true,RecallEnabled=true;
 public double ReviewMs;
 public string Bulletin="Select an action to see its outcome.";
 public readonly List<int> Tension=new List<int>(),HistoryVotes=new List<int>(),Ballots=new List<int>();
 public int SignatureGoal {get{return Math.Max(10,Population/20);}}
 public bool Celebrating {get{return Parade>Round&&!Campaign&&Unrest<30;}}
 public string Rank {get{return Wins>=3?"Statesperson":Wins>0?"Elected mayor":Kept>=3?"Community builder":"First term";}}
 static void Push(List<int> list,int v){if(list.Count==24)list.RemoveAt(0);list.Add(v);}
 public void ReportEvent(string line,int tone){Bulletin=line;Print("City wire",line,tone);}
 public void Action20(int action){
  if(Ban>Round){Bulletin="Caretaker term until R"+Ban;return;}
  if(action==0){
   if(Round-LastMotion<6){Bulletin="Council returns at R"+(LastMotion+6);return;}
   int yes=0;for(int i=0;i<5;i++)if(Bloc(i)>=45||Alliance==i)yes++;
   LastMotion=Round;if(yes>=3){Policy=2;Unrest=Limit(Unrest-6);}
   ReportEvent("Mediation "+(yes>=3?"approved. Unrest -6.":"rejected.")+" Votes in favor "+yes+"/5.",yes>=3?1:-1);return;
  }
  if(action==1){
   if(Unrest<30||Patrol>Round){Bulletin="Police liaison requires a protest and no active talks.";return;}
   Patrol=Round+4;Unrest-=8;ReportEvent("Police liaison opens talks. Unrest -8, detour suspended for four rounds.",0);return;
  }
  if(action==2){
   if(Inquiry==0){Bulletin="No active inquiry.";return;}
   Inquiry=0;Trust=Limit(Trust+4);Shift(-1);ReportEvent("Grant records released. Trust +4, approval -1.",1);return;
  }
  if(action==3){
   if(Round-LastSpeech<6){Bulletin="Next announcement at R"+(LastSpeech+6);return;}
   LastSpeech=Round;ReportEvent("Mayor of "+City+" calls a public meeting on "+(Pending<0?Trending():Services[Pending])+".",0);return;
  }
  if(action==4){
   if(PressUntil>Round||LastPress>=0&&Round-LastPress<6){Bulletin="Finish the current briefing or wait for the next one.";return;}
   LastPress=Round;PressUntil=Round+3;ReportEvent("Gazette asks how the mayor will address "+Broken+" missed promises.",0);return;
  }
  if(action==5||action==6){
   if(PressUntil<=Round)return;
   PressUntil=0;int change=action==5?2:Kept>Broken?3:-3;
   Trust=Limit(Trust+change);if(action==5)Shift(-1);
   ReportEvent((action==5?"Mayor accepts scrutiny. Approval -1.":"Mayor defends the record.")+" Trust "+Signed(change)+".",Math.Sign(change));return;
  }
  if(action==7){
   if(!Campaign||Round-LastEvent<8){Bulletin="Rallies need a campaign year and eight rounds between events.";return;}
   LastEvent=Round;Boost=Math.Max(-5,Math.Min(6,Boost+(Trust>=50?1:-1)));
   ReportEvent("Mayor rallies against "+Leaders[Rival]+". Campaign modifier "+Signed(Boost)+".",Math.Sign(Boost));
  }
 }
 public void CivicCycle(){
  Push(Tension,Unrest);
  if(Pending<0){PetitionStart=-1;Signatures=0;}
  else{
   if(PetitionStart!=Pending){PetitionStart=Pending;Signatures=0;}
   int before=Signatures;Signatures=Math.Min(SignatureGoal,Signatures+Math.Max(1,Population/(Accepted?600:220)+Unrest/4));
   if(before<SignatureGoal&&Signatures==SignatureGoal){if(!Accepted)Unrest=Limit(Unrest+5);ReportEvent(Services[Pending]+" petition reaches "+Signatures+" signatures.",Accepted?1:-1);}
  }
  if(Strike>0&&Round%4==0){Unrest=Limit(Unrest+2);Shift(-1);ReportEvent("Service walkout delays public hearings. Approval -1, unrest +2.",-1);}if(Kept>LastKept&&Approval>=60){Parade=Round+4;ReportEvent("Residents celebrate a fulfilled promise at City Hall.",1);}
  LastKept=Kept;
  if(Inquiry>0&&Round>=Inquiry){Inquiry=0;Trust=Limit(Trust-6);ReportEvent("Grant disclosure deadline missed. Trust -6.",-1);}
  if(Policy==1&&Broken>LastInquiry&&Trust<50&&Inquiry==0){Inquiry=Round+6;LastInquiry=Broken;ReportEvent("Council investigates alleged grant favoritism. Release records by R"+Inquiry+".",-1);}
  if(PressUntil!=0&&Round>=PressUntil){PressUntil=0;Trust=Limit(Trust-2);ReportEvent("Mayor leaves the press waiting. Trust -2.",-1);}
  if(Round-LastViral>=6)for(int i=0;i<Feed.Count&&i<16;i++){
   var m=Feed[i];if(Round-m.Turn>6||m.Tone==0||m.Likes+m.Dislikes<12||m.Likes==m.Dislikes)continue;
   int d=Math.Sign(m.Likes-m.Dislikes)*m.Tone;Shift(d);LastViral=Round;
   ReportEvent("Viral "+m.Group+" post from R"+m.Turn+". Approval "+Signed(d)+".",d);break;
  }
  if(Campaign&&Round%8==2)ReportEvent(Leaders[Rival]+" challenges City Hall on "+Priorities[Rival]+".",-1);
  if(!RecallEnabled)RecallAt=0;
  else if(RecallAt==0&&Round>=RecallLock&&Approval<30&&Unrest>=65&&!Campaign){RecallAt=Round+4;ReportEvent("Recall ballot in four rounds. Restore approval to 45 to avert it.",-1);}
  else if(RecallAt>0&&(Approval>=45||Round>=RecallAt)){
   RecallAt=0;RecallLock=Round+32;
   if(Approval>=45)ReportEvent("Recall withdrawn after recovery.",1);
   else{int score=Poll;bool win=score>50;if(win)Wins++;else{Losses++;Ban=Round+8;}Push(HistoryVotes,score);ReportEvent("Recall vote "+score+"% for mayor. "+(win?"Mayor retained.":"Caretaker government for eight rounds."),win?1:-1);}
  }
 }
 public void FinishCount(){Push(HistoryVotes,LastVote);Counted=VoteTotal=CountSum=0;Ballots.Clear();RecallAt=0;RecallLock=Round+16;}
 public void CountVotes(int month){
  if(!Campaign||month<10||month>12)return;
  int n=Math.Max(1,Scores.Count);
  if(VoteTotal!=n){Ballots.Clear();Counted=CountSum=0;VoteTotal=n;}
  int until=(n*(month-9)+2)/3;
  while(Counted<until){int value=Scores.Count==0?Poll:Scores[Counted];Ballots.Add(value);CountSum+=value;Counted++;}
 }
 public void WriteCity(BinaryWriter w){
  w.Write("LC2");
  foreach(int x in new[]{Signatures,PetitionStart,LastEvent,RecallAt,RecallLock,Inquiry,Parade,LastKept,LastViral,LastSpeech,PressUntil,LastInquiry,Patrol,LastMotion})w.Write(x);
  w.Write(Figures);w.Write(Closures);w.Write(Alerts);w.Write(RecallEnabled);
  foreach(var a in new[]{Tension,HistoryVotes,Ballots}){w.Write(a.Count);foreach(int x in a)w.Write(x);}w.Write(VoteTotal);Save30(w);
 }
 public void ReadCity(BinaryReader r){
  if(r.ReadString()!="LC2")throw new InvalidDataException();
  Signatures=Num(r,0,int.MaxValue);PetitionStart=Num(r,-1,5);LastEvent=Num(r,-20,Round);RecallAt=Num(r,0,Round+4);RecallLock=Num(r,0,Round+32);Inquiry=Num(r,0,Round+6);Parade=Num(r,0,Round+4);LastKept=Num(r,0,int.MaxValue);LastViral=Num(r,-10,Round);LastSpeech=Num(r,-10,Round);PressUntil=Num(r,0,Round+3);LastInquiry=Num(r,0,int.MaxValue);Patrol=Num(r,0,Round+4);LastMotion=Num(r,-10,Round);
  Figures=r.ReadBoolean();Closures=r.ReadBoolean();Alerts=r.ReadBoolean();RecallEnabled=r.ReadBoolean();
  foreach(var a in new[]{Tension,HistoryVotes,Ballots})for(int i=Num(r,0,a==Ballots?64:24);i>0;i--)a.Add(Num(r,0,100));
  Counted=Ballots.Count;foreach(int v in Ballots)CountSum+=v;VoteTotal=Num(r,Counted,64);if(r.BaseStream.Position<r.BaseStream.Length)Load30(r);
 }
}
}
namespace CivicVoice {
public sealed partial class Panel {
 int section;
 public readonly List<Vector2> Areas=new List<Vector2>();
 void Map20(Council s){
  int n=Math.Min(Areas.Count,s.Scores.Count);
  if(n==0){Text(25,309,460,"Districts appear after the next survey.",15,muted);return;}
  var min=Areas[0];var max=min;
  for(int i=1;i<n;i++){min=Vector2.Min(min,Areas[i]);max=Vector2.Max(max,Areas[i]);}
  Fill(20,259,496,221,slate);
  for(int i=0;i<n;i++){
   int x=25+(int)(435*(Areas[i].x-min.x)/Math.Max(1f,max.x-min.x));
   int y=446-(int)(181*(Areas[i].y-min.y)/Math.Max(1f,max.y-min.y));
   int v=s.Scores[i];
   if(Btn(x,y,49,26,v+"%",Color.Lerp(rose,mint,v*.01f),navy,12)){area=i;tab=6;}
  }
  Text(23,485,490,"District centers    /    Select support to see local concerns",13,muted);
 }
 static readonly string[] pages20={"Parties","Response","Press","Career","Map","Settings"};
 void Chart20(int y,string title,System.Collections.Generic.List<int> data,UnityEngine.Color color){
  Text(23,y,490,title+(data.Count==0?"   /   No results yet":"   /   "+data[data.Count-1]+"%"),13,muted,true);
  Fill(23,y+27,490,42,slate);
  for(int i=0;i<data.Count;i++){float h=data[i]*.39f;Fill(26+i*20,y+68-h,16,h,color);}
 }
 void Hub(Council s){
  for(int i=0;i<6;i++)if(Btn(20+i*83,220,81,29,pages20[i],section==i?mint:slate,section==i?navy:white,13))section=i;
  if(section==4){Map20(s);return;}if(section==0){
   for(int i=0;i<5;i++){
    int y=254+29*i,v=s.Alliance==i?100:s.Bloc(i);
    Text(24,y,132,Council.Parties[i],14,i==s.Rival?gold:white,true);
    Text(156,y,128,Council.Leaders[i],13,muted);
    Text(284,y,92,Council.Priorities[i],13,white);
    Fill(370,y+9,87,7,slate);Fill(370,y+9,v*.87f,7,v<45?rose:mint);
    Text(464,y,49,v>=45?"Yes":"No",13,v>=45?mint:rose);
   }
   if(Btn(21,402,241,33,"Vote on mediation (3 of 5)",slate,mint,13))s.Action20(0);
   if(Btn(269,402,245,33,"Campaign rally",slate,gold,14))s.Action20(7);
   Text(22,438,490,s.Counted>0?"Early returns    "+s.Counted+" / "+s.VoteTotal+" areas    "+s.CountSum/s.Counted+"% before pledge":"Gold marks the opposition leader. Support of 45 earns a yes.",13,muted);
  }else if(section==1){
   Text(22,255,490,"Petition   /   "+(s.Pending<0?"No open request":s.Services[s.Pending]+"    "+s.Signatures+" / "+s.SignatureGoal+" signatures"),15,mint,true);
   Text(22,286,490,"Unrest "+s.Unrest+"    /    "+(s.Strike>0?"Strike • trade -12":"No strike")+"    /    "+(s.RecallAt>0?"Recall R"+s.RecallAt:"No recall"),14,white);
   Text(22,319,490,s.Patrol>s.Round?"Police talks until R"+s.Patrol:"At 30 unrest a liaison can pause closures for four rounds.",14,muted);
   if(Btn(21,354,240,36,"Police liaison  /  -8 unrest",slate,mint,14))s.Action20(1);
   if(Btn(268,354,246,36,"Emergency meeting",slate,gold,14)){s.Emergency();s.Bulletin=s.Round==s.LastOrder?"Emergency measures active.":"Needs 50 unrest and a 20-round cooldown.";}
   Text(22,401,490,"Recall starts below 30 approval at 65 unrest outside campaign season. Reach 45 approval in four rounds to cancel it.",14,muted,false,55);
  }else if(section==2){
   Text(22,256,488,s.Inquiry>0?"Grant investigation   /   deadline R"+s.Inquiry:"No active grant investigation",15,gold,true);
   if(Btn(21,287,238,33,"Release records",slate,white))s.Action20(2);
   if(Btn(268,287,246,33,"Announce public meeting",slate,mint,13))s.Action20(3);
   if(s.PressUntil>s.Round){
    Text(22,329,490,"Gazette    /    How do you explain "+s.Broken+" broken promises?",15,white,true);
    if(Btn(21,362,239,34,"Accept scrutiny",slate,mint))s.Action20(5);
    if(Btn(268,362,246,34,"Defend record",slate,gold))s.Action20(6);
   }else if(Btn(21,353,493,38,"Take a question from the Gazette",slate,mint))s.Action20(4);
   Text(22,406,490,"Answer within three rounds. Silence costs two trust.",14,muted);
  }else if(section==3){
   Text(22,253,490,s.Rank+"    /    "+s.Wins+" wins    "+s.Losses+" losses    "+s.Legacy+" legacy",15,mint,true);
   Chart20(285,"Unrest • last 24 reviews",s.Tension,rose);
   Chart20(363,"Mayor vote • elections and recalls",s.HistoryVotes,gold);
   Text(22,435,480,"Promises kept   "+s.Kept+"     /     Next election   "+s.Election,14,white);
  }else{
   if(Btn(21,258,493,31,"Performance   /   "+modes[s.Mode],slate,mint))s.Mode=(s.Mode+1)%3;
   if(Btn(21,296,240,32,"Figures   "+(s.Figures?"On":"Off"),slate,white))s.Figures=!s.Figures;
   if(Btn(268,296,246,32,"Roadblocks   "+(s.Closures?"On":"Off"),slate,white))s.Closures=!s.Closures;
   if(Btn(21,336,240,32,"Chirper   "+(s.Alerts?"On":"Off"),slate,white))s.Alerts=!s.Alerts;
   if(Btn(268,336,246,32,"Recalls   "+(s.RecallEnabled?"On":"Off"),slate,white))s.RecallEnabled=!s.RecallEnabled;
   Text(22,380,489,"Last review "+s.ReviewMs.ToString("F2")+" ms    /    "+s.Interval+" ticks    /    "+(crowd.Count+(Branch==null?0:Branch.crowd.Count))+" pooled figures",14,white);
   Text(22,412,490,"Chirper   "+s.Delivery+"    /    Crowd limit "+s.CrowdBudget,13,muted);
  }
  Fill(20,465,496,51,slate);Text(29,466,474,s.Bulletin,13,white,false,48);
 }
}
}
