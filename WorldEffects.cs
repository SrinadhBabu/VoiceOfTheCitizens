using Unity.Entities;
using Unity.Collections;
using Game.Prefabs;
using UnityEngine;
using B=Game.Buildings;
namespace CivicVoice {
public partial class CouncilSystem {
 EntityQuery demand,admin,removed;
 Game.Tools.ToolSystem tools;
 Entity edited;
 float original,written;
 int evictions;
 bool conflict;
 void CreateEffects(){
  demand=GetEntityQuery(ComponentType.ReadWrite<DemandParameterData>());
  admin=CountOf(ComponentType.ReadOnly<B.AdminBuilding>());
  removed=GetEntityQuery(ComponentType.ReadOnly<Game.Common.Deleted>(),ComponentType.ReadOnly<B.ResidentialProperty>(),ComponentType.ReadOnly<B.Renter>(),ComponentType.Exclude<Game.Tools.Temp>());
 }
 void CheckHomes(){
  if(panel==null||tools==null||!(tools.activeTool is Game.Tools.BulldozeToolSystem)||removed.IsEmptyIgnoreFilter)return;
  using(var homes=removed.ToEntityArray(Allocator.Temp)){
   for(int i=0;i<homes.Length;i++){
    var tenants=EntityManager.GetBuffer<B.Renter>(homes[i],true);
    for(int j=0;j<tenants.Length;j++)if(EntityManager.HasComponent<Game.Citizens.Household>(tenants[j].m_Renter)){evictions++;break;}
   }
  }
 }
 void UndoDemand(){
  if(edited==Entity.Null)return;
  if(EntityManager.Exists(edited)&&EntityManager.HasComponent<DemandParameterData>(edited)){
   var d=EntityManager.GetComponentData<DemandParameterData>(edited);
   if(d.m_HouseholdSpawnSpeedFactor==written){d.m_HouseholdSpawnSpeedFactor=original;EntityManager.SetComponentData(edited,d);}
  }
  edited=Entity.Null;
 }
 void AdjustDemand(Council s){
  if(!s.Growth||conflict||demand.CalculateEntityCount()!=1){UndoDemand();s.Growth=false;return;}
  var e=demand.GetSingletonEntity();
  if(e!=edited)UndoDemand();
  var d=EntityManager.GetComponentData<DemandParameterData>(e);
  if(edited==Entity.Null){original=d.m_HouseholdSpawnSpeedFactor;edited=e;}
  else if(written!=d.m_HouseholdSpawnSpeedFactor){edited=Entity.Null;conflict=true;s.Growth=false;s.Print("Growth","Another mod changed migration. Growth adjustment paused.",0);return;}
  written=original*(1+s.GrowthPercent/100f);
  d.m_HouseholdSpawnSpeedFactor=written;EntityManager.SetComponentData(e,d);
 }
 void LocateHall(){
  RoadGuard.Target=Entity.Null;panel.HasHall=false;panel.Route=null;
  if(panel.State.Unrest<30)return;
  var prefabs=World.GetExistingSystemManaged<PrefabSystem>();
  if(prefabs==null)return;
  using(var halls=admin.ToEntityArray(Allocator.Temp)){
   for(int i=0;i<halls.Length;i++){
    var e=halls[i];
    if(!EntityManager.HasComponent<PrefabRef>(e)||!EntityManager.HasComponent<Game.Objects.Transform>(e))continue;
    var title=prefabs.GetPrefabName(EntityManager.GetComponentData<PrefabRef>(e).m_Prefab);
    if(title==null||title.Replace(" ","").IndexOf("CityHall",System.StringComparison.OrdinalIgnoreCase)<0)continue;
    var t=EntityManager.GetComponentData<Game.Objects.Transform>(e);
    panel.Hall=new Vector3(t.m_Position.x,t.m_Position.y+8,t.m_Position.z);
    panel.HasHall=true;try{FindWalk(e);}catch(System.Exception ex){Debug.LogException(ex);}break;
   }
  }
 }
}
public sealed partial class Panel {
 public Vector3 Hall;public bool HasHall;
 void Rally(Council s,float scale){
  if(!HasHall||s.Unrest<30||Event.current.type!=EventType.Repaint)return;
  var camera=Camera.main;if(camera==null)return;
  var point=camera.WorldToScreenPoint(Hall);if(point.z<=0||point.z>2000)return;
  float x=point.x/scale-85,y=(Screen.height-point.y)/scale-54;
  Fill(x,y,206,54,navy);Text(x+9,y+1,195,Closed?"ROAD BLOCKADE":"CITY HALL RALLY",13,rose,true);
  Text(x+9,y+24,193,Route==null?"No sidewalk":s.Sign(0).Replace("\n"," "),12,gold,true);
 }
}
}




