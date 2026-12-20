using System;
using System.IO;
using System.Net;
using System.Text;
using System.Threading;
namespace CivicVoice {
public sealed partial class Panel {
 volatile string league="Optional league. Configure CivicVoice/league.txt with a trusted HTTPS scores URL.";
 volatile bool waiting;
 Uri address; string alias;
 float retry;
 void League(Council s){
  if(Btn(20,470,496,40,waiting?"Waiting for rankings":confirm==7?"Confirm sending alias and score":"Community rankings   /   Review sharing",slate,gold,14)&&!waiting&&UnityEngine.Time.unscaledTime>=retry){
   try{
    if(confirm!=7||UnityEngine.Time.unscaledTime>until){
     confirm=0;
     string dir=Path.Combine(UnityEngine.Application.persistentDataPath,"CivicVoice");
     string path=Path.Combine(dir,"league.txt");
     if(!File.Exists(path)){league="Set CivicVoice/league.txt to a trusted HTTPS scores URL. No data sent.";return;}
     address=new Uri(File.ReadAllText(path).Trim(),UriKind.Absolute);
     if(address.Scheme!="https"||address.UserInfo!=""||address.Query!=""||address.Fragment!=""||address.AbsolutePath!="/scores"||address.Host.Length>40)throw new FormatException();
     string slot=s.FileFor(dir)+".alias";
     Directory.CreateDirectory(Path.GetDirectoryName(slot));
     if(!File.Exists(slot))File.WriteAllText(slot,"City-"+Guid.NewGuid().ToString("N").Substring(0,12).ToUpperInvariant());
     alias=File.ReadAllText(slot);
     if(!System.Text.RegularExpressions.Regex.IsMatch(alias,@"\ACity-[0-9A-F]{12}\z"))throw new FormatException();
     league="Send "+alias+" and poll "+s.Poll+" to "+address.Authority+"? Server sees your IP.";
     preview=s.Poll;confirm=7;until=UnityEngine.Time.unscaledTime+12;
    }else{
     confirm=0;waiting=true;retry=UnityEngine.Time.unscaledTime+30;
     string body="alias="+alias+"&score="+preview;
     Uri target=address;
     ThreadPool.QueueUserWorkItem(_=>Submit(target,body));
    }
   }catch(Exception){league="Cannot read league configuration. No score sent.";waiting=false;}
  }
 }
 int preview;
 void Submit(Uri url,string body){
  try{
   var request=(HttpWebRequest)WebRequest.Create(url);
   request.Method="POST";request.ContentType="application/x-www-form-urlencoded";request.AllowAutoRedirect=false;
   request.Timeout=request.ReadWriteTimeout=6000;
   byte[] bytes=Encoding.ASCII.GetBytes(body);request.ContentLength=bytes.Length;
   using(var stream=request.GetRequestStream())stream.Write(bytes,0,bytes.Length);
   using(var response=(HttpWebResponse)request.GetResponse())
   using(var reader=new StreamReader(response.GetResponseStream())){
    if(response.StatusCode!=HttpStatusCode.OK)throw new IOException();
    var buf=new char[130];int count=reader.ReadBlock(buf,0,130);
    var answer=new string(buf,0,count);
    if(count>=130||!System.Text.RegularExpressions.Regex.IsMatch(answer,@"\ARank [0-9]+ of [0-9]+[ A-Za-z0-9/-]+\z"))throw new IOException();
    league=answer;
   }
  }catch(Exception){league="League unavailable. Try again in 30 seconds.";}finally{waiting=false;}
 }
}
}
