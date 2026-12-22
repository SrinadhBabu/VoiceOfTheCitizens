using System;
using System.IO;
using System.Collections.Generic;
using CivicVoice;
class SocietyTests{
 static int n;
 static void Ok(bool yes){if(!yes)throw new Exception("Society test "+n);n++;}
 static void Main(){
  var a=new HashSet<string>();for(int i=0;i<5;i++)for(int j=0;j<72;j++)Ok(a.Add(Council.Dispatch(i,j)));
  var c=new Council{Round=10,CurrentYear=2028,Population=2000,Approval=82,Trust=88,Happiness=80};
  c.District("West",5,0);c.District("North",1,45);c.SocietyReview();Ok(c.FocusArea==1&&c.DelegateVote[0]>=50);
  Ok(!c.Travel&&!c.Police&&!c.CrimeImpact&&!c.Economy&&!c.SlowTransit);
  c.Issue=2;c.Decision30(0);c.Decision30(1);Ok(c.ConsultEnd==13);
  c.Decision30(2);Ok(c.Project==-1);c.Round=13;c.SocietyReview();c.Decision30(2);Ok(c.Project==2);
  c.Decision30(3);Ok(c.CivicCost==350);c.Decision30(4);Ok(c.Alliance==0);
  c.Trust=20;c.Round++;c.SocietyReview();Ok(c.Alliance==-1);
  c.DisasterCount=5;c.Unrest=85;c.Strike=1;c.Broken=1;c.Round++;c.SocietyReview();Ok(c.Memorial&&c.General);
  c.Print("Transit","The bus detour starts now.",-1);var m=c.Feed[0];m.Arrive(c);Ok(m.Up>0&&m.Replies.Count==2&&m.Replies[1].Parent==0);
  m.Arrive(c);Ok(m.Replies.Count==2);m.Vote(-1);Ok(m.Mine==-1);m.Vote(1);Ok(m.Mine==1);
  Ok(m.Send(c,0,"Have you seen the new route?"));Ok(m.Replies[3].Parent==2&&m.Replies[3].Author==m.Replies[0].Author);
  Ok(m.Send(c,-1,"Public update"));Ok(m.Replies.Count==7&&m.Replies[5].Parent==4&&m.Replies[6].Parent==4);
  var unique=new HashSet<string>();foreach(var r in m.Replies)Ok(unique.Add(r.Text));
  string root=Path.Combine(Path.GetTempPath(),Guid.NewGuid().ToString());
  Ok(c.Store(root));var saved=c.Restore(root);Ok(saved!=c&&saved.Inbox.Count==c.Inbox.Count&&saved.Feed[0].Replies.Count==7);
  File.Delete(c.FileFor(root));Directory.Delete(Path.GetDirectoryName(c.FileFor(root)));Directory.Delete(root);
  for(int i=0;i<5000;i++){c.Round++;c.SocietyReview();c.Debate();if(i%5==0)c.Feed[0].Arrive(c);}
  Ok(c.Inbox.Count<=20&&c.News.Count<=40&&c.Feed.Count<=36&&c.Inbox.Count==c.Origins.Count);
  string ui=File.ReadAllText("Mod.cs"),world=File.ReadAllText("WorldEffects.cs");
  Ok(!ui.Contains("Branch.Rally(")&&ui.Contains("Rally(Branch,State,scale)")&&ui.IndexOf("label=new GUIStyle")<ui.IndexOf("Rally(Branch,State,scale)"));
  Ok(world.Contains("site==null||label==null")&&world.Contains("site.Hall")&&world.Contains("site.Secondary"));
  Console.WriteLine(n+" society checks passed including rally renderer ownership");
 }
}
