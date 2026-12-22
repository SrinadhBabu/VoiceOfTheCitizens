using UnityEngine;
using Unity.Entities;
using N=Game.Net;
using System.Collections.Generic;
namespace CivicVoice {
public sealed partial class Council {
 public int Cause=12;
 static readonly string[] signs={"MORE\nSCHOOLS","PARKS\nFOR ALL","MORE FIRE\nSTATIONS","SAFER\nSTREETS","MORE\nCLINICS","HOMES\nFOR ALL","CLEAN AIR\nNOW","FIX OUR\nTRAFFIC","RESTORE\nTRANSIT","STOP\nEVICTIONS","FAIR POWER\nBILLS","LOWER\nTAXES","HEAR\nOUR VOICE"};
 static readonly string[] chants={"WE NEED\nSEATS","GREEN\nSPACES","CUT FIRE\nDELAYS","FUND\nSAFETY","CARE\nFOR ALL","END HOME-\nLESSNESS","LET US\nBREATHE","END THE\nGRIDLOCK","BRING BACK\nOUR RIDES","REHOUSE\nFAMILIES","CUT OUR\nBILLS","FAIR TAX\nNOW","LISTEN\nTO US"};
 public string Sign(int i){if(General)return i%2==0?"FAIR PAY":"ON STRIKE";int k=Cause==12&&Pending>=0?Pending:Cause;return (i%2==0?signs:chants)[k];}
 public static int SiteShare(int total,bool dual,bool branch){return dual?(branch?total/2:(total+1)/2):total;} public bool BlockWindow(float time){return Closures&&Figures&&Patrol<=Round&&Unrest>=30&&time>=11&&time<71;} public int MarchSize(){return Unrest<30?0:6+(Unrest-30)/7;}
}
public partial class CouncilSystem {
 void FindWalk(Entity hall,Panel panel){
  panel.Site=hall;var road=EntityManager.GetComponentData<Game.Buildings.Building>(hall).m_RoadEdge;
  if(!EntityManager.HasBuffer<N.SubLane>(road))return;
  var lanes=EntityManager.GetBuffer<N.SubLane>(road,true);
  float best=10000;
  for(int i=0;i<lanes.Length;i++){
   var l=lanes[i].m_SubLane;
   if(!EntityManager.HasComponent<N.PedestrianLane>(l)||!EntityManager.HasComponent<N.Curve>(l))continue;
   var curve=EntityManager.GetComponentData<N.Curve>(l);if(curve.m_Length<12)continue;
   var b=curve.m_Bezier;
   for(int j=1;j<20;j++){
    float t=j*.05f,u=1-t;
    Vector3 p=b.a*(u*u*u)+b.b*(3*u*u*t)+b.c*(3*u*t*t)+b.d*(t*t*t);
    float d=(p-panel.Hall+8*Vector3.up).sqrMagnitude;
    if(d>=best)continue;
    best=d;panel.Route=new[]{(Vector3)b.a,(Vector3)b.b,(Vector3)b.c,(Vector3)b.d};
    panel.Length=curve.m_Length;panel.Center=Mathf.Clamp(t,5/curve.m_Length,1-5/curve.m_Length);
   }
  }
  if(!panel.Secondary&&panel.Route!=null&&panel.State.Closures&&panel.State.Figures&&panel.State.Unrest>=30)PlanRoad(road);
 }
}
public sealed partial class Panel {
 public Panel Branch,Owner;public bool Secondary;public Vector3[] Route; public float Length,Center;public int MarchTick;
 public bool Closed;public Vector3 Crossing;
 class Walker {public Transform body,left,right,board;public TextMesh label;}
 List<Walker> crowd=new List<Walker>();
 List<Material> palette=new List<Material>();
 Font type;float elapsed;int last;bool failed,lastCampaign,lastParty;int lastFrameTick=-1;
 public Vector3 Point(float t){float u=1-t;return Route[0]*(u*u*u)+Route[1]*(3*u*u*t)+Route[2]*(3*u*t*t)+Route[3]*(t*t*t);}
 Transform Part(Transform parent,int color,Vector3 size,float x,float y,float z){
  var go=GameObject.CreatePrimitive(PrimitiveType.Cube);
  go.GetComponent<Collider>().enabled=false;
  go.GetComponent<Renderer>().sharedMaterial=palette[color];
  var tr=go.transform;tr.SetParent(parent,false);tr.localScale=size;tr.localPosition=new Vector3(x,y,z);return tr;
 }
 Transform Pivot(Transform p,float x,float y,float z){
  var tr=new GameObject("March").transform;tr.SetParent(p,false);tr.localPosition=new Vector3(x,y,z);return tr;
 }
 Walker Make(int i){
  if(palette.Count==0){
   var shader=Shader.Find("HDRP/Unlit")??Shader.Find("Unlit/Color")??Shader.Find("Sprites/Default");
   type=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
   foreach(string hex in new[]{"253449","B57048","FFEAB0","DB5046","257B85","74488C","EFA533","EDBD95"}){
    Color c;ColorUtility.TryParseHtmlString("#"+hex,out c);var mat=new Material(shader);
    if(mat.HasProperty("_UnlitColor"))mat.SetColor("_UnlitColor",c);else mat.color=c;
    palette.Add(mat);
   }
  }
  var w=new Walker();w.body=Pivot(transform,0,0,0);int coat=3+i%4;
  Part(w.body,coat,new Vector3(.42f,.64f,.27f),0,1.06f,0);
  Part(w.body,i%3==0?1:7,new Vector3(.27f,.32f,.27f),0,1.56f,0);
  Part(w.body,0,new Vector3(.29f,.1f,.29f),0,1.72f,0);
  w.left=Pivot(w.body,-.115f,.8f,0);w.right=Pivot(w.body,.115f,.8f,0);
  foreach(var leg in new[]{w.left,w.right})Part(leg,0,new Vector3(.16f,.78f,.18f),0,-.39f,0);
  Part(w.body,coat,new Vector3(.13f,.56f,.16f),-.27f,1.02f,0);
  Part(w.body,coat,new Vector3(.14f,.14f,.46f),.26f,1.24f,.16f);
  Part(w.body,1,new Vector3(.05f,1.45f,.05f),.26f,1.6f,.36f);
  w.board=Pivot(w.body,.26f,2.36f,.36f);
  Part(w.board,2,new Vector3(1.32f,.78f,.055f),0,0,0);
  var txt=Pivot(w.board,0,0,-.04f);w.label=txt.gameObject.AddComponent<TextMesh>();
  w.label.font=type;txt.GetComponent<Renderer>().sharedMaterial=type.material;
  w.label.fontSize=48;w.label.characterSize=.046f;w.label.anchor=TextAnchor.MiddleCenter;
  w.label.alignment=TextAlignment.Center;w.label.color=Color.black;
  return w;
 }
 void OnDestroy(){foreach(var m in palette)Destroy(m);}
 void LateUpdate(){
  if(failed)return;if(Secondary){if(Owner==null)return;MarchTick=Owner.MarchTick;State=Owner.State;}
  try{Animate();}catch(System.Exception ex){failed=true;Debug.LogException(ex);foreach(var w in crowd)w.body.gameObject.SetActive(false);}
 }
 void Animate(){
  avgFrame=Mathf.Lerp(avgFrame,Mathf.Clamp(Time.unscaledDeltaTime,.001f,.25f),.04f);if(!State.Adaptive||avgFrame<.027f)cap=16;else if(avgFrame>.045f)cap=6;else if(avgFrame>.034f)cap=10;bool voting=State.Campaign&&State.Unrest<30;bool party=State.Unrest<30&&(State.Celebrating||State.Memorial);if(party!=lastParty){elapsed=0;lastParty=party;}if(voting!=lastCampaign){elapsed=0;lastCampaign=voting;}if(Secondary)cap=Owner.cap;int n=Route==null||!State.Figures?0:Mathf.Min(Mathf.Min(cap,State.CrowdBudget),party?8:voting?6:State.MarchSize());
  n=Council.SiteShare(n,Secondary?Owner.Route!=null:Branch!=null&&Branch.Route!=null,Secondary);if(n==0){elapsed=0;last=MarchTick;if(crowd.Count==0||!crowd[0].body.gameObject.activeSelf)return;}
  if(n>0&&MarchTick==lastFrameTick)return;lastFrameTick=MarchTick;var cam=Camera.main;
  float dist=cam==null?float.MaxValue:(Hall-cam.transform.position).sqrMagnitude;if(dist>160000)n=0;else if(dist>40000){n=Mathf.Min(n,4);if(Time.frameCount%3!=0)return;}
  if(Route!=null&&(State.Unrest>=30||voting||party))elapsed+=Mathf.Clamp(MarchTick-last,0,128)/60f;if(n>0){if(crowd.Count<n)crowd.Add(Make(crowd.Count));}
  last=MarchTick;
  for(int i=0;i<crowd.Count;i++){
   var w=crowd[i];if(w.body.gameObject.activeSelf!=(i<n))w.body.gameObject.SetActive(i<n);
   if(i>=n)continue;
   float walk=party||voting&&State.Polling?Mathf.Repeat(9+i*2-elapsed*1.3f,12):Mathf.Max(0,9+i*.4f-elapsed*1.45f);
   float t=Mathf.Clamp01(Center+((i/2-3.5f)*1.19f+(i%2==0?-walk:walk))/Length);
   Vector3 dir=(Point(t+.001f)-Point(t-.001f)).normalized;
   Vector3 side=Vector3.Cross(Vector3.up,dir);
   Vector3 pos=Point(t)+side*(i%2==0?-.41f:.41f);
   if(Closed)pos+=Crossing*Mathf.Clamp01((elapsed-11)/4)*(i%2==0?.65f:1.18f);
   float step=Mathf.Sin(elapsed*8+i)*(walk>0?1:.08f);
   w.body.position=pos+Vector3.up*(.07f+.05f*Mathf.Abs(step));
   w.body.rotation=Quaternion.LookRotation(walk>0?dir*(i%2==0?1:-1):side);
   w.left.localRotation=Quaternion.Euler(step*29,0,0);w.right.localRotation=Quaternion.Euler(-step*29,0,0);
   w.board.rotation=cam.transform.rotation;
   string slogan=party?(State.Memorial?"IN MEMORY":"THANKS!"):voting&&State.Polling?"VOTE\nHERE":voting?(i%2==0?"CIVIC\nLIST":"REFORM"):State.Sign(i);if(w.label.text!=slogan)w.label.text=slogan;
  }
 }
}
}





