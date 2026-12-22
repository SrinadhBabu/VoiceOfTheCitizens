using System;
using System.Collections.Generic;
using System.IO;
namespace CivicVoice {
public partial class Message { public string Place=""; }
public sealed partial class Council {
 public static readonly string[] CampaignNames={"Safer school routes","Rent relief","Clean air zone","More bus service","Accessible clinics"};
 public static readonly string[] Tags={"SchoolRun","Homes","CleanAir","BetterBuses","Care"};
 public static readonly string[] Beats={"class sizes","tenant protection","industrial emissions","late buses","clinic queues"};
 static readonly string[] Reports={
 "Students gathered after class to discuss {0}. Will the mayor join us?",
 "Our residents' association is collecting signatures on {0}.",
 "From the shop floor, {0} looks very different. Who pays?",
 "I asked three neighbours about {0}. Nobody knew the deadline.",
 "Pensioners deserve a say on {0}. Can we meet before dark?",
 "At the town meeting, two families asked for figures on {0}.",
 "I'd vote for a pilot on {0} before spending citywide.",
 "Our night shift missed the hearing on {0}. Please publish the minutes.",
 "Local dispatch • The next council vote could change {0}.",
 "Can we walk the neighborhood together and talk about {0}?",
 "Parents have been comparing notes about {0} since Monday.",
 "I cover this district. What did City Hall actually spend on {0}?"};
 static readonly string[] Angles={"What changed?","Any witnesses?","Who agrees?","Show us the numbers.","Let's vote.","Tell us your story."};
 public readonly int[] Affinity=new int[10],Mentions=new int[10],Mandates=new int[5];
 public readonly string[] LastAnswer=new string[10],Diary=new string[10];
 public readonly int[] DelegateVote=new int[64],Delegates=new int[64],Air=new int[64],Means=new int[64],Land=new int[64],PriorLand=new int[64];
 public readonly bool[] Gentrifying=new bool[64];
 public int FestivalArea=-1; public int Period=5,Issue,FocusArea,LastSurvey=-20,LastBallot=-20,ConsultEnd,ConsultIssue,ProjectEnd,Project=-1,GrantEnd,Grant=-1,Alliance=-1,LastCoalition=-20;
 public int RumorEnd,MemorialEnd,DisasterCount,LastDisaster=-30,ProtestAge,Hardship,TaxStress,LastDispatch=-20,LastEvent30=-20,Dispatches,EventIndex,LastFestival=-40,LastDelegateYear=-1,HumanTrips,HomeTrips;
 public bool General,Overlay,Travel,Police,Economy,SlowTransit,CrimeImpact;
 public string CityIdentity="New settlement",Update30="Choose a proposal to start a consultation.",Lead="Waiting for a district survey",NativeStatus="Optional effects off";
 public readonly List<string> Inbox=new List<string>();
 public readonly List<string> Origins=new List<string>();
 public bool Memorial {get{return MemorialEnd>Round;}}
 public bool Assembly {get{return Unrest>=30||Campaign||Celebrating||Memorial;}}
 public string DistrictName(int i){return i>=0&&i<Districts.Count?Districts[i]:City;}
 public void Bulletin30(string line,int tone,int area=-1){
  Update30=line;Inbox.Insert(0,"R"+Round+"  "+line);Origins.Insert(0,area<0?"":DistrictName(area));
  if(Inbox.Count>20){Inbox.RemoveAt(20);Origins.RemoveAt(20);}
  ReportEvent(line,tone);Feed[0].Place=Origins[0];
 }
 public static string Dispatch(int k,int id){return string.Format(Reports[id%12],Beats[k])+" "+Angles[id/12%6]+" #"+Tags[k];}
 public int Survey(int k){
  int local=Scores.Count==0?Poll:Scores[Math.Min(FocusArea,Scores.Count-1)];
  int need=k==0?Target[0]-Counts[0]:k==1?HousingStress/5:k==2?Air[FocusArea]/3:k==3?(Cause==7||Cause==8?18:0):Target[4]-Counts[4];
  return Limit(22+(local+Trust)/4+Math.Min(28,Math.Max(-12,need))+Math.Min(6,Mandates[k])+(Alliance==Partner(k)?6:0));
 }
 public static int Partner(int k){return k==0?4:k==2?0:k==4?4:k;}
 public int Proposal {get{int best=0;for(int i=1;i<5;i++)if(Survey(i)>Survey(best))best=i;return best;}}
 public void Decision30(int a){
  if(Ban>Round){Update30="Caretaker council until R"+Ban;return;}
  int v=Survey(Issue);string plan=CampaignNames[Issue];
  switch(a){
   case 0:
    if(Round-LastSurvey<3){Update30="Next survey at R"+(LastSurvey+3);return;}
    LastSurvey=Round;Bulletin30("Survey • "+plan+" has "+v+"% support.",0,FocusArea);break;
   case 1:
    if(ConsultEnd!=0){Update30="A hearing is open until R"+ConsultEnd;return;}
    ConsultEnd=Round+3;ConsultIssue=Issue;Bulletin30("Public consultation on "+plan+" closes R"+ConsultEnd+".",0,FocusArea);break;
   case 2:
    if(ConsultEnd!=0||Round-LastBallot<8){Update30="Finish the hearing and allow eight rounds between ballots.";return;}
    LastBallot=Round;bool pass=v>50;
    if(pass){Project=Issue;ProjectEnd=Round+8;Trust=Limit(Trust+2);}else Shift(-2);
    Bulletin30(plan+" "+(pass?"passes":"fails")+" at "+v+"% of simulated votes.",pass?1:-1,FocusArea);break;
   case 3:
    if(GrantEnd>Round){Update30="Grant active until R"+GrantEnd;return;}
    Grant=Proposal;GrantEnd=Round+8;Shift(2);Bulletin30("Residents award the civic fund to "+CampaignNames[Grant]+".",1,FocusArea);break;
   case 4:
    if(Round-LastCoalition<6){Update30="Coalition talks reopen at R"+(LastCoalition+6);return;}
    LastCoalition=Round;Alliance=Partner(Issue);Bulletin30(Parties[Alliance]+" joins the mayor on "+plan+".",1);break;
   case 5:
    if(RumorEnd==0){Update30="No open rumor.";return;}
    RumorEnd=0;Trust=Limit(Trust+3);Bulletin30("Correction • No emergency levy was approved. Trust +3.",1);break;
  }
 }
 public void Answer30(Message m,int parent,string text){
  int speaker=parent>=0&&parent<m.Replies.Count?m.Replies[parent].Author:Array.IndexOf(Groups,m.Group);
  if(speaker<0||speaker>=10)speaker=(Round+1)%10;
  LastAnswer[speaker]=text;Affinity[speaker]=Math.Min(10,Affinity[speaker]+2);
  int friend=Friend30(speaker);int kin=Kin30(speaker);Affinity[kin]=Math.Min(10,Affinity[kin]+1);Affinity[friend]=Math.Min(10,Affinity[friend]+1);
  int mayor=m.Replies.Count-1;m.Respond(speaker,mayor,true,RecentLines());if(parent<0&&m.Replies.Count<10)m.Respond(friend,mayor,true,RecentLines());
 }
 public void SelectDistrict(){
  FocusArea=0;for(int i=1;i<Scores.Count&&i<64;i++)if(Scores[i]<Scores[FocusArea])FocusArea=i;
 }
 public void Elect30(){
  if(Districts.Count==0||LastDelegateYear==CurrentYear&&PreviousCount==Districts.Count)return;PreviousCount=Districts.Count;
  LastDelegateYear=CurrentYear;Array.Clear(Mandates,0,5);
  for(int i=0;i<Districts.Count&&i<64;i++){
   int priority=Air[i]>20?2:Means[i]<0||Gentrifying[i]?1:Means[i]>0?3:(i+CurrentYear)%5;
   int runner=(priority+1+i%4)%5;
   int share=Limit(50+(Scores[i]-50)/3+(i*17+CurrentYear)%11-5+(Means[i]<0?3:0));int winner=share>50?priority:runner;DelegateVote[i]=Math.Max(share,100-share);
   Delegates[i]=winner;Mandates[winner]++;
  }
 }
 public void SocietyReview(){
  SelectDistrict();Elect30();
  int d=FocusArea;string place=DistrictName(d);
  ProtestAge=Unrest>=30?Math.Min(ProtestAge+1,1000):0;
  Hardship=Approval<30?Math.Min(Hardship+1,1000):0;
  TaxStress=Rates[1]>=18?Math.Min(TaxStress+1,1000):0;
  if(ProtestAge>=4&&ProtestAge%4==0&&Recovery==0){Unrest=Limit(Unrest+5);Bulletin30("A march from "+place+" gains support after four more rounds.",-1,d);}
  bool strike=Strike!=0&&Unrest>=75&&(HousingStress>15||Broken>Kept||Hardship>=5);
  if(strike!=General){General=strike;Bulletin30(strike?"Teachers, transport staff and nurses call a general strike.":"Joint walkout ends. Negotiations resume.",strike?-1:1,d);}
  if(General&&Round%3==0)Trust=Limit(Trust-1);
  if(ConsultEnd!=0&&Round>=ConsultEnd){ConsultEnd=0;int v=Survey(ConsultIssue);Trust=Limit(Trust+1);Bulletin30("Hearing closes • "+CampaignNames[ConsultIssue]+" polls at "+v+"%.",0,d);}
  if(ProjectEnd>Round||GrantEnd>Round)Unrest=Limit(Unrest-1);
  if(Alliance>=0&&(Trust<32||Bloc(Alliance)<25)){int lost=Alliance;Alliance=-1;Bulletin30(Parties[lost]+" withdraws support.",-1);}
  if(RumorEnd!=0&&Round>=RumorEnd){RumorEnd=0;Trust=Limit(Trust-3);Bulletin30("Unanswered levy rumor damages trust.",-1);}
  if(DisasterCount>=3&&Round-LastDisaster>=30&&DisasterCount>PreviousDisaster){LastDisaster=Round;MemorialEnd=Round+4;Bulletin30("Community vigil for households affected by fire or flooding.",0);}
  PreviousDisaster=DisasterCount;
  if(Approval>=70&&Unrest<20&&Round-LastFestival>=32&&Scores.Count>0){
   int f=Scores.IndexOf(ScoresMax());if(Scores[f]>=70){LastFestival=Round;FestivalArea=f;Parade=Round+4;Bulletin30(DistrictName(f)+" hosts a neighborhood festival.",1,f);}
  }
  CityIdentity=Broken>Kept+2?"City of dissent":Kept>=4&&Trust>=65?"City of promises kept":Wins>=2?"Civic capital":Resolved>=3?"Community builders":"New settlement";
  if(Round-LastEvent30<Period)return;
  LastEvent30=Round;int n=EventIndex++%12;
  int k=Gentrifying[d]||HousingStress>30?1:Air[d]>20?2:Cause==7||Cause==8?3:Counts[4]<Target[4]?4:n%5;
  if(n==10&&Mentions[(EventIndex*7+3)%10]>=3){Unrest=Limit(Unrest+(Approval<45?3:-2));Bulletin30("A local organizer rallies neighbors in "+place+".",Math.Sign(Approval-45),d);}if(n==0&&Trust<50&&RumorEnd==0){RumorEnd=Round+4;Bulletin30("Unverified rumor • Is a new emergency levy coming? Clarify by R"+RumorEnd+".",-1,d);}
  if(n==2&&Air[d]>20){Cause=6;Unrest=Limit(Unrest+4);Bulletin30("Clean-air campaign in "+place+" opposes more industrial pollution.",-1,d);}
  if(n==3&&Gentrifying[d]){Cause=5;Unrest=Limit(Unrest+4);Bulletin30("Rising land values in "+place+" prompt anti-displacement talks.",-1,d);}
  if(n==4){k=0;Post(0,-1,"Students ask for affordable buses to school. #SchoolRun");}
  if(n==5){k=4;Post(4,-1,"Older residents request step-free access to clinics. #Care");}
  if(n==6&&Counts[0]<Target[0]){Cause=0;Unrest=Limit(Unrest+4);Bulletin30("Teachers demonstrate for more school places.",-1,d);}
  if(n==7&&Counts[4]<Target[4]){Cause=4;Unrest=Limit(Unrest+4);Bulletin30("Clinic staff rally for more healthcare sites.",-1,d);}
  int author=(EventIndex*7+3)%10;
  string body=Dispatch(k,(EventIndex*13)%72);
  if(!string.IsNullOrEmpty(LastAnswer[author])&&EventIndex%3==0)body="Mayor, you said “"+LastAnswer[author].Substring(0,Math.Min(32,LastAnswer[author].Length))+"”. Any progress? #"+Tags[k];
  else if(n==1)body=place+" association asks for "+CampaignNames[k]+". #"+Tags[k];
  else if(n==8)body="District report • "+place+" polls at "+(Scores.Count==0?Poll:Scores[d])+"%. #"+Tags[k];
  else if(n==9)body="Housing march • "+Counts[5]+" households need shelter. #Homes";
  if(Feed.Exists(m=>m.Body==body))body=Dispatch(k,(EventIndex*13+7)%72);
  Post(author,Math.Sign(Approval-50),body);Feed[0].Place=place;Diary[author]=body;Mentions[author]++;
  int circle=Affinity[Friend30(author)]+Affinity[Kin30(author)];if(circle>1)Feed[0].Up+=2;else if(circle<0)Feed[0].Down++;if(Mentions[author]>=3){Feed[0].Up+=4;Affinity[author]=Math.Max(-10,Math.Min(10,Affinity[author]+Feed[0].Tone));}
  Lead=place+" • #"+Tags[k]+" • "+(Scores.Count==0?Poll:Scores[d])+"% support";
 }
 int PreviousDisaster,PreviousCount;
 int ScoresMax(){int max=0;foreach(int v in Scores)max=Math.Max(max,v);return max;}
 public static int Friend30(int x){return (x+1)%10;} public static int Kin30(int x){return (x+5)%10;} public int CivicCost {get{return (GrantEnd>Round?250:0)+(ProjectEnd>Round?100:0);}}
 public void Save30(BinaryWriter w){
  w.Write("LS3");foreach(int x in new[]{Period,Issue,LastSurvey,LastBallot,ConsultEnd,ConsultIssue,ProjectEnd,Project,GrantEnd,Grant,Alliance,LastCoalition,RumorEnd,MemorialEnd,LastDisaster,ProtestAge,Hardship,TaxStress,LastEvent30,EventIndex,LastFestival})w.Write(x);
  for(int i=0;i<10;i++){w.Write(Affinity[i]);w.Write(Mentions[i]);w.Write(LastAnswer[i]??"");w.Write(Diary[i]??"");}
  w.Write(Inbox.Count);for(int i=0;i<Inbox.Count;i++){w.Write(Inbox[i]);w.Write(Origins[i]);}
  foreach(var p in Feed)w.Write(p.Place??"");
 }
 public void Load30(BinaryReader r){
  if(r.ReadString()!="LS3")throw new InvalidDataException();
  Period=Num(r,2,12);Issue=Num(r,0,4);LastSurvey=Num(r,-20,Round);LastBallot=Num(r,-20,Round);ConsultEnd=Num(r,0,Round+3);ConsultIssue=Num(r,0,4);ProjectEnd=Num(r,0,Round+8);Project=Num(r,-1,4);GrantEnd=Num(r,0,Round+8);Grant=Num(r,-1,4);Alliance=Num(r,-1,4);LastCoalition=Num(r,-20,Round);RumorEnd=Num(r,0,Round+4);MemorialEnd=Num(r,0,Round+4);LastDisaster=Num(r,-30,Round);ProtestAge=Num(r,0,1000);Hardship=Num(r,0,1000);TaxStress=Num(r,0,1000);LastEvent30=Num(r,-20,Round);EventIndex=Num(r,0,100000000);LastFestival=Num(r,-40,Round);
  for(int i=0;i<10;i++){Affinity[i]=Num(r,-10,10);Mentions[i]=Num(r,0,100000000);LastAnswer[i]=r.ReadString();Diary[i]=r.ReadString();}
  for(int i=Num(r,0,20);i>0;i--){Inbox.Add(r.ReadString());Origins.Add(r.ReadString());}
  foreach(var p in Feed)p.Place=r.ReadString();
 }
}
}
