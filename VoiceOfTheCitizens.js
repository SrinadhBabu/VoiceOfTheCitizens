export default function register(registry) {
 const React=window.React, api=window["cs2/api"];
 const h=React.createElement, binding=api.bindValue("civicVoice30","threads","");
 const send=(key,action)=>api.trigger("civicVoice30","act",key+"|"+action);
 const stop=e=>e.stopPropagation();
 function Discussion({id}){
   const raw=api.useValue(binding)||"";
   const [open,setOpen]=React.useState(false);
   const [draft,setDraft]=React.useState("");
   const [to,setTo]=React.useState(-1);
   const row=raw.split("\n").find(r=>r.indexOf(id+"|")===0);
   if(!row)return null;
   const [,down,mine,hasPlace,...items]=row.split("|");
   const btn=(label,action,active=false)=>h("button",{type:"button",onClick:e=>{stop(e);action()},style:{
     backgroundColor:active?"#953f4c":"#e0eff3",color:active?"#ffffff":"#135269",borderRadius:"4rem",padding:"4rem 7rem",marginRight:"4rem",fontSize:"13rem",pointerEvents:"auto"}},label);
   const post=()=>{if(!draft.trim()||items.length>=9)return;send(id,"reply|"+to+"|"+draft.trim());setDraft("");setTo(-1)};
   return h("div",{onClick:stop,onMouseDown:stop,onKeyDown:stop,style:{backgroundColor:"#ffffff",padding:"7rem 10rem",color:"#284958",fontSize:"14rem",pointerEvents:"auto"}},
     h("div",{style:{display:"flex",flexDirection:"row"}},btn("Dislike "+down,()=>send(id,"down"),mine==="-1"),
       btn((open?"Hide":"Replies")+" "+items.length,()=>setOpen(!open)),hasPlace==="1"?btn("Locate",()=>send(id,"map")):null),
     open?h("div",null,...items.map((text,i)=>h("div",{key:i,style:{padding:"6rem 0rem"}},h("div",null,"#"+(i+1)+" "+text),items.length<9?btn("Reply",()=>setTo(i)):null)),
       items.length<9?h("div",null,to>=0?btn("To #"+(to+1)+" · cancel",()=>setTo(-1)):null,
         h("input",{type:"text",value:draft,maxLength:80,placeholder:"Reply as Mayor",onChange:e=>setDraft(e.target.value.slice(0,80)),onKeyDown:e=>{stop(e);if(e.key==="Enter")post()},style:{width:"70%",height:"26rem",color:"#143344",backgroundColor:"#ecf3f5"}}),
         btn("Post",post)):h("div",null,"Discussion closed")):null);
 }
 registry.extend("game-ui/game/components/chirper/items/chirp-layout.tsx","ChirpLayout",Original=>function CivicChirp(props){
   const e=props.chirp&&props.chirp.entity;
   return h(React.Fragment,null,h(Original,props),e?h(Discussion,{id:e.index+":"+e.version,key:e.index+":"+e.version}):null);
 });
}
