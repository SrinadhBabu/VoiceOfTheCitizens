using System;
using CivicVoice;
class ReadFixture {
 static void Main(string[] args){
  var c=new Council{City="Migration fixture"};var v=c.Restore(args[0],false,false,true);
  if(c==v||v.Round!=14||v.Kept!=2||v.Approval!=67||v.Feed[0].Replies[0].Text!="Expected reply"||v.Travel||!v.Store(args[0]))throw new Exception("migration");
  Console.WriteLine("v2 record imported and written separately");
 }
}
