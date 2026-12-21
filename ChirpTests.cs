using CivicVoice;
using System;
using System.Collections.Generic;
class ChirpTests {
 static void Check(bool b){if(!b)throw new Exception("Chirp queue failed");}
 static void Main(){
  var q=new ChirpQueue();var feed=new List<Message>{new Message{Body="old"}};
  q.Watch(feed,true);Check(q.Pending.Count==0);
  feed.Insert(0,new Message{Body="first"});feed.Insert(0,new Message{Body="second"});
  feed.Insert(0,new Message{Body="weekly   Approval 40"});
  q.Watch(feed,false);q.Watch(feed,false);Check(q.Pending.Count==2);
  Check(q.Pending[0].Body=="first");Check(q.Pending[1].Body=="second");
  for(int i=0;i<20;i++)feed.Insert(0,new Message{Body=i.ToString()});
  q.Watch(feed,false);Check(q.Pending.Count==8);Check(q.Pending[0].Body=="12");
  q.Watch(new List<Message>(),true);Check(q.Pending.Count==0);
  Console.WriteLine("7 Chirper queue checks passed");
 }
}

