using System;
using System.Collections.Generic;
namespace CivicVoice {
public partial class Message {
 public int Previewed;
 static readonly string[][] topics={
 new[]{"school seats","the school run","class sizes"},
 new[]{"green space","park access","play areas"},
 new[]{"fire coverage","fire crews","response times"},
 new[]{"street safety","night patrols","police staffing"},
 new[]{"clinic queues","urgent care","local appointments"},
 new[]{"affordable homes","rent relief","temporary housing"},
 new[]{"commute times","family budgets","daily travel"},
 new[]{"shop rents","local businesses","staff hours"},
 new[]{"factory jobs","power costs","shift workers"},
 new[]{"office jobs","bus connections","commuter costs"},
 new[]{"district spending","service access","local jobs"},
 new[]{"the tax rate","take-home pay","the city budget"},
 new[]{"the vote","campaign pledges","the next term"},
 new[]{"working conditions","strike talks","lost wages"},
 new[]{"the detour","bus delays","emergency access"},
 new[]{"the deadline","the promised work","public progress reports"}};
 static readonly string[] interests={"students","park users","first responders","night staff","patients","families","drivers","retailers","shift crews","commuters"};static readonly string[] prompts={
 "Can we get figures on {0} for our district?",
 "I work nights. Does the plan for {0} cover us too?",
 "Who is responsible for {0} at City Hall?",
 "My neighbours want a hearing about {0}.",
 "I'd put {0} ahead of another downtown project.",
 "What would a smaller trial for {0} cost?",
 "Does anyone have a before-and-after comparison for {0}?",
 "Please ask the people most affected by {0} first.",
 "What happens to {0} if funding runs out?",
 "Could we put {0} on the next ballot?",
 "My vote depends on what happens with {0}.",
 "Can the local paper track {0} for a month?"};
 static readonly string[] answers={
 "Mayor, could you give us a date for the next update on {0}?",
 "Thanks for replying. Who should we contact about {0}?",
 "Mayor, can you publish the cost of the plan for {0}?",
 "Could we meet in the district to discuss {0}, Mayor?",
 "I'll bring your reply about {0} to our next meeting.",
 "Mayor, how will we know if the plan for {0} worked?",
 "Will you take questions about {0} at the next hearing?",
 "Mayor, please include {0} in your weekly report."};
 internal void Respond(int speaker,int parent,bool mayor,HashSet<string> recent){
  int g=Array.IndexOf(Council.Groups,Group);if(g<0)g=10;
  string b=Body.ToLowerInvariant();
  int k=b.Contains("tax")?11:b.Contains("vote")||b.Contains("wins")||b.Contains("election")?12:b.Contains("strike")||b.Contains("walk out")?13:b.Contains("detour")||b.Contains("traffic")?14:b.Contains("promise")||b.Contains("deadline")?15:g;
  int seed=Turn;foreach(char c in Body)seed=unchecked(seed*31+c);
  var pool=mayor?answers:prompts;
  for(int i=0;i<pool.Length*3;i++){
   int j=((seed&65535)+speaker*11+Replies.Count*7+i*5)%(pool.Length*3);
   string line=string.Format(pool[j%pool.Length],topics[k][j/pool.Length]);
   if(!mayor&&parent>=0&&i==0)line=(speaker%2==0?"I agree. We should protect ":"I disagree. Start with ")+topics[k][j/pool.Length]+" for "+interests[speaker]+".";else if(!mayor&&i<2&&Replies.Count%3==0)line="What does the plan for "+topics[k][j/pool.Length]+" mean for "+interests[speaker]+"?";if(recent!=null&&recent.Contains(line)||Replies.Exists(x=>x.Text==line))continue;
   if(Comment(speaker,parent,line)){if(recent!=null)recent.Add(line);return;}
  }
  if(recent!=null)Respond(speaker,parent,mayor,null);
 }
 public void Discuss(int round,int trust,HashSet<string> recent=null){
  int age=round-Turn;if(age<1||age>6)return;
  int group=Math.Max(0,Array.IndexOf(Council.Groups,Group));
  int seed=(Body.Length+group*7+Turn%97+age*13)%100;
  if(seed<(Tone<0?100-trust:Tone>0?trust:55))Up+=1+seed%4;else Down+=1+seed%3;
  if(Replies.Count>=7||Replies.Count>0&&Replies[Replies.Count-1].Author==10)return;
  int speaker=(group+age*3+Body.Length)%10;
  for(int n=0;n<10&&(speaker==group||Replies.Exists(x=>x.Author==speaker));n++)speaker=(speaker+1)%10;
  Respond(speaker,Replies.Count==0||age%2==0?-1:seed%Replies.Count,false,recent);
 }
}
}



