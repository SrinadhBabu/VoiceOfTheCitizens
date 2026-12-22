using System;
using System.Collections.Generic;
using System.IO;
namespace CivicVoice {
public sealed partial class Council {
 public int Mode=1, Difficulty=1, Unrest, Wins, Losses, Election, Week, Policy, LastVote, Strike, Ban, Recovery, Legacy, Pledge, BaseKept, Agenda, Boost, Bonus, LastBroken, LastAction=-1, LastMeeting=-1, LastPress=-1;
 public bool Defeat, Treasury, Growth;
 public int GrowthPercent {get{return Math.Max(-10,Math.Min(10,Migration/2));}}
 public string Result="No election yet", Weekly="First weekly edition pending", Decision="Council is ready", Topic="Local services";
 public readonly List<string> News=new List<string>();
 public readonly List<string> Districts=new List<string>(),Votes=new List<string>();
 public readonly List<int> Scores=new List<int>();
 public int Trade {get{return Limit(Trust/2+Approval/2-Strike*12+(Policy==1?10:0)-Unrest/4);}}
 public int Tourism {get{return Limit((Approval+Happiness)/2+Math.Min(10,Counts[1])-Unrest/3);}}
 public int Migration {get{return (Approval+Trust-110-Unrest)/5;}}
 public int Investment {get{return (Trade-50)*2;}}
 public int Balance {get{return Math.Max(-5000,Math.Min(5000,(Investment+Tourism-50+Migration*2-Unrest-(Policy==0?0:20)-Bonus*5)*Math.Min(25,Population/1000)));}}
 public int Poll {get{return Limit((Approval*3+Trust*2+Happiness)/6+MemoryVote+Boost-5*(Difficulty-1)-Unrest/5);}}
 public int Interval {get{return (Mode==0?8192:Mode==1?4096:2048)*(Population>=250000?2:1);}}
 public static int Limit(int v){return Math.Max(0,Math.Min(100,v));}
 public void Print(string topic,string title,int tone){
  Topic=topic;string line="R"+Round+"   "+title;
  News.Insert(0,line);if(News.Count>40)News.RemoveAt(40);
  Post(10,tone,title);
 }
 public readonly List<string> Complaints=new List<string>();
 public string Trending(){
  int best=0;string result=Topic;
  for(int i=0;i<Feed.Count&&i<12;i++){int n=0;
   if(Feed[i].Group=="City desk")continue;
   for(int j=i;j<Feed.Count&&j<12;j++)if(Feed[j].Group==Feed[i].Group)n++;
   if(n>best){best=n;result=Feed[i].Group;}
  }return result;
 }
 public void District(string name,int amenities,int pollution){
  Air[Districts.Count]=pollution;Complaints.Add(pollution>20?"The air needs attention. We want cleaner streets.":amenities<2?"We need more public facilities nearby.":"The local amenities make daily life easier.");Districts.Add(name);Scores.Add(Limit(Poll+Math.Min(8,amenities*2)-6-pollution/10+(Agenda==Districts.Count&&Bonus>0?8:0)));
 }
 public void ClearDistricts(){Districts.Clear();Scores.Clear();Complaints.Clear();}
 public void CheckUnrest(){
  int old=Unrest;if(Round<EmergencyUntil)Unrest=Limit(Unrest-3);
  Unrest=Limit(Unrest+(Approval<30?7+Difficulty*2:Approval<45?2:Recovery>0?-9:-4));
  if(Policy==2)Unrest=Math.Max(0,Unrest-2);
  if(Recovery>0)Recovery--;
  if(old<30&&Unrest>=30)Print("Protests","Residents gather outside City Hall for a hearing.",-1);
  if(Strike==0&&Unrest>=65){Strike=1;Print("Strike","Workers walk out. Business confidence falls.",-1);}
  if(Strike!=0&&Unrest<40){Strike=0;Print("Recovery","Workers return after the dispute.",1);}
  if(old>=30&&Unrest<30)Print("Recovery","City Hall square clears as tensions ease.",1);
  if(Broken>LastBroken){Print("Accountability","Scandal over a missed promise. Council requests answers.",-1);LastBroken=Broken;}
 }
 public int Review(DateTime date){
  CurrentYear=date.Year;int week=(int)(date.Ticks/TimeSpan.TicksPerDay/7);
  if(Election==0){Election=date.Year+4;Week=week;BaseKept=Kept;LastBroken=Broken;}
  if(date.Year>=Election){
   int adjustment=Pledge==0?0:Kept-BaseKept>=Pledge?5:-8;
   Votes.Clear();
   for(int i=0;i<Scores.Count;i++){
    int vote=Limit((VoteTotal==Scores.Count&&i<Counted?Ballots[i]:Scores[i])+adjustment);Votes.Add(Districts[i]+"   "+vote+"%   /   "+(100-vote)+"%");
   }
   LastVote=Forecast(adjustment);if(VoteTotal==Math.Max(1,Scores.Count)&&Counted>0){int total=0;for(int k=0;k<VoteTotal;k++)total+=Limit((k<Counted?Ballots[k]:Scores[k])+adjustment);LastVote=total/VoteTotal;}FinishCount();
   bool win=LastVote>50;
   if(win)Wins++;else Losses++;
   Ban=!win&&Defeat?Round+16:0;
   Legacy+=win?10:0;
   Result=date.Year+"   "+(win?"Civic List wins":"Reform wins")+"   /   "+LastVote+"% for mayor";
   Print("Election",Result+(Pledge>0?"   Pledge "+Signed(adjustment):""),win?1:-1);
   Election=date.Year+4;BaseKept=Kept;Pledge=Boost=0;
  }
  if(week<=Week)return 0;
  Week=week;
  Weekly=date.ToString("dd MMM yyyy")+"   Approval "+Approval+"%   Trust "+Trust+"%   Unrest "+Unrest;
  Print("Weekly report",Weekly,Approval>=60?1:Approval<40?-1:0);
  if(Bonus>0)Bonus--;
  return Treasury?Math.Max(-5000,Balance-CivicCost):0;
 }
 public void Act(int a){
  if(Ban>Round){Decision="Caretaker term until R"+Ban;return;}
  if(a==0){
   if(Pledge!=0){Decision="Campaign pledge already recorded.";return;}
   Pledge=2;BaseKept=Kept;Boost=3;Decision="Campaign pledge: keep two new promises before the vote.";
  }else if(a<=3){
   if(LastAction==Round){Decision="Next public action opens next round.";return;}
   if(a==3&&Strike!=0){Decision="Hearings suspended until the strike ends.";return;}if(a==1){
    if(Unrest<10){Decision="No dispute to negotiate.";return;}
    Unrest-=10;Recovery=3;Shift(-1);Decision="Settlement agreed. Approval -1, unrest -10.";
   }else if(a==2){
    if(Round-LastPress<6&&LastPress>=0){Decision="Next briefing at R"+(LastPress+6);return;}
    LastPress=Round;Shift(Trust>=50?2:-2);Decision=Trust>=50?"Press briefing reassures voters. +2":"Skeptical press challenges mayor. -2";
   }else{Trust=Limit(Trust+3);Shift(-2);Decision="Public hearing. Trust +3, approval -2.";}
   LastAction=Round;
  }else{
   if(LastMeeting>=0&&Round-LastMeeting<6){Decision="Council reconvenes at R"+(LastMeeting+6);return;}
   if(a==4){Policy=(Policy+1)%3;Decision=new[]{"Neutral budget restored.","Investment grants approved. Trade +10, ongoing cost.","Mediation funded. Unrest falls faster, ongoing cost."}[Policy];}
   else if(a==5){bool pass=(Happiness+Trust+Approval)/3>=50;if(pass)Policy=2;Shift(pass?2:-2);Decision="Mediation referendum "+(pass?"passes. +2":"fails. -2");}
   else {if(Agenda<1||Agenda>Districts.Count)return;Bonus=4;Decision="Four reviews of incentives for "+Districts[Agenda-1]+".";}
   LastMeeting=Round;
  }
  Print("City council",Decision,0);
 }
 public void Archive(BinaryWriter w){
  w.Write("M1");foreach(int v in new[]{Mode,Difficulty,Unrest,Wins,Losses,Election,Week,Policy,LastVote,Strike,Ban,Recovery,Legacy,Pledge,BaseKept,Agenda,Boost,Bonus,LastBroken,LastAction,LastMeeting,LastPress})w.Write(v);
  w.Write(Defeat);w.Write(Result);w.Write(Weekly);w.Write(Decision);w.Write(Topic);
  foreach(var list in new[]{News,Votes}){w.Write(list.Count);foreach(string line in list)w.Write(line);}
 }
 public void ReadArchive(BinaryReader r){
  if(r.ReadString()!="M1")throw new InvalidDataException();
  Mode=Num(r,0,2);Difficulty=Num(r,0,2);Unrest=Num(r,0,100);Wins=Num(r,0,10000);Losses=Num(r,0,10000);Election=Num(r,0,10004);Week=Num(r,0,600000);Policy=Num(r,0,2);LastVote=Num(r,0,100);Strike=Num(r,0,1);Ban=Num(r,0,Round+16);Recovery=Num(r,0,3);Legacy=Num(r,0,100000);Pledge=Num(r,0,2);BaseKept=Num(r,0,Kept);Agenda=Num(r,0,64);Boost=Num(r,-5,6);Bonus=Num(r,0,4);LastBroken=Num(r,0,Broken);LastAction=Num(r,-1,Round);LastMeeting=Num(r,-1,Round);LastPress=Num(r,-1,Round);
  Defeat=r.ReadBoolean();Result=r.ReadString();Weekly=r.ReadString();Decision=r.ReadString();Topic=r.ReadString();
  foreach(var list in new[]{News,Votes})for(int n=Num(r,0,64);n>0;n--)list.Add(r.ReadString());
 }
}
}





