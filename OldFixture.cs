using System;
using CivicVoice;
class Migration30{
 static void Main(string[] args){
  var c=new Council{City="Migration fixture",Round=14,Approval=67,Trust=45,Kept=2,Resolved=3};
  c.Print("Test","Expected post",1);c.Feed[0].Comment(10,-1,"Expected reply");
  if(!c.Store(args[0]))throw new Exception("write failed");
 }
}
