using System;
using System.Collections.Generic;
using Unity.Entities;
using Unity.Collections;
using B=Game.Buildings;
using C=Game.Citizens;
using A=Game.Agents;
using S=Game.Simulation;
using T=Game.Routes.TransportLine;
using Game.Areas;
namespace CivicVoice {
public partial class CouncilSystem {
 EntityQuery freeResidents30,households30,shops30,fires30,floods30;
 readonly Dictionary<Entity,int> districtIndex=new Dictionary<Entity,int>();
 readonly long[] earnings=new long[64],values=new long[64];
 readonly int[] sample=new int[64];
 readonly Dictionary<Entity,int> previousLand=new Dictionary<Entity,int>();
 struct Visitor {public Entity person,home,site;public int turn;}
 readonly List<Visitor> visitors=new List<Visitor>();
 Entity strikeLine;float oldInterval,newInterval;
 int lastPatrol=-20,lastMove=-40;
 void Setup30(){
  freeResidents30=GetEntityQuery(ComponentType.ReadOnly<C.Citizen>(),ComponentType.ReadOnly<C.HouseholdMember>(),ComponentType.ReadOnly<C.CurrentBuilding>(),ComponentType.ReadWrite<C.TripNeeded>(),ComponentType.Exclude<C.TravelPurpose>(),ComponentType.Exclude<C.HealthProblem>(),ComponentType.Exclude<Game.Common.Deleted>(),ComponentType.Exclude<Game.Tools.Temp>());
  households30=GetEntityQuery(ComponentType.ReadOnly<C.Household>(),ComponentType.ReadOnly<B.PropertyRenter>(),ComponentType.Exclude<A.MovingAway>(),ComponentType.Exclude<Game.Common.Deleted>(),ComponentType.Exclude<Game.Tools.Temp>());
  shops30=GetEntityQuery(ComponentType.ReadOnly<Game.Companies.CommercialCompany>(),ComponentType.ReadOnly<B.PropertyRenter>(),ComponentType.Exclude<A.PropertySeeker>(),ComponentType.Exclude<A.MovingAway>(),ComponentType.Exclude<Game.Common.Deleted>(),ComponentType.Exclude<Game.Tools.Temp>());
  fires30=CountOf(ComponentType.ReadOnly<Game.Events.OnFire>());floods30=CountOf(ComponentType.ReadOnly<Game.Events.Flooded>());
 }
 // Sample a rotating set of chunks. Never allocate one entity per resident.
 List<Entity> Sample30(EntityQuery query,int turn,int budget){
  var result=new List<Entity>(budget);
  using(var chunks=query.ToArchetypeChunkArray(Allocator.Temp)){
   var handle=EntityManager.GetEntityTypeHandle();
   for(int k=0;k<Math.Min(chunks.Length,16)&&result.Count<budget;k++){
    var part=chunks[(turn*17+k)%chunks.Length].GetNativeArray(handle);
    for(int i=0;i<Math.Min(24,part.Length)&&result.Count<budget;i++)result.Add(part[(turn+i)%part.Length]);
   }
  }
  return result;
 }
 bool Alive30(Entity e){return e!=Entity.Null&&EntityManager.Exists(e)&&!EntityManager.HasComponent<Game.Common.Deleted>(e);}
 bool Site30(Entity e){return Alive30(e)&&EntityManager.HasComponent<B.Building>(e)&&!EntityManager.HasComponent<B.Abandoned>(e)&&!EntityManager.HasComponent<Game.Events.InDanger>(e);}
 Entity Area30(Entity e){return EntityManager.HasComponent<CurrentDistrict>(e)?EntityManager.GetComponentData<CurrentDistrict>(e).m_District:Entity.Null;}
 void Income30(Council s){
  int n=panel.Localities.Count;if(n==0)return;
  districtIndex.Clear();for(int i=0;i<n;i++){districtIndex[panel.Localities[i]]=i;earnings[i]=values[i]=sample[i]=0;}
  long total=0;int count=0;
  foreach(var h in Sample30(households30,s.Round,s.Mode==0?96:336)){
   var house=EntityManager.GetComponentData<B.PropertyRenter>(h).m_Property;
   if(!Site30(house)||!districtIndex.TryGetValue(Area30(house),out int k))continue;
   var road=EntityManager.GetComponentData<B.Building>(house).m_RoadEdge;
   if(!EntityManager.HasComponent<Game.Net.LandValue>(road))continue;
   int income=EntityManager.GetComponentData<C.Household>(h).m_Income;
   earnings[k]+=income;total+=income;count++;sample[k]++;
   values[k]+=(int)EntityManager.GetComponentData<Game.Net.LandValue>(road).m_LandValue;
  }
  if(previousLand.Count>128)previousLand.Clear();
  for(int i=0;i<n;i++){
   s.Means[i]=0;s.Gentrifying[i]=false;if(sample[i]<3)continue;
   var key=panel.Localities[i];var value=(int)(values[i]/sample[i]);
   s.Means[i]=earnings[i]/sample[i]<total*8/(10*count)?-1:earnings[i]/sample[i]>total*12/(10*count)?1:0;
   s.Gentrifying[i]=previousLand.TryGetValue(key,out int prev)&&prev>0&&value>prev*1.15&&s.Means[i]<=0;
   previousLand[key]=value;s.Land[i]=value;
  }
 }
 void Return30(Council s){
  for(int i=visitors.Count-1;i>=0;i--){
   var v=visitors[i];
   if(!Alive30(v.person)||!Site30(v.home)||!EntityManager.HasBuffer<C.TripNeeded>(v.person)||s.Round-v.turn>16){visitors.RemoveAt(i);continue;}
   if(!EntityManager.HasComponent<C.CurrentBuilding>(v.person)||EntityManager.HasComponent<C.TravelPurpose>(v.person))continue;
   var at=EntityManager.GetComponentData<C.CurrentBuilding>(v.person).m_CurrentBuilding;
   var family=EntityManager.HasComponent<C.HouseholdMember>(v.person)?EntityManager.GetComponentData<C.HouseholdMember>(v.person).m_Household:Entity.Null;if(!EntityManager.HasComponent<B.PropertyRenter>(family)||EntityManager.GetComponentData<B.PropertyRenter>(family).m_Property!=v.home){visitors.RemoveAt(i);continue;}var trips=EntityManager.GetBuffer<C.TripNeeded>(v.person);
   if(at==v.site&&trips.Length==0){trips.Add(new C.TripNeeded{m_Purpose=C.Purpose.GoingHome,m_TargetAgent=v.home});s.HomeTrips++;visitors.RemoveAt(i);}
   else if(at!=v.site&&trips.Length==0)visitors.RemoveAt(i);
  }
 }
 void Visitors30(Council s){
  if(!s.Travel||!s.Assembly||visitors.Count>=12)return;
  var sites=new List<Entity>(4);
  if(panel.HasHall&&Site30(panel.Site))sites.Add(panel.Site);
  if(panel.Branch!=null&&panel.Branch.HasHall&&Site30(panel.Branch.Site))sites.Add(panel.Branch.Site);
  if(s.Polling)foreach(var q in new[]{queries[0],postOffices})foreach(var site in Sample30(q,s.Round,4))if(Site30(site)&&!sites.Contains(site)){sites.Add(site);break;}
  if(sites.Count==0)return;
  int allowance=s.Mode==0?1:s.Mode==1?3:5;
  foreach(var p in Sample30(freeResidents30,s.Round,120)){
   var citizen=EntityManager.GetComponentData<C.Citizen>(p);
   if(citizen.GetAge()!=C.CitizenAge.Adult||(citizen.m_State&(C.CitizenFlags.Commuter|C.CitizenFlags.Tourist))!=0)continue;
   var h=EntityManager.GetComponentData<C.HouseholdMember>(p).m_Household;
   if(!EntityManager.HasComponent<B.PropertyRenter>(h)||EntityManager.HasComponent<A.MovingAway>(h))continue;
   var home=EntityManager.GetComponentData<B.PropertyRenter>(h).m_Property;
   if(!Site30(home)||EntityManager.GetComponentData<C.CurrentBuilding>(p).m_CurrentBuilding!=home)continue;
   if(s.Celebrating&&s.FestivalArea>=0&&s.FestivalArea<panel.Localities.Count&&Area30(home)!=panel.Localities[s.FestivalArea])continue;if(s.Unrest>=30&&s.FocusArea<panel.Localities.Count&&Area30(home)!=panel.Localities[s.FocusArea])continue;
   var trip=EntityManager.GetBuffer<C.TripNeeded>(p);if(trip.Length!=0||visitors.Exists(v=>v.person==p))continue;
   Entity dest=sites[s.HumanTrips%sites.Count];
   trip.Add(new C.TripNeeded{m_TargetAgent=dest,m_Purpose=C.Purpose.Traveling});
   visitors.Add(new Visitor{person=p,home=home,site=dest,turn=s.Round});s.HumanTrips++;
   if(--allowance==0||visitors.Count>=12)break;
  }
 }
 void Restore30(){
  if(strikeLine!=Entity.Null&&EntityManager.HasComponent<T>(strikeLine)){
   var line=EntityManager.GetComponentData<T>(strikeLine);
   if(line.m_VehicleInterval==newInterval){line.m_VehicleInterval=oldInterval;EntityManager.SetComponentData(strikeLine,line);}
  }
  strikeLine=Entity.Null;
 }
 void Transit30(Council s){
  if(!s.SlowTransit||s.Strike==0){Restore30();return;}
  if(strikeLine!=Entity.Null)return;
  foreach(var route in Sample30(lines,s.Round,8)){
   var line=EntityManager.GetComponentData<T>(route);if(!(line.m_VehicleInterval>0&&line.m_VehicleInterval<3600))continue;
   oldInterval=line.m_VehicleInterval;newInterval=oldInterval*(s.General?2f:1.5f);
   line.m_VehicleInterval=newInterval;EntityManager.SetComponentData(route,line);strikeLine=route;break;
  }
 }
 void Patrol30(Council s){
  if(s.Unrest<30||(!s.Police&&!s.CrimeImpact))return;
  var office=panel.Branch;
  foreach(var e in new[]{panel.HasHall?panel.Site:Entity.Null,office!=null&&office.HasHall?office.Site:Entity.Null}){
   if(!Site30(e)||!EntityManager.HasComponent<B.CrimeProducer>(e))continue;
   var cp=EntityManager.GetComponentData<B.CrimeProducer>(e);
   if(s.CrimeImpact&&s.ProtestAge>=5&&s.Round%4==0&&cp.m_Crime<1f){cp.m_Crime=Math.Min(1f,cp.m_Crime+.02f);EntityManager.SetComponentData(e,cp);}
   if(!s.Police||s.Round-lastPatrol<8||Alive30(cp.m_PatrolRequest))continue;
   var request=EntityManager.CreateEntity(typeof(S.ServiceRequest),typeof(S.PolicePatrolRequest),typeof(S.RequestGroup));
   EntityManager.SetComponentData(request,new S.PolicePatrolRequest(e,.65f));EntityManager.SetComponentData(request,new S.RequestGroup(32));
   lastPatrol=s.Round;s.Dispatches++;
  }
 }
 void Economy30(Council s){
  if(!s.Economy||s.Round-lastMove<32)return;
  if(s.Hardship>=12)foreach(var h in Sample30(households30,s.Round,24)){
   var home=EntityManager.GetComponentData<B.PropertyRenter>(h).m_Property;
   if(!Site30(home)||EntityManager.GetComponentData<C.Household>(h).m_Income>0)continue;
   EntityManager.AddComponentData(h,new A.MovingAway{m_Reason=A.MoveAwayReason.NotHappy});lastMove=s.Round;
   s.Bulletin30("A household starts moving away after prolonged dissatisfaction.",-1);return;
  }
  if(s.TaxStress>=8)foreach(var shop in Sample30(shops30,s.Round,8)){
   if(!Site30(EntityManager.GetComponentData<B.PropertyRenter>(shop).m_Property))continue;
   EntityManager.AddComponentData(shop,new A.PropertySeeker());lastMove=s.Round;
   s.Bulletin30("A shop begins looking for new premises after high commercial taxes.",-1);return;
  }
 }
 void LiveReview30(Council s){
  try{
   Return30(s);Visitors30(s);Patrol30(s);Transit30(s);Economy30(s);
   s.NativeStatus="Trips requested "+s.HumanTrips+"   /   Returns "+s.HomeTrips+"   /   Patrols "+s.Dispatches+(strikeLine!=Entity.Null?"   /   Slower line":"");
  }catch(Exception ex){
   s.Travel=s.Police=s.CrimeImpact=s.Economy=s.SlowTransit=false;visitors.Clear();Restore30();
   s.NativeStatus="Live effects paused • "+ex.GetType().Name;
   UnityEngine.Debug.LogWarning("Living Society live effects paused: "+ex);
  }
 }
 internal void Before30(){Restore30();ClearChirps();}
 void Reset30(){visitors.Clear();previousLand.Clear();strikeLine=Entity.Null;lastMove=-40;lastPatrol=-20;}
}
}
