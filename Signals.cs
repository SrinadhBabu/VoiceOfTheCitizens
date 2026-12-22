using Unity.Entities;
using Unity.Collections;
using Game.Areas;
using Game.City;
using Game.Simulation;
using Game.Prefabs;
using B=Game.Buildings;
using UnityEngine;
namespace CivicVoice {
public partial class CouncilSystem {
 EntityQuery zones,lines,homes,services;
 int lastFlow=-1,lastLines=-1,lastBudget=-1,lastHomes=-1,lastAir=-1;
 float lastFee=-1;
 bool restored,autoSafe=true;
 string tracked;
 void Setup(){
  zones=GetEntityQuery(ComponentType.ReadOnly<District>(),ComponentType.ReadOnly<Geometry>(),ComponentType.Exclude<Game.Common.Deleted>(),ComponentType.Exclude<Game.Tools.Temp>());
  services=GetEntityQuery(ComponentType.ReadOnly<ServiceData>());
  lines=GetEntityQuery(ComponentType.ReadOnly<Game.Routes.TransportLine>(),ComponentType.Exclude<Game.Common.Deleted>(),ComponentType.Exclude<Game.Tools.Temp>());
  homes=CountOf(ComponentType.ReadOnly<B.ResidentialProperty>());
 }
 void ResetSignals(){restored=false;autoSafe=true;tracked=null;lastFlow=lastLines=lastHomes=lastBudget=lastAir=-1;lastFee=-1;}
 void ReadAreas(Council s){
  var names=World.GetExistingSystemManaged<Game.UI.NameSystem>();
  var air=World.GetExistingSystemManaged<AirPollutionSystem>();
  s.ClearDistricts();panel.Areas.Clear();panel.Localities.Clear();panel.Centers.Clear();
  if(zones.IsEmptyIgnoreFilter)return;
  using(var districts=zones.ToEntityArray(Allocator.Temp)){
   int count=Mathf.Min(districts.Length,64);
   int[] sites=new int[count];var byId=new System.Collections.Generic.Dictionary<Entity,int>();for(int j=0;j<count;j++)byId[districts[j]]=j;
   for(int k=0;k<5;k++){
    using(var locations=queries[k].ToEntityArray(Allocator.Temp)){
     for(int i=0;i<locations.Length;i++){
      if(!EntityManager.HasComponent<CurrentDistrict>(locations[i]))continue;var d=EntityManager.GetComponentData<CurrentDistrict>(locations[i]).m_District;
      if(d==Entity.Null)continue;
      int slot;if(byId.TryGetValue(d,out slot))sites[slot]++;
     }
    }
   }
   NativeArray<AirPollution> map=default;
   if(air!=null){map=air.GetMap(true,out var job);job.Complete();}
   int worst=0;
   for(int j=0;j<count;j++){
    var d=districts[j];var center=EntityManager.GetComponentData<Geometry>(d).m_CenterPosition;
    int smog=map.IsCreated&&map.Length>0?AirPollutionSystem.GetPollution(center,map).m_Pollution:0;
    worst=Mathf.Max(worst,smog);
    string name=names==null?null:names.GetRenderedLabelName(d);
    if(string.IsNullOrWhiteSpace(name))name="District "+(j+1);
    panel.Localities.Add(d);panel.Centers.Add((Vector3)center);panel.Areas.Add(new Vector2(center.x,center.z));s.District(name.Length>36?name.Substring(0,36):name,sites[j],smog);
   }
   if(worst>20&&(lastAir<=20||worst>lastAir+15))s.Signal("Clean air","Residents demand action on air pollution.",-2);
   lastAir=worst;Income30(s);
  }
 }
 void Signals(Council s,Entity e){
  var stats=World.GetExistingSystemManaged<CityStatisticsSystem>();if(stats!=null&&stats.sampleCount>0)s.Jobs(stats.GetStatisticValue(StatisticType.Unemployed,0));
  int roads=World.GetExistingSystemManaged<TrafficFlowSystem>()?.cityAverageTrafficFlow??-1;
  if(roads>=0&&lastFlow>=0&&roads<lastFlow-7)s.Signal("Traffic","Traffic flow is down. Commuters want faster routes.",-2);
  lastFlow=roads;
  int l=lines.CalculateEntityCount(),h=homes.CalculateEntityCount();
  if(lastLines>=0&&l!=lastLines)s.Signal("Transit",l>lastLines?"New transit lines win commuter support.":"Transit cuts leave fewer routes.",l>lastLines?2:-2);
  if(evictions>0){s.Signal("Housing","Occupied homes demolished. Families seek rehousing.",-4);evictions=0;}else if(lastHomes>h)s.Signal("Housing","Fewer residential buildings. Tenants fear displacement.",-1);
  lastHomes=h;lastLines=l;
  if(EntityManager.HasBuffer<ServiceFee>(e)){
   var fees=EntityManager.GetBuffer<ServiceFee>(e,true);
   for(int i=0;i<fees.Length;i++)if(fees[i].m_Resource==PlayerResource.Electricity){
    float fee=fees[i].m_Fee;if(lastFee>=0&&fee>lastFee)s.Signal("Power","Shopkeepers challenge higher electricity prices.",-2);lastFee=fee;
   }
  }
  var budget=World.GetExistingSystemManaged<CityServiceBudgetSystem>();
  if(budget!=null)using(var svc=services.ToEntityArray(Allocator.Temp)){
   for(int i=0;i<svc.Length;i++)if(EntityManager.GetComponentData<ServiceData>(svc[i]).m_Service==CityService.PoliceAndAdministration){
    int b=budget.GetServiceBudget(svc[i]);if(lastBudget>b)s.Signal("Safety","Police budget cuts raise safety concerns.",-2);lastBudget=b;break;
   }
  }
 }
 void CivicReview(Council s){
  var e=city.GetSingletonEntity();var clock=World.GetExistingSystemManaged<TimeSystem>();
  if(clock==null)return;
  var now=clock.GetCurrentDateTime();
  tools=World.GetExistingSystemManaged<Game.Tools.ToolSystem>();Signals(s,e);s.CheckUnrest();AdjustDemand(s);
  if(s.Round%(s.Mode==0?8:4)==1||now.Year>=s.Election||s.Districts.Count==0&&!zones.IsEmptyIgnoreFilter)ReadAreas(s);
  s.DisasterCount=fires30.CalculateEntityCount()+floods30.CalculateEntityCount();s.CurrentYear=now.Year;s.CountVotes(now.Month);s.SocietyReview();s.CivicCycle();int prior=s.Week;int cost=s.Review(now);s.Polling=s.Campaign&&now.Month==12;LocateHall();LiveReview30(s);
  if(cost!=0&&EntityManager.HasComponent<PlayerMoney>(e)){
   var money=EntityManager.GetComponentData<PlayerMoney>(e);
   if(!money.m_Unlimited&&money.money>5000&&money.money<int.MaxValue-5000){
    money.Add(cost);EntityManager.SetComponentData(e,money);s.Print("Treasury","Weekly civic impact "+cost,System.Math.Sign(cost));
   }
  }
  s.LivingReview();if(prior!=s.Week&&tracked!=null&&autoSafe)s.Store(System.IO.Path.Combine(Application.persistentDataPath,"MandateAuto"));
 }
}
public sealed partial class Council {
 public void Signal(string topic,string note,int delta){int k=System.Array.IndexOf(new[]{"Clean air","Traffic","Transit","Housing","Power","Safety"},topic);if(k>=0){if(delta<0)Cause=k==5?3:6+k;else if(Cause==(k==5?3:6+k))Cause=12;}Shift(delta);Print(topic,note,System.Math.Sign(delta));}
}
}








