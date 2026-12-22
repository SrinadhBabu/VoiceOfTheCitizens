using Unity.Entities;
using Unity.Collections;
using Game.Prefabs;
using UnityEngine;
using B=Game.Buildings;
namespace CivicVoice {
public partial class CouncilSystem {
 EntityQuery demand,admin,removed,postOffices,welfare;
 Game.Tools.ToolSystem tools;
 Entity edited;
 float original,written;
 int evictions;
 bool conflict;
 void CreateEffects(){
  demand=GetEntityQuery(ComponentType.ReadWrite<DemandParameterData>());
  welfare=CountOf(ComponentType.ReadOnly<B.WelfareOffice>());postOffices=CountOf(ComponentType.ReadOnly<B.PostFacility>());admin=CountOf(ComponentType.ReadOnly<B.AdminBuilding>());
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
 bool PollSite(EntityQuery query,string label,Panel panel){
  using(var sites=query.ToEntityArray(Allocator.Temp)){
   for(int i=0;i<sites.Length&&i<8;i++){
    var e=sites[i];if(!EntityManager.HasComponent<Game.Objects.Transform>(e))continue;
    var p=EntityManager.GetComponentData<Game.Objects.Transform>(e).m_Position;
    panel.Hall=new Vector3(p.x,p.y+8,p.z);FindWalk(e,panel);
    if(panel.Route!=null){panel.HasHall=true;panel.SiteName=label;return true;}
   }
  }return false;
 }
 void LocateHall(){
  LocatePrimary();
  if(panel.Branch!=null){panel.Branch.Route=null;panel.Branch.HasHall=false;}
  var s=panel.State;
  if(!s.Figures||s.Unrest<30&&!s.Campaign&&!s.Celebrating)return;
  try{
   if(s.Polling&&panel.Route==null&&!PollSite(queries[0],"School",panel))PollSite(postOffices,"Post facility",panel);
   if(welfare.IsEmptyIgnoreFilter)return;
   if(panel.Branch==null){
    var obj=new GameObject("Civic welfare events");
    obj.transform.SetParent(panel.transform,false);
    var b=obj.AddComponent<Panel>();b.Secondary=true;b.Owner=panel;panel.Branch=b;
   }
   panel.Branch.State=s;
   PollSite(welfare,"Welfare office",panel.Branch);
  }catch(System.Exception ex){Debug.LogException(ex);if(panel.Branch!=null)panel.Branch.Route=null;}
 }
 void LocatePrimary(){
  RoadGuard.Target=Entity.Null;panel.HasHall=false;panel.Route=null;
    panel.SiteName="City Hall";
  if(panel.State.Unrest<30){
   if(!panel.State.Campaign&&!panel.State.Celebrating)return;
   try{
    if(panel.State.Polling&&admin.IsEmptyIgnoreFilter&&PollSite(queries[0],"School",panel))return;
    if(panel.State.Polling&&admin.IsEmptyIgnoreFilter&&PollSite(postOffices,"Post facility",panel))return;
   }catch(System.Exception ex){Debug.LogException(ex);panel.Route=null;}
  }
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
    panel.HasHall=true;try{FindWalk(e,panel);}catch(System.Exception ex){Debug.LogException(ex);}break;
   }
  }
 }
}
public sealed partial class Panel {
 public string SiteName="City Hall";public Vector3 Hall;public bool HasHall;
 void Rally(Council s,float scale){
  if(!s.Figures||!HasHall||s.Unrest<30&&!s.Campaign&&!s.Celebrating||Event.current.type!=EventType.Repaint)return;
  var camera=Camera.main;if(camera==null)return;
  var point=camera.WorldToScreenPoint(Hall);if(point.z<=0||point.z>2000)return;
  float x=point.x/scale-85,y=(Screen.height-point.y)/scale-54;
  if(s.Unrest<30){Fill(x,y,206,54,navy);Text(x+8,y,190,s.Celebrating?"CELEBRATION":s.Polling?"POLLING SITE":"CAMPAIGN RALLY",13,mint,true);Text(x+8,y+23,190,SiteName+" / simulated",12,white);return;}
  Fill(x,y,206,54,navy);Text(x+9,y+1,195,Closed?"ROAD BLOCKADE":Secondary?"WELFARE RALLY":"CITY HALL RALLY",13,rose,true);
  Text(x+9,y+24,193,Route==null?"No sidewalk":s.Sign(0).Replace("\n"," "),12,gold,true);
 }
}
}





