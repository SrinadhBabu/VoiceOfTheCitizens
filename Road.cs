using Game;
using Unity.Entities;
using UnityEngine;
using N=Game.Net;
using System.Collections.Generic;
namespace CivicVoice {
public partial class CouncilSystem {
 void ResetRoad(){RoadGuard.Target=Entity.Null;RoadGuard.Clear(EntityManager);}
 bool Usable(Entity e){
  return EntityManager.HasComponent<N.Road>(e)&&EntityManager.HasComponent<N.Edge>(e)&&
   !EntityManager.HasComponent<Game.Common.Deleted>(e)&&!EntityManager.HasComponent<Game.Tools.Temp>(e)&&
   !EntityManager.HasComponent<Game.Objects.UnderConstruction>(e);
 }
  bool Passable(Entity road,bool forward){
  if(!EntityManager.HasBuffer<N.SubLane>(road))return false;
  var list=EntityManager.GetBuffer<N.SubLane>(road,true);
  for(int i=0;i<list.Length;i++){
   var l=list[i].m_SubLane;
   if(!EntityManager.HasComponent<N.CarLane>(l)||!EntityManager.HasComponent<N.EdgeLane>(l)||EntityManager.HasComponent<Game.Common.Deleted>(l))continue;
   var car=EntityManager.GetComponentData<N.CarLane>(l);
   if(car.m_BlockageStart<=car.m_BlockageEnd||(car.m_Flags&(N.CarLaneFlags.PublicOnly|N.CarLaneFlags.Forbidden|N.CarLaneFlags.SideConnection))!=0)continue;
   var span=EntityManager.GetComponentData<N.EdgeLane>(l).m_EdgeDelta;
   if((span.y>span.x)==forward||(car.m_Flags&N.CarLaneFlags.Twoway)!=0)return true;
  }
  return false;
 }
 bool Detour(Entity road,bool reverse){
  var e=EntityManager.GetComponentData<N.Edge>(road);
  if(reverse){var swap=e.m_Start;e.m_Start=e.m_End;e.m_End=swap;}var seen=new HashSet<Entity>{e.m_Start};var todo=new Queue<Entity>();todo.Enqueue(e.m_Start);
  while(todo.Count>0&&seen.Count<96){
   var node=todo.Dequeue();if(!EntityManager.HasBuffer<N.ConnectedEdge>(node))continue;
   var edges=EntityManager.GetBuffer<N.ConnectedEdge>(node,true);
   for(int j=0;j<edges.Length;j++){
    var x=edges[j].m_Edge;if(x==road||!Usable(x))continue;
    var link=EntityManager.GetComponentData<N.Edge>(x);
    var next=link.m_Start==node?link.m_End:link.m_Start;
    if(seen.Contains(next)||!Passable(x,link.m_Start==node))continue;if(next==e.m_End)return true;if(seen.Add(next))todo.Enqueue(next);
   }
  }
  return false;
 }
 void PlanRoad(Entity road){
  if(!Usable(road)||!Detour(road,false)||!Detour(road,true)||!EntityManager.HasComponent<N.Curve>(road))return;
  var b=EntityManager.GetComponentData<N.Curve>(road).m_Bezier;
  Vector3 nearest=default(Vector3);float best=99999;
  var p=panel.Point(panel.Center);
  for(int i=0;i<=50;i++){
   float t=i*.02f,u=1-t;
   Vector3 v=b.a*(u*u*u)+b.b*(3*u*u*t)+b.c*(3*u*t*t)+b.d*(t*t*t);
   float d=(v-p).sqrMagnitude;if(d<best){best=d;nearest=v;}
  }
  if(best<4||best>225)return;
  panel.Crossing=nearest-p;RoadGuard.Target=road;
 }
}
public static class RoadGuard {
 public static Entity Target;
 static Entity active;
 static List<Entity> lanes=new List<Entity>();
 static Dictionary<Entity,N.CarLane> original=new Dictionary<Entity,N.CarLane>();
 public static void Register(UpdateSystem u){
  u.UpdateBefore<GraphBegin,Game.Pathfind.LanesModifiedSystem>(SystemUpdatePhase.ModificationEnd);
  u.UpdateAfter<GraphEnd,Game.Pathfind.LanesModifiedSystem>(SystemUpdatePhase.ModificationEnd);
  u.UpdateBefore<DriveBegin,Game.Simulation.CarNavigationSystem>(SystemUpdatePhase.GameSimulation);
  u.UpdateAfter<DriveEnd,Game.Simulation.CarNavigationSystem>(SystemUpdatePhase.GameSimulation);
 }
 static bool Valid(EntityManager em,Entity e){return em.HasComponent<N.CarLane>(e)&&!em.HasComponent<Game.Common.Deleted>(e);}
 static void Notify(EntityManager em){
  foreach(var l in lanes)if(Valid(em,l)&&!em.HasComponent<Game.Common.PathfindUpdated>(l))em.AddComponent<Game.Common.PathfindUpdated>(l);
 }
 public static void Clear(EntityManager em){
  Restore(em);if(lanes.Count>0)Notify(em);lanes.Clear();active=Entity.Null;
  if(CouncilSystem.panel!=null)CouncilSystem.panel.Closed=false;
 }
 static bool Wanted(EntityManager em){
  var p=CouncilSystem.panel;
  return p!=null&&Target!=Entity.Null&&p.BlockTime()&&em.HasBuffer<N.SubLane>(Target)&&!em.HasComponent<Game.Common.Deleted>(Target);
 }
 public static void Graph(EntityManager em){
  if(active!=Entity.Null&&(active!=Target||!Wanted(em)||lanes.Exists(l=>!Valid(em,l))))Clear(em);
  if(!Wanted(em))return;
  if(active==Entity.Null){
   var list=em.GetBuffer<N.SubLane>(Target,true);
   for(int i=0;i<list.Length;i++){
    var l=list[i].m_SubLane;
    if(!Valid(em,l))continue;
    var data=em.GetComponentData<N.CarLane>(l);
    if((data.m_Flags&N.CarLaneFlags.Highway)!=0){lanes.Clear();return;}
    lanes.Add(l);
   }
   if(lanes.Count==0)return;
   active=Target;Notify(em);CouncilSystem.panel.Closed=true;CouncilSystem.panel.State.Print("Traffic","Protesters occupy the City Hall block. Drivers seek detours.",-1);
  }
  Apply(em);
 }
 public static void Apply(EntityManager em){
  if(active==Entity.Null||original.Count!=0)return;
  try{
   foreach(var l in lanes){
    if(!Valid(em,l))continue;
    var d=em.GetComponentData<N.CarLane>(l);
    if(d.m_BlockageStart<=d.m_BlockageEnd)continue;
    original[l]=d;d.m_BlockageStart=0;d.m_BlockageEnd=255;em.SetComponentData(l,d);
   }
  }catch{Restore(em);throw;}
 }
 public static void Restore(EntityManager em){
  foreach(var pair in original){
   if(!Valid(em,pair.Key))continue;
   var d=em.GetComponentData<N.CarLane>(pair.Key);
   if(d.m_BlockageStart!=0||d.m_BlockageEnd!=255)continue;
   d.m_BlockageStart=pair.Value.m_BlockageStart;d.m_BlockageEnd=pair.Value.m_BlockageEnd;em.SetComponentData(pair.Key,d);
  }
  original.Clear();
 }
}
public partial class GraphBegin:GameSystemBase {protected override void OnUpdate(){RoadGuard.Graph(EntityManager);}}
public partial class GraphEnd:GameSystemBase {protected override void OnUpdate(){RoadGuard.Restore(EntityManager);}}
public partial class DriveBegin:GameSystemBase {protected override void OnUpdate(){RoadGuard.Apply(EntityManager);}}
public partial class DriveEnd:GameSystemBase {protected override void OnUpdate(){RoadGuard.Restore(EntityManager);}}
public sealed partial class Panel {
 public bool BlockTime(){return !failed&&Route!=null&&State.BlockWindow(elapsed);}
}
}

