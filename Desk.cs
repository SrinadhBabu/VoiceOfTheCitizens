using UnityEngine;
namespace CivicVoice {
public sealed partial class Panel {
 float zoom=1;
 int area;string lastHeadline;float expiry;
 static readonly string[] sections={"Gazette","Districts","Election","Council","Impact","Options"};
 static readonly string[] modes={"Eco","Balanced","Immersive"},levels={"Relaxed","Standard","Hard"};
 static readonly string[] people={"Jo / Teacher","Ari / Gardener","Lee / Firefighter","Robin / Clerk","Dev / Nurse","Sam / Social worker","Ira / Driver","Theo / Grocer","Lin / Machinist","Anya / Analyst","Alex / Reporter"};
 static readonly string[] policies={"Neutral","Trade grants","Mediation"};
 void Alerts(Council s){
  if(s.News.Count==0)return;
  if(lastHeadline!=s.News[0]){lastHeadline=s.News[0];expiry=lastHeadline.StartsWith("R"+s.Round+" ")?Time.unscaledTime+6:0;}
  if(!open&&Time.unscaledTime<expiry){
   Fill(16,118,434,74,navy);Fill(16,118,4,74,gold);
   Text(30,121,408,"BREAKING    /    "+Short(s.City),13,gold,true);
   Text(30,144,408,s.News[0],14,white,false,44);
  }
 }
 void Nav(Council s){
  for(int i=0;i<6;i++)if(Btn(20+83*i,610,81,39,sections[i],tab==5+i?mint:slate,tab==5+i?navy:white,13)){tab=5+i;page=0;confirm=0;}
  if(Btn(399,16,32,32,"-",slate,white))zoom=Mathf.Max(.75f,zoom-.1f);
  if(Btn(437,16,32,32,"+",slate,white))zoom=Mathf.Min(1.35f,zoom+.1f);
 }
 void Row(int y,string title,string body){
  Fill(20,y,496,63,slate);Text(32,y+3,470,title,13,mint,true,20);Text(32,y+23,470,body,14,white,false,38);
 }
 void Pair(int y,string a,string b,int action,Council s){
  if(Btn(20,y,244,38,a,slate,white,14))s.Act(action);
  if(Btn(272,y,244,38,b,slate,white,14))s.Act(action+1);
 }
 void Desk(Council s){
  if(tab==5){
   Text(22,219,355,Short(s.City)+"   /   The Gazette",17,gold,true);
   int n=Mathf.Max(1,(s.News.Count+2)/3);
   if(Btn(388,218,32,28,"<",slate,white))page=Mathf.Max(0,page-1);
   Text(427,219,54,(page+1)+"/"+n,14,muted);
   if(Btn(484,218,32,28,">",slate,white))page=Mathf.Min(n-1,page+1);
   Text(22,248,490,"Trending   /   "+s.Trending()+"      Poll   "+s.Poll+"% for mayor",14,mint,true);
   for(int i=0;i<3&&page*3+i<s.News.Count;i++){
    int y=279+i*77;Fill(20,y,496,72,slate);Text(32,y,466,s.News[page*3+i],15,white,false,70);
   }
   if(s.News.Count==0)Text(22,300,480,"Waiting for the first story.",15,muted);
  }else if(tab==6){
   int count=s.Districts.Count;
   Text(22,220,485,"DISTRICT POLLS    /    "+count+" areas sampled",15,mint,true);
   if(count==0){Text(22,263,476,"Draw a city district to begin local polling.",16,muted);return;}
   area=Mathf.Clamp(area,0,count-1);
   if(Btn(20,253,48,36,"<",slate,white))area=(area+count-1)%count;
   if(Btn(468,253,48,36,">",slate,white))area=(area+1)%count;
   Text(83,256,375,Short(s.Districts[area])+"    "+s.Scores[area]+"%",17,white,true);
   Row(301,"Street interview   /   "+people[area%10],s.Complaints[area]);
   Row(370,"Last ballot   /   Civic List vs Reform",s.Votes.Count>area?s.Votes[area]:"Waiting for election day");
   if(Btn(20,442,496,35,"Propose district incentives   /   4 weekly reviews",slate,gold,14)){
    if(s.Ban<=s.Round&&(s.LastMeeting<0||s.Round-s.LastMeeting>=6))s.Agenda=area+1;s.Act(6);
   }
   Text(22,480,487,s.Decision,13,muted);
  }else if(tab==7){
   Row(221,"Election "+s.Election+"    /    Civic List "+s.Poll+"%    vs    Morgan Vale, Reform "+(100-s.Poll)+"%",s.Result);
   Row(291,"Career    /    "+s.Wins+" wins    "+s.Losses+" losses    "+(s.Legacy+s.Kept*2-s.Broken)+" legacy","Badges    "+(s.Kept>=1?"Promise keeper  ":"")+(s.Wins>=1?"Elected  ":"")+(s.Wins>=3?"Three terms":""));
   Row(361,"Campaign   /   "+(s.Pledge==0?"No pledge":(s.Kept-s.BaseKept)+" of 2 promises kept"),"Gain 3 poll points now. Keep two new promises for +5 on election day or lose 8.");
   if(Btn(20,433,496,39,"Launch campaign",slate,mint))s.Act(0);
   Text(22,480,485,s.Decision,14,muted);
  }else if(tab==8){
   Text(22,222,490,"CITY HALL   /   "+policies[s.Policy]+"    /    Unrest "+s.Unrest+"%"+(s.Strike==1?"    STRIKE":""),15,s.Unrest>=30?rose:mint,true);
   Pair(255,"Negotiate settlement","Press conference",1,s);
   Pair(301,"Public hearing","Council vote: next policy",3,s);
   if(Btn(20,349,496,36,"Hold referendum on mediation funding",slate,gold))s.Act(5);
   Row(394,"Council minutes",s.Decision);
   if(s.Unrest>=30){
    for(int j=0;j<s.Unrest/4;j++){int x=26+j*19;Fill(x,466,10,8,gold);Fill(x+2,475,6,16,rose);}
    Text(22,492,475,"Virtual demonstration outside City Hall",13,muted);
   }else Text(22,469,486,"Council votes and referendums share a six-round cooldown.",14,muted);
  }else if(tab==9){
   Row(222,"Civic forecasts   /   Model estimates","Business confidence "+s.Trade+"%     Investment "+s.Investment+"     Tourism "+s.Tourism+"%     Migration pressure "+s.Migration);
   Row(291,"Weekly budget effect   /   "+s.Balance+"   ("+(s.Treasury?"LIVE":"preview")+")","Unrest and grants cost money. Investment and tourism can offset losses. Limit 5,000 per review.");
   Row(360,"Weekly report",s.Weekly);
   if(Time.unscaledTime>until)confirm=0;
   if(Btn(20,437,496,40,s.Treasury?"Disable city budget changes":confirm==3?"Confirm real city budget changes":"Enable city budget effects for this session",slate,gold,14)){
    if(s.Treasury||confirm==3){s.Treasury=!s.Treasury;confirm=0;}else{confirm=3;until=Time.unscaledTime+8;}
   }
   if(Btn(20,481,496,33,s.Growth?"Disable migration effect ("+s.GrowthPercent+"%)":confirm==4?"Confirm household spawn speed adjustment up to 10%":"Enable migration effect for this session",slate,gold,13)){
    if(s.Growth||confirm==4){s.Growth=!s.Growth;confirm=0;}else{confirm=4;until=Time.unscaledTime+8;}
   }
  }else{
   if(Btn(20,225,496,38,"Performance    /    "+modes[s.Mode],slate,mint))s.Mode=(s.Mode+1)%3;
   Text(22,268,488,"One review per "+s.Interval+" simulation updates. Slower above 250k.",14,muted);
   if(Btn(20,302,496,38,"Election difficulty    /    "+levels[s.Difficulty],slate,white))s.Difficulty=(s.Difficulty+1)%3;
   if(Btn(20,350,496,38,"Defeat locks council for 16 rounds    /    "+(s.Defeat?"On":"Off"),slate,white))s.Defeat=!s.Defeat;
   Row(399,"Weekly local history shared by city name   /   League",league);
   League(s);
  }
 }
}
}



