using Game;
using Game.Modding;
using Unity.Entities;
using UnityEngine;
using B=Game.Buildings;
[assembly:System.Reflection.AssemblyVersion("0.2.0.0")]
[assembly:System.Reflection.AssemblyTitle("Voice of the Citizens")]
namespace CivicVoice {
public sealed class Mod:IMod {
 public void OnLoad(UpdateSystem updates){updates.UpdateAt<CouncilSystem>(SystemUpdatePhase.GameSimulation);}
 public void OnDispose(){CouncilSystem.RemovePanel();}
}
public partial class CouncilSystem:GameSystemBase {
 static Panel panel;
 EntityQuery[] queries;
 EntityQuery city;
 readonly int[] counts=new int[6];
 int ticks;
 EntityQuery CountOf(ComponentType tag){
  return GetEntityQuery(new EntityQueryDesc{
   All=new[]{ComponentType.ReadOnly<B.Building>(),tag},
   None=new[]{ComponentType.ReadOnly<Game.Common.Deleted>(),ComponentType.ReadOnly<Game.Tools.Temp>(),ComponentType.ReadOnly<B.Abandoned>(),ComponentType.ReadOnly<Game.Objects.UnderConstruction>()}
  });
 }
 protected override void OnCreate(){
  base.OnCreate();
  city=GetEntityQuery(ComponentType.ReadOnly<Game.City.Population>());
  queries=new[]{CountOf(ComponentType.ReadOnly<B.School>()),CountOf(ComponentType.ReadOnly<B.Park>()),
   CountOf(ComponentType.ReadOnly<B.FireStation>()),CountOf(ComponentType.ReadOnly<B.PoliceStation>()),CountOf(ComponentType.ReadOnly<B.Hospital>()),
   GetEntityQuery(new EntityQueryDesc{All=new[]{ComponentType.ReadOnly<Game.Citizens.HomelessHousehold>(),ComponentType.ReadOnly<Game.Citizens.Household>()},None=new[]{ComponentType.ReadOnly<Game.Common.Deleted>(),ComponentType.ReadOnly<Game.Tools.Temp>()}})};
 }
 public static void RemovePanel(){if(panel!=null)Object.Destroy(panel.gameObject);panel=null;}
 protected override void OnGameLoadingComplete(Colossal.Serialization.Entities.Purpose purpose, GameMode mode){
  base.OnGameLoadingComplete(purpose,mode);RemovePanel();ticks=0;
 }
 protected override void OnDestroy(){RemovePanel();base.OnDestroy();}
 protected override void OnUpdate(){
  if(ticks++%4096!=0)return;
  if(panel==null){var go=new GameObject("Voice of the Citizens");Object.DontDestroyOnLoad(go);panel=go.AddComponent<Panel>();}
  if(city.CalculateEntityCount()!=1){panel.State.Report="City data unavailable";return;}
  var p=EntityManager.GetComponentData<Game.City.Population>(city.GetSingletonEntity());
  for(int i=0;i<6;i++)counts[i]=queries[i].CalculateEntityCount();
  panel.State.Tick(p.m_Population,p.m_AverageHealth,p.m_AverageHappiness,counts);
 }
}
public sealed class Panel:MonoBehaviour {
 public readonly Council State=new Council();
 static readonly Color navy=C(13,29,45),slate=C(27,49,69),mint=C(85,230,196),muted=C(180,202,217),gold=C(255,204,114),white=C(244,250,255),rose=C(255,163,158);
 static Color C(int r,int g,int b){return new Color(r/255f,g/255f,b/255f,1);}
 static readonly string[] tabs={"Petition","Services","History"};
 bool open; int tab;
 Rect pos=new Rect(18,119,466,502);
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
 void OnGUI(){
  if(label==null){label=new GUIStyle(GUI.skin.label){padding=new RectOffset(),alignment=TextAnchor.MiddleLeft,wordWrap=true};window=new GUIStyle(GUIStyle.none);}
  var old=GUI.matrix;
  float scale=Mathf.Min(Screen.height/960f,Screen.width/1050f);
  GUI.matrix=Matrix4x4.Scale(new Vector3(scale,scale,1));
  try{
   bool active=State.Pending>=0;
   if(Btn(16,68,193,40,active?(State.Accepted?"City hall   /   Pledged":"City hall   /   1 new"):"City hall   /   "+State.Approval+"%",navy,active?gold:white))open=!open;
   Fill(16,68,5,40,active?gold:mint);
   if(!open)return;
   pos.x=Mathf.Clamp(pos.x,0,Screen.width/scale-pos.width);
   pos.y=Mathf.Clamp(pos.y,0,Screen.height/scale-pos.height);
   pos=GUI.Window(GetInstanceID(),pos,Draw,"",window);
  }finally{GUI.matrix=old;}
 }
 void Draw(int id){
  Council s=State;
  Fill(0,0,466,502,navy);Fill(0,0,466,4,mint);
  Text(22,16,380,"Voice of the Citizens",23,white,true,32);
  if(Btn(410,16,36,32,"X",slate,muted))open=false;
  Text(22,49,405,"ROUND "+s.Round+"     /     "+s.Population.ToString("N0")+" RESIDENTS",13,muted,true);
  Fill(20,85,426,73,slate);
  Text(34,93,180,"Mayor approval",15,white,true);
  Text(366,92,74,s.Approval+"%",19,mint,true);
  Fill(34,128,395,8,navy);Fill(34,128,395*s.Approval/100f,8,mint);
  for(int i=0;i<3;i++){
   int x=20+i*142;
   if(Btn(x,174,142,38,tabs[i],tab==i?slate:navy,tab==i?mint:muted))tab=i;
   if(tab==i)Fill(x,210,142,2,mint);
  }
  if(tab==1){
   Text(23,220,285,"CITYWIDE COUNTS",13,muted,true);Text(310,220,145,"NOW  /  TARGET",13,muted,true);
   for(int i=0;i<6;i++){
    int y=249+31*i;bool ok=i==5?s.Counts[i]<=s.Target[i]:s.Counts[i]>=s.Target[i];
    Fill(23,y+9,7,7,ok?mint:gold);Text(40,y,260,s.Services[i],15,white);
    Text(310,y,142,s.Counts[i]+"   /   "+(i==5?"max ":"")+s.Target[i],15,ok?mint:gold,true);
   }
   Text(23,435,418,"City health   "+s.Health+"       Happiness   "+s.Happiness,14,mint,true);
   Text(23,460,418,"Mod estimates only. Site counts do not measure capacity.",13,muted);
  }else if(tab==2){
   Text(23,226,415,"THIS SESSION     /     "+s.Resolved+" COMPLETED",14,mint,true);
   if(s.Log.Count==0)Text(23,266,410,"Resolved petitions will appear here.",16,white);
   for(int i=0;i<s.Log.Count;i++)Text(23,259+i*33,422,s.Log[i],14,white,false,32);
   Text(23,461,420,"Approval and decisions reset when you reload.",14,muted);
  }else if(s.Pending<0){
   Text(23,233,415,s.Report,20,white,true,42);
   Text(23,288,412,"Reviews run every 4,096 simulation updates. See Services to compare city counts with the mod's targets.",16,muted,false,88);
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
    if(!s.Deferred){if(Btn(166,407,135,42,"Delay +8",slate,white))s.Later();}
    else Text(174,415,120,"Extended",15,muted);
    if(Btn(308,407,136,42,"Decline",slate,rose))s.Reject();
    Text(23,460,425,"Kept  +6     Missed  -6     Declined  -3     Expired  -2",14,muted);
   }
  }
  GUI.DragWindow(new Rect(0,0,399,78));
 }
}}


