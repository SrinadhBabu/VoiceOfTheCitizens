using System;
using System.IO;
using System.Collections.Generic;
namespace CivicVoice {
public sealed partial class Council {
 public string Notice="Local record by city name. Same-name saves share a slot.";
 public string FileFor(string root){
  return Path.Combine(root,"CivicVoice30",BitConverter.ToString(System.Text.Encoding.UTF8.GetBytes(City)).Replace("-","")+".dat");
 }
 public bool Store(string root){
  try{
   string path=FileFor(root);
   Directory.CreateDirectory(Path.GetDirectoryName(path));
   using(var w=new BinaryWriter(File.Create(path+".tmp"))){
    w.Write("V03");w.Write(City);
    foreach(int n in new[]{Approval,Trust,Resolved,Kept,Broken,Round,Pending,Remaining,Goal,Start,next})w.Write(n);
    w.Write(taxBalance);w.Write(Accepted);w.Write(Deferred);w.Write(Report);
    foreach(int n in Retry)w.Write(n);
    w.Write(Log.Count);foreach(string line in Log)w.Write(line);
    w.Write(Trend.Count);foreach(int n in Trend)w.Write(n);
    w.Write(Feed.Count);foreach(Message p in Feed){w.Write(p.Group);w.Write(p.Body);w.Write(p.Turn);w.Write(p.Tone);} Archive(w);SaveThreads(w);
   }
   if(File.Exists(path))File.Replace(path+".tmp",path,null);else File.Move(path+".tmp",path);
   Notice="Saved council record for round "+Round+".";return true;
  }catch(Exception){Notice="Cannot save council record.";return false;}
 }
 static int Num(BinaryReader r,int min,int max){
  int v=r.ReadInt32();if(v<min||v>max)throw new InvalidDataException();return v;
 }
 public Council Restore(string root,bool legacy=false,bool beta=false,bool previous=false){
  try{
   string path=FileFor(root);
   if(previous)path=path.Replace("CivicVoice30","CivicVoice20");if(beta)path=path.Replace("CivicVoice30","CivicVoice11");if(legacy)path=path.Replace("CivicVoice30","CivicVoice");if(!File.Exists(path)){Notice="No record for this city yet.";return this;}
   if(new FileInfo(path).Length>262144)throw new InvalidDataException();
   var c=new Council();
   using(var r=new BinaryReader(File.OpenRead(path))){
    if(r.ReadString()!="V03"||r.ReadString()!=City)throw new InvalidDataException();
    c.City=City;c.Approval=Num(r,0,100);c.Trust=Num(r,0,100);c.Resolved=Num(r,0,100000000);c.Kept=Num(r,0,c.Resolved);c.Broken=Num(r,0,100000000);c.Round=Num(r,1,100000000);
    c.Pending=Num(r,-1,5);c.Remaining=Num(r,0,36);c.Goal=Num(r,0,int.MaxValue);c.Start=Num(r,0,int.MaxValue);c.next=Num(r,0,c.Round+3);
    c.taxBalance=Num(r,-10000,10000);c.Accepted=r.ReadBoolean();c.Deferred=r.ReadBoolean();c.Report=r.ReadString();
    for(int i=0;i<6;i++)c.Retry[i]=Num(r,0,c.Round+12);
    for(int n=Num(r,0,6);n>0;n--)c.Log.Add(r.ReadString());
    for(int n=Num(r,0,24);n>0;n--)c.Trend.Add(Num(r,0,100));
    for(int n=Num(r,0,36);n>0;n--)c.Feed.Add(new Message{Group=r.ReadString(),Body=r.ReadString(),Turn=Num(r,0,c.Round),Tone=Num(r,-1,1)}); if(r.BaseStream.Position<r.BaseStream.Length)c.ReadArchive(r);if(r.BaseStream.Position<r.BaseStream.Length)c.LoadThreads(r);
   }
   c.Population=Population;c.Health=Health;c.Happiness=Happiness;c.baselineHappy=Happiness;c.housing=Counts[5];
   Counts.CopyTo(c.Counts,0);Target.CopyTo(c.Target,0);Rates.CopyTo(c.Rates,0);c.taxesReady=taxesReady;
   c.Notice="Restored council record from round "+c.Round+".";return c;
  }catch(Exception){Notice="Unreadable record. Current session kept.";return this;}
 }
}}






