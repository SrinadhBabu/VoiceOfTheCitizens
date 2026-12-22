using System;
using System.Collections.Generic;
namespace CivicVoice {
[Serializable] public partial class Message {
 public string Group,Body;
 public int Turn,Tone;
}
public sealed partial class Council {
 public string City="City Hall";
 public int Trust=60,Kept,Broken,Unread;
 public readonly List<Message> Feed=new List<Message>();
 public readonly List<int> Trend=new List<int>();
 public readonly int[] Rates=new int[4];
 public static readonly string[] TaxNames={"Residential","Commercial","Industrial","Office"};
 public static readonly string[] Groups={"Parents","Park visitors","Fire crews","Neighborhood watch","Patients","Housing network","Residents","Shop owners","Manufacturers","Office workers","City desk"};
 static readonly string[] Opened={"A new school! Families have another option.","A new park to explore this weekend.","Another fire station is ready for calls.","Another police station opened in town.","A new healthcare site is ready for patients."};
 static readonly string[] Lost={"We lost a school. Where will the students go?","One less park for the neighborhood.","We lost a fire station. What about response times?","One less station serving our neighborhoods.","We lost a healthcare site. Will waiting times rise?"};
 public bool CanDelay {get{return Trust>=35&&Approval>=30;}} public string Mood {get{return Approval<30?"PROTEST":Approval<50?"UNEASY":Approval<75?"STEADY":"POPULAR";}}
 bool taxesReady; int taxBalance;
 int housing=-1,baselineHappy=-1;
 public void Identify(string name){
  City=string.IsNullOrWhiteSpace(name)?"City Hall":name.Trim().Replace("\n"," ").Replace("\r"," ");
 }
 void Post(int group,int tone,string text){
  Feed.Insert(0,new Message{Group=Groups[group],Body=text,Turn=Round,Tone=tone});
  if(Feed.Count>36)Feed.RemoveAt(36);
  Unread=Math.Min(36,Unread+1);
 }
 void Shift(int delta){
  int old=Approval;Approval=Math.Min(100,Math.Max(0,Approval+delta));
  if(old>=30&&Approval<30)Post(10,-1,"Residents launch a protest. Reduce unrest below 30 to clear the square.");
  if(old<30&&Approval>=30)Post(10,1,"Approval is recovering. Residents are willing to talk again.");
 }
 public void TaxReview(int[] rates){
  int swing=0;
  for(int i=0;i<4;i++){
   if(taxesReady&&rates[i]!=Rates[i]){
    int diff=rates[i]-Rates[i];
    swing-=diff;if(diff>0)Cause=11;else if(Cause==11)Cause=12;
    Print(TaxNames[i],"Tax desk reports "+TaxNames[i]+" rate at "+rates[i]+"%.",-Math.Sign(diff));Post(6+i,-Math.Sign(diff),TaxNames[i]+" tax went from "+Rates[i]+"% to "+rates[i]+"%. "+(diff>0?"That hits our wallets.":"We have more room in the budget."));
   }
   Rates[i]=rates[i];
  }
  taxesReady=true;
  int before=taxBalance;taxBalance+=swing;Impact(Math.Max(-12,Math.Min(12,taxBalance))-Math.Max(-12,Math.Min(12,before)),"Tax changes");
  Trend.Add(Approval);if(Trend.Count>24)Trend.RemoveAt(0);
 }
 void Impact(int delta,string topic){
  if(delta==0)return;
  int old=Approval;Shift(delta);
  if(old!=Approval)Post(10,Math.Sign(delta),topic+" moved approval "+Signed(Approval-old)+" points.");
 }
 static string Signed(int v){return (v>0?"+":"")+v;}
 void React(int[] n,int happy){
  if(Population==0){
   housing=n[5];baselineHappy=happy;
   Post(10,0,"Welcome to CityTalk. We track city services, taxes and promises.");
   return;
  }
  int change=0;
  for(int i=0;i<5;i++)if(n[i]!=Counts[i]){
   int sign=Math.Sign(n[i]-Counts[i]);
   Post(i,sign,(sign>0?Opened[i]:Lost[i])+" "+Counts[i]+" to "+n[i]+".");
   if(i==4&&sign>0)Trust=Limit(Trust+2);if(i==1&&sign<0)Print("Environment","Park campaigners petition City Hall to restore green space.",-1);if(i!=Pending)change+=sign;
  }
  if(Math.Abs(n[5]-housing)>=Math.Max(10,housing/10)){
   int sign=Math.Sign(housing-n[5]);
   Post(5,sign,"Homeless households went from "+housing+" to "+n[5]+". "+(sign>0?"Progress at last.":"We need affordable homes."));
   housing=n[5];if(Pending!=5)change+=2*sign;
  }
  if(Math.Abs(happy-baselineHappy)>=5){
   int sign=Math.Sign(happy-baselineHappy);
   Post(6,sign,"City happiness moved from "+baselineHappy+" to "+happy+".");
   baselineHappy=happy;change+=sign;
  }
  Impact(Math.Max(-4,Math.Min(4,change)),"City conditions");
 }
 void Verdict(string reason,int delta){
  int step;
  string line;
  if(reason=="Completed"){
   if(Accepted){Kept++;step=10;line="A promise kept. Thank you, City Hall!";}
   else{step=4;line="Our request was met without a pledge.";}
  }else if(Accepted){Broken++;step=-16;line="Another deadline passed. We remember that promise.";}
  else if(reason=="Declined"){step=-6;line="Our petition was turned down. We want answers.";}
  else{step=-4;line="Our petition expired without a response.";}
  Trust=Math.Min(100,Math.Max(0,Trust+step));
  Post(Pending,step>0?1:-1,line+" Approval "+Signed(delta)+".");
 }
}}




