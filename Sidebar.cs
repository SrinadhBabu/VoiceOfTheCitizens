using UnityEngine;
namespace CivicVoice {
public sealed partial class Panel {
 Message selected;
 bool expanded;
 int replying=-1,offset,ballotTab,votePage;
 string draft="";
 
 static readonly string[] citizen={"Jo","Ari","Lee","Robin","Dev","Sam","Ira","Theo","Lin","Anya","Mayor"};
 static readonly string[] ballotPages={"Race","How voting works","Results"};
 void SelectThread(Message m){
  selected=m;expanded=true;replying=-1;draft="";offset=Mathf.Max(0,m.Replies.Count-3);GUI.FocusControl(null);
 }
 void Sidebar(Council s){
  int x=76,y=38;
  Text(x,y,210,"CITY HALL   /   Discussion",16,mint,true);
  if(Btn(x+245,y,139,32,"Back to feed",slate,white,14)){expanded=false;GUI.FocusControl(null);return;}
  Message m=selected;
  int index=s.Feed.IndexOf(m);
  y+=34;Fill(x,y,384,expanded?488:154,navy);
  Color c=m.Tone<0?rose:m.Tone>0?mint:gold;
  Fill(x,y,4,154,c);
  int who=Mathf.Clamp(System.Array.IndexOf(Council.Groups,m.Group),0,10);
  Text(x+14,y+7,288,people[who]+"   /   "+m.Group,13,c,true);
  Text(x+311,y+7,68,"R"+m.Turn,12,muted);
  Text(x+14,y+34,352,m.Body,15,white,false,72);
  if(Btn(x+12,y+112,102,31,"Like  "+m.Likes,m.Mine==1?mint:slate,m.Mine==1?navy:white,13))m.Vote(1);
  if(Btn(x+120,y+112,106,31,"Dislike  "+m.Dislikes,m.Mine==-1?rose:slate,m.Mine==-1?navy:white,13))m.Vote(-1);
  if(Btn(x+232,y+112,140,31,"Comments  "+m.Replies.Count,slate,mint,13))SelectThread(m);
  if(!expanded||selected!=m)return;
  if(index==0)s.Unread=0;
  if(Btn(x+12,y+153,87,28,"Newer",slate,white,12)&&index>0){SelectThread(s.Feed[index-1]);return;}
  if(Btn(x+105,y+153,87,28,"Older",slate,white,12)&&index+1<s.Feed.Count){SelectThread(s.Feed[index+1]);return;}
  if(Btn(x+198,y+153,84,28,"Up",slate,muted,12))offset=Mathf.Max(0,offset-3);
  if(Btn(x+288,y+153,84,28,"Down",slate,muted,12)&&offset+3<m.Replies.Count)offset+=3;
  if(m.Replies.Count==0)Text(x+15,y+205,346,"Start the conversation. Residents respond as the simulation runs.",14,muted,false,60);
  for(int i=offset;i<m.Replies.Count&&i<offset+3;i++){
   Reply a=m.Replies[i];int yy=y+188+71*(i-offset);
   Fill(x+12,yy,360,68,slate);
   Text(x+21,yy,250,"#"+(i+1)+"   "+citizen[a.Author]+(a.Parent<0?"":"   to "+citizen[m.Replies[a.Parent].Author]+" #"+(a.Parent+1)),13,a.Author==10?gold:mint,true,22);
   if(Btn(x+293,yy+1,72,21,"Reply",navy,white,12))replying=i;
   Text(x+21,yy+22,338,a.Text,13,white,false,44);
  }
  if(m.Replies.Count>=9){Text(x+18,y+420,350,"Thread full • last slot reserved for residents.",14,muted);return;}
  if(Btn(x+12,y+405,360,24,replying<0?"Mayor   /   Local discussion only":"Replying to #"+(replying+1)+"   /   Cancel reply",slate,gold,12))replying=-1;
  draft=GUI.TextField(new Rect(x+12,y+435,276,30),draft,80);
  if(Btn(x+294,y+435,78,30,"Post",mint,navy,13)&&m.Send(s,replying,draft)){
   draft="";replying=-1;offset=Mathf.Max(0,m.Replies.Count-3);GUI.FocusControl(null);
  }
  Text(x+14,y+466,350,draft.Length+"/80   /   Simulated residents   /   Local only",12,muted,false,20);
 }
 void Ballot(Council s){
  for(int i=0;i<3;i++)if(Btn(20+i*166,221,163,30,ballotPages[i],i==ballotTab?mint:slate,i==ballotTab?navy:white,14))ballotTab=i;
  if(ballotTab==0){
   int adj=s.Pledge==0?0:s.Kept-s.BaseKept>=2?5:-8;
   int pct=s.Forecast(adj);
   Text(22,258,490,s.Election==0?"Waiting for the calendar":s.CurrentYear+"     /     Election year "+s.Election+"     /     "+(pct>50?"Leading":"Needs "+(51-pct)+" points"),16,gold,true);
   Text(22,290,250,"You / Civic List   "+pct+"%",15,mint,true);
   Text(274,290,242,""+Council.Leaders[s.Rival]+" / Reform   "+(100-pct)+"%",15,rose,true);
   Fill(22,321,492,10,rose);Fill(22,321,492*pct/100f,10,mint);Fill(267,318,2,16,white);
   Text(22,335,490,"If voting ended today   /   "+s.Scores.Count+" districts   /   Pledge "+SignedBallot(adj),13,muted);
   Row(367,s.Pledge==0?"Campaign offer":"Promises kept   "+(s.Kept-s.BaseKept)+" of 2","Campaign for +3 poll points. Keep two new promises for +5 at the ballot or lose 8.");
   if(s.Ban>s.Round)Text(22,439,485,"Caretaker council until round "+s.Ban,15,rose,true);
   else if(s.Pledge==0){if(Btn(20,438,496,36,"Launch campaign and pledge two promises",slate,mint,14))s.Act(0);}
   else Text(22,438,490,adj>0?"Pledge met. Keep your lead.":"Accept and complete petitions before election day.",14,gold,true);
   Text(22,481,488,s.Result,14,white);
  }else if(ballotTab==1){
   Row(260,"Local ballot every four game years","Votes are local. December queues use simulated figures at City Hall and a welfare office with sidewalk access.");
   Row(327,"What changes your poll?","Approval counts three times, trust twice and happiness once. Unrest and difficulty also affect support.");
   Row(394,"How votes are counted","Up to 64 districts count equally. Sites, air quality and incentives affect support. With no districts the city poll decides.");
   Text(22,464,490,"Win with 51% or more. Ties favor Reform. Optional defeat penalty locks council actions for 16 rounds.",14,gold,false,49);
  }else{
   Row(260,s.Result,s.Wins+" wins   /   "+s.Losses+" losses   /   Legacy "+(s.Legacy+s.Kept*2-s.Broken)+"   "+(s.Kept>0?"Promise keeper ":"")+(s.Wins>=3?"Three terms":s.Wins>0?"Elected":""));
   int pages=Mathf.Max(1,(s.Votes.Count+4)/5);votePage=Mathf.Clamp(votePage,0,pages-1);
   Text(22,328,360,"District   /   Civic List vs Reform    "+(votePage+1)+" of "+pages,14,mint,true);
   if(Btn(410,327,48,27,"<",slate,white))votePage=Mathf.Max(0,votePage-1);
   if(Btn(465,327,48,27,">",slate,white))votePage=Mathf.Min(pages-1,votePage+1);
   if(s.Votes.Count==0)Text(22,365,488,"District results appear after an election with districts.",14,muted);
   for(int i=0;i<5&&votePage*5+i<s.Votes.Count;i++)Text(22,359+30*i,490,s.Votes[votePage*5+i],14,white);
  }
 }
 static string SignedBallot(int n){return (n>0?"+":"")+n;}
}
}




