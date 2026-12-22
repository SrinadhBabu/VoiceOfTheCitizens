using Game;
using Game.Modding;
using Unity.Entities;
using UnityEngine;
using B=Game.Buildings;
[assembly:System.Reflection.AssemblyVersion("3.0.0.0")]
[assembly:System.Reflection.AssemblyTitle("Voice of the Citizens")]
namespace CivicVoice {
public sealed class Mod:IMod {
 public void OnLoad(UpdateSystem updates){RoadGuard.Register(updates);updates.UpdateAt<CityTalkBindings>(SystemUpdatePhase.UIUpdate);updates.UpdateBefore<CityTalkDelivery,Game.UI.InGame.ChirperUISystem>(SystemUpdatePhase.UIUpdate);updates.UpdateBefore<BeforeCouncilSave,Game.Serialization.SerializerSystem>(SystemUpdatePhase.Serialize);updates.UpdateAt<CouncilSystem>(SystemUpdatePhase.GameSimulation);}
 public void OnDispose(){CouncilSystem.RemovePanel();}
}
public partial class CouncilSystem:GameSystemBase {
 internal static Panel panel;
 EntityQuery[] queries;
 EntityQuery city;
 readonly int[] counts=new int[6];
 readonly int[] rates=new int[4];
 static readonly Game.Simulation.TaxAreaType[] areas={Game.Simulation.TaxAreaType.Residential,Game.Simulation.TaxAreaType.Commercial,Game.Simulation.TaxAreaType.Industrial,Game.Simulation.TaxAreaType.Office};
 int ticks;bool suspended;
 EntityQuery CountOf(ComponentType tag){
  return GetEntityQuery(new EntityQueryDesc{
   All=new[]{ComponentType.ReadOnly<B.Building>(),tag},
   None=new[]{ComponentType.ReadOnly<Game.Common.Deleted>(),ComponentType.ReadOnly<Game.Tools.Temp>(),ComponentType.ReadOnly<B.Abandoned>(),ComponentType.ReadOnly<Game.Objects.UnderConstruction>()}
  });
 }
 protected override void OnCreate(){
  base.OnCreate();SetupChirps();Setup30();Setup();CreateEffects();
  city=GetEntityQuery(ComponentType.ReadOnly<Game.City.Population>());
  queries=new[]{CountOf(ComponentType.ReadOnly<B.School>()),CountOf(ComponentType.ReadOnly<B.Park>()),
   CountOf(ComponentType.ReadOnly<B.FireStation>()),CountOf(ComponentType.ReadOnly<B.PoliceStation>()),CountOf(ComponentType.ReadOnly<B.Hospital>()),
   GetEntityQuery(new EntityQueryDesc{All=new[]{ComponentType.ReadOnly<Game.Citizens.HomelessHousehold>(),ComponentType.ReadOnly<Game.Citizens.Household>()},None=new[]{ComponentType.ReadOnly<Game.Common.Deleted>(),ComponentType.ReadOnly<Game.Tools.Temp>()}})};
 }
 public static void RemovePanel(){if(panel!=null)Object.Destroy(panel.gameObject);panel=null;}
 protected override void OnGameLoadingComplete(Colossal.Serialization.Entities.Purpose purpose, GameMode mode){
  ForgetChirps();ResetRoad();UndoDemand();suspended=false;conflict=false;evictions=0;base.OnGameLoadingComplete(purpose,mode);RemovePanel();ticks=0;Reset30();ResetSignals();
 }
 protected override void OnDestroy(){Before30();ForgetChirps();ResetRoad();UndoDemand();RemovePanel();base.OnDestroy();}
 protected override void OnUpdate(){
  if(suspended)return;
  try{RunReview();}catch(System.Exception ex){
   Restore30();ResetRoad();suspended=true;
   Debug.LogException(ex);
   if(panel!=null){panel.State.Treasury=panel.State.Growth=false;panel.State.Notice="Reviews paused after an error. See Player.log.";panel.State.Print("City Hall","Reviews paused after an error. See Player.log.",-1);}
   UndoDemand();
  }
 }
 void RunReview(){
  if(panel!=null){panel.MarchTick++;if(strikeLine!=Entity.Null&&!panel.State.SlowTransit)Restore30();}CheckHomes();if(edited!=Entity.Null&&(panel==null||!panel.State.Growth))UndoDemand();if(ticks++%(panel==null?4096:panel.State.Interval)!=0)return;long started=System.Diagnostics.Stopwatch.GetTimestamp();
  if(panel==null){var go=new GameObject("Voice of the Citizens");Object.DontDestroyOnLoad(go);panel=go.AddComponent<Panel>();panel.Focus30=target=>{if(EntityManager.Exists(target))World.GetExistingSystemManaged<Game.UI.InGame.SelectedInfoUISystem>()?.Focus(target);};panel.Tools=World.GetExistingSystemManaged<Game.Tools.ToolSystem>();}
  if(city.CalculateEntityCount()!=1){panel.State.Report="City data unavailable";return;}
  var p=EntityManager.GetComponentData<Game.City.Population>(city.GetSingletonEntity());
  for(int i=0;i<6;i++)counts[i]=queries[i].CalculateEntityCount();
  if(p.m_Population<=0)return;
  var cfg=World.GetExistingSystemManaged<Game.City.CityConfigurationSystem>();
  if(cfg!=null&&!string.IsNullOrWhiteSpace(cfg.cityName)){
   panel.State.Identify(cfg.cityName);
   if(!restored){tracked=panel.State.City;restored=true;var root=System.IO.Path.Combine(Application.persistentDataPath,"MandateAuto");
    if(!System.IO.File.Exists(panel.State.FileFor(root))&&System.IO.File.Exists(panel.State.FileFor(root).Replace("CivicVoice30","CivicVoice20")))panel.State=panel.State.Restore(root,false,false,true);else if(!System.IO.File.Exists(panel.State.FileFor(root))&&System.IO.File.Exists(panel.State.FileFor(root).Replace("CivicVoice30","CivicVoice11")))panel.State=panel.State.Restore(root,false,true);else if(!System.IO.File.Exists(panel.State.FileFor(root))&&System.IO.File.Exists(panel.State.FileFor(root).Replace("CivicVoice30","CivicVoice"))){var old=panel.State.Restore(root,true);panel.State=old;}else if(System.IO.File.Exists(panel.State.FileFor(root))){var candidate=panel.State.Restore(root);autoSafe=candidate!=panel.State;panel.State=candidate;}}
   tracked=panel.State.City;
  }
  var tax=World.GetExistingSystemManaged<Game.Simulation.TaxSystem>();
  if(watched!=panel.State){ClearChirps();watched=panel.State;outgoing.Watch(watched.Feed,true);nextChirp=ticks;failures=0;}panel.State.Tick(p.m_Population,p.m_AverageHealth,p.m_AverageHappiness,counts);
  if(tax!=null){
   for(int i=0;i<4;i++)rates[i]=tax.GetTaxRate(areas[i]);
   panel.State.TaxReview(rates);
  }
  CivicReview(panel.State);panel.State.ReviewMs=(System.Diagnostics.Stopwatch.GetTimestamp()-started)*1000.0/System.Diagnostics.Stopwatch.Frequency;
 }
}
public sealed partial class Panel:MonoBehaviour {
 public Game.Tools.ToolSystem Tools;
 public Council State=new Council();
 static readonly Color navy=C(13,29,45),slate=C(27,49,69),mint=C(85,230,196),muted=C(180,202,217),gold=C(255,204,114),white=C(244,250,255),rose=C(255,163,158);
 static Color C(int r,int g,int b){return new Color(r/255f,g/255f,b/255f,1);}
 static readonly string[] tabs={"Petition","Services","History","CityTalk","Opinion"};
 bool open; int tab=13,page,confirm; float until;
 Rect pos=new Rect(18,119,536,664);
 GUIStyle label,window;
 static void Fill(float x,float y,float w,float h,Color c){
  if(Event.current.type!=EventType.Repaint)return;
  Color prev=GUI.color;GUI.color=c;GUI.DrawTexture(new Rect(x,y,w,h),Texture2D.whiteTexture);GUI.color=prev;
 }
 void Text(float x,float y,float w,string text,int size,Color color,bool bold=false,int h=26){
  if(Event.current.type!=EventType.Repaint)return;
  label.fontSize=size;label.fontStyle=bold?FontStyle.Bold:FontStyle.Normal;label.normal.textColor=color;
  GUI.Label(new Rect(x,y,w,h),text,label);
 }
 bool Btn(int x,int y,int w,int h,string title,Color bg,Color fg,int size=15){
  Rect r=new Rect(x,y,w,h);bool hover=r.Contains(Event.current.mousePosition);
  Fill(x,y,w,h,hover?Color.Lerp(bg,white,.16f):bg);
  label.alignment=TextAnchor.MiddleCenter;Text(x,y,w,title,size,fg,true,h);label.alignment=TextAnchor.MiddleLeft;
  return GUI.Button(r,GUIContent.none,GUIStyle.none);
 }
 void OnGUI(){if(Secondary||State==null||Event.current==null||Screen.width<1||Screen.height<1)return;
  if(Tools!=null&&Tools.activeTool!=null&&!(Tools.activeTool is Game.Tools.DefaultToolSystem))return;
  if(label==null||window==null){var skin=GUI.skin;if(skin==null||skin.label==null)return;label=new GUIStyle(skin.label){padding=new RectOffset(),alignment=TextAnchor.MiddleLeft,richText=false,wordWrap=true};window=new GUIStyle(GUIStyle.none);}
  var old=GUI.matrix;
  float scale=Mathf.Min(Screen.height/960f,Screen.width/1050f)*zoom;
  GUI.matrix=Matrix4x4.Scale(new Vector3(scale,scale,1));
  try{
   bool active=State.Pending>=0;
   if(Btn(16,68,240,40,"City hall   /   "+State.Approval+"%   /   "+State.Unread+" new",navy,active?gold:white))open=!open;
   Fill(16,68,5,40,active?gold:mint);
   Overlay30(scale);Rally(this,State,scale);if(Branch!=null)Rally(Branch,State,scale);if(!open)return;
   pos.x=Mathf.Clamp(pos.x,0,Screen.width/scale-pos.width);
   pos.y=Mathf.Clamp(pos.y,0,Screen.height/scale-pos.height);
   pos=GUI.Window(GetInstanceID(),pos,Draw,"",window);
  }finally{GUI.matrix=old;}
 }
 void Draw(int id){
  Council s=State;
  Fill(0,0,536,664,navy);Fill(0,0,536,4,mint);
  if(expanded&&selected!=null&&s.Feed.Contains(selected)){Sidebar(s);GUI.DragWindow(new Rect(0,0,380,66));return;}expanded=false;Text(22,16,236,"Living Society  /  3.0",18,white,true,32);
  if(Btn(478,16,36,32,"X",slate,muted))open=false;
  if(Btn(266,16,126,32,"Civic hub",mint,navy,14))tab=12;if(Btn(263,51,124,26,"Society",tab==13?mint:slate,tab==13?navy:white,13))tab=13;if(Btn(393,51,120,26,"City pulse",slate,mint,13))tab=11;Text(22,49,231,Short(s.City)+"   /   R"+s.Round,14,muted,true);
  Fill(20,85,496,73,slate);
  Text(34,93,180,"Mayor approval",15,white,true);
  Text(186,92,65,s.Approval+"%",19,mint,true);
  Fill(34,128,210,8,navy);Fill(34,128,210*s.Approval/100f,8,mint);
    Text(277,93,145,"Public trust",15,white,true);
  Text(440,92,68,s.Trust+"%",19,gold,true);
  Fill(277,128,215,8,navy);Fill(277,128,215*s.Trust/100f,8,gold);
  for(int i=0;i<5;i++){
   int x=20+i*99;
   if(Btn(x,174,99,38,tabs[i],tab==i?slate:navy,tab==i?mint:muted)){tab=i;page=0;confirm=0;}
   if(tab==i)Fill(x,210,99,2,mint);
  }
  if(tab==13)Draw30(s);else if(tab==12)Hub(s);else if(tab==11)LivePanel(s);else if(tab>=5)Desk(s);else if(tab==3)Talk(s);
  else if(tab==4)Opinion(s);
  else if(tab==1){
   Text(23,220,285,"CITYWIDE COUNTS",13,muted,true);Text(310,220,145,"NOW  /  TARGET",13,muted,true);
   for(int i=0;i<6;i++){
    int y=249+31*i;bool ok=i==5?s.Counts[i]<=s.Target[i]:s.Counts[i]>=s.Target[i];
    Fill(23,y+9,7,7,ok?mint:gold);Text(40,y,260,s.Services[i],15,white);
    Text(310,y,142,s.Counts[i]+"   /   "+(i==5?"max ":"")+s.Target[i],15,ok?mint:gold,true);
   }
   Text(23,435,418,"City health   "+s.Health+"       Happiness   "+s.Happiness,14,mint,true);
   Text(23,460,418,"Mod estimates only. Site counts do not measure capacity.",13,muted);
  }else if(tab==2){
   Text(23,226,415,"COUNCIL RECORD     /     "+s.Resolved+" COMPLETED",14,mint,true);
   if(s.Log.Count==0)Text(23,266,410,"Resolved petitions will appear here.",16,white);
   for(int i=0;i<s.Log.Count;i++)Text(23,259+i*33,422,s.Log[i],14,white,false,32);
   Text(23,461,420,"Use Opinion to save or restore this council record.",14,muted);
  }else if(s.Pending<0){
   Text(23,233,415,s.Report,20,white,true,42);
   Text(23,288,412,"Reviews run every "+s.Interval+" simulation updates. See Services to compare city counts with the mod's targets.",16,muted,false,88);
   if(Btn(23,401,212,42,"See service targets",mint,navy))tab=1;
  }else{
   int k=s.Pending;
   Text(23,225,245,s.Accepted?"PROMISE MADE":"RESIDENT PETITION",13,mint,true);
   Text(309,225,145,s.Remaining+" rounds left",15,gold,true);
   Text(23,256,425,s.Titles[k],22,white,true,33);
   Text(23,294,421,s.Advice[k],16,muted,false,46);
   Fill(22,349,422,42,slate);
   Text(35,357,398,"Now   "+s.Counts[k]+"       Goal   "+s.Goal+"       City target   "+s.Target[k],15,white,true);
   if(s.Accepted){
    Text(23,400,424,"Complete the goal before the deadline.",16,white,true,40);
    Text(23,452,422,"Kept  +6      Missed  -6      Checked each round",14,muted);
   }else{
    if(Btn(22,407,137,42,"Accept",mint,navy))s.Accept();
    if(!s.Deferred&&s.CanDelay){if(Btn(166,407,135,42,"Delay +8",slate,white))s.Later();}
    else Text(174,415,120,s.Deferred?"Extended":"Locked",15,muted);
    if(Btn(308,407,136,42,"Decline",slate,rose))s.Reject();
    Text(23,460,425,"Kept  +6     Missed  -6     Declined  -3     Expired  -2",14,muted);
   }
  }
  Fill(20,520,496,1,slate);
  Text(23,530,151,s.Mood,16,s.Approval<50?rose:mint,true);
  Text(185,530,325,s.Approval<30?"Protest   /   Immediate petitions, no delay":s.Trust<35?"Low trust   /   16 rounds, delay locked":s.Trust>=75?"High trust   /   28 rounds per petition":"Standard   /   24 rounds per petition",14,white,true);
  if(tab!=0&&s.Pending>=0){
   if(Btn(20,565,496,33,(s.Accepted?"Pledged":"Petition")+"   /   "+s.Titles[s.Pending]+"   /   "+s.Remaining+" rounds",slate,gold,14))tab=0;
  }else Text(23,566,485,"Kept promise  +10 trust     /     Broken promise  -16 trust",14,muted);
  Nav(s);GUI.DragWindow(new Rect(0,0,399,78));
 }
 static string Short(string name){
  var text=new System.Globalization.StringInfo(name);
  return text.LengthInTextElements>19?text.SubstringByTextElements(0,18)+"...":name;
 }
 void Talk(Council s){
  int pages=System.Math.Max(1,(s.Feed.Count+2)/3);
  page=Mathf.Clamp(page,0,pages-1);
  if(page==0)s.Unread=0;
  Text(22,218,356,"Chirper  /  "+s.Delivery,13,mint,true);
  if(Btn(386,218,33,26,"<",slate,white))page=Mathf.Max(0,page-1);
  Text(429,218,50,(page+1)+" / "+pages,13,muted);
  if(Btn(482,218,33,26,">",slate,white))page=Mathf.Min(pages-1,page+1);
  for(int i=0;i<3&&3*page+i<s.Feed.Count;i++){
   Message p=s.Feed[3*page+i];int y=251+88*i;
   Color accent=p.Tone==0?muted:p.Tone>0?mint:rose;
   Fill(20,y,496,82,slate);Fill(20,y,4,82,accent);
   Text(35,y+3,357,"R"+p.Turn+" / "+people[Mathf.Clamp(System.Array.IndexOf(Council.Groups,p.Group),0,10)]+"   /   "+p.Group,14,accent,true);
   if(Btn(397,y+3,111,23,"Discuss  "+p.Replies.Count,navy,mint,12))SelectThread(p);
   Text(35,y+29,470,p.Body,15,white,false,47);
  }
 }
 void Opinion(Council s){
  Text(22,220,480,"APPROVAL   /   Last 24 reviews",14,mint,true);
  Fill(20,250,496,74,slate);
  for(int i=0;i<s.Trend.Count;i++){
   int score=s.Trend[i];float h=1+score*.6f;
   Fill(30+i*20,318-h,15,h,score<50?rose:mint);
  }
  Text(22,327,490,"Promises kept   "+s.Kept+"       Broken   "+s.Broken+"       Protests below 30%",14,white,true);
  for(int i=0;i<4;i++)Text(22+i%2*245,357+i/2*25,238,Council.TaxNames[i]+" tax    "+s.Rates[i]+"%",14,muted);
  if(Time.unscaledTime>until)confirm=0;
  if(Btn(20,418,240,38,confirm==1?"Confirm overwrite":"Save council record",slate,mint)){
   if(confirm==1){s.Store(Application.persistentDataPath);confirm=0;}
   else{confirm=1;until=Time.unscaledTime+6;}
  }
  if(Btn(273,418,243,38,confirm==2?"Confirm restore":"Restore record",slate,white)){
   if(confirm==2){State=s.Restore(Application.persistentDataPath);confirm=0;}
   else{confirm=2;until=Time.unscaledTime+6;}
  }
  Text(22,461,488,State.Notice,14,gold,false,49);
 }
}}
















