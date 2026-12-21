using CivicVoice;
using System;
using System.IO;
class MarchTests{
 static int count;
 static void Check(bool value){if(!value)throw new Exception("March check "+count);count++;}
 static void Main(){
  var c=new Council();
  for(int i=0;i<13;i++){c.Cause=i;Check(c.Sign(0)!=c.Sign(1));}
  c.Unrest=29;Check(!c.BlockWindow(15)&&c.MarchSize()==0);
  c.Unrest=30;Check(c.MarchSize()==6&&!c.BlockWindow(10)&&c.BlockWindow(11)&&c.BlockWindow(70)&&!c.BlockWindow(71));
  c.Unrest=100;Check(c.MarchSize()==16);
  c.Signal("Transit","Route lost",-2);Check(c.Sign(0).Contains("TRANSIT"));
  var stream=new MemoryStream();c.SaveThreads(new BinaryWriter(stream));stream.Position=0;
  var saved=new Council();saved.Feed.AddRange(c.Feed);saved.LoadThreads(new BinaryReader(stream));Check(saved.Cause==8);
  c.Pending=0;c.Reject();Check(c.Cause==0);
  Console.WriteLine(count+" march checks passed");
 }
}

