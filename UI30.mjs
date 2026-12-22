import assert from "node:assert/strict";
import {readFileSync} from "node:fs";
const src=readFileSync(new URL("./VoiceOfTheCitizens.js",import.meta.url));
const {default:register}=await import("data:text/javascript;base64,"+src.toString("base64"));
let wrapper, sent=[],cursor=0,state=[],row="9:4|2|-1|1|Jo: Hello|Lee to Jo #1: Hi";
globalThis.window={React:{Fragment:"fragment",createElement:(type,props,...children)=>({type,props,children}),useState(x){const i=cursor++;if(state[i]===undefined)state[i]=x;return [state[i],v=>state[i]=v]}}, "cs2/api":{bindValue:()=>0,useValue:()=>row,trigger:(a,b,v)=>sent.push(v)}};
register({extend(path,key,fn){assert.equal(key,"ChirpLayout");wrapper=fn("Original")}});
function render(index=9){cursor=0;let tree=wrapper({chirp:{entity:{index,version:4}}});assert.equal(tree.children[0].type,"Original");let d=tree.children[1];return d.type(d.props)}
function flat(el){return !el||!el.children?[]:[el,...el.children.flat().flatMap(flat)]}
const click=label=>flat(render()).find(x=>x.children.includes(label)).props.onClick({stopPropagation(){}});
assert.equal(render(1),null);click("Dislike 2");click("Locate");click("Replies 2");click("Reply");
flat(render()).find(x=>x.type==="input").props.onChange({target:{value:"I agree"}});click("Post");
assert.deepEqual(sent,["9:4|down","9:4|map","9:4|reply|0|I agree"]);
row="";assert.equal(render(),null);console.log("Chirper controls, vanilla isolation, targeted replies and stale entity checks passed");
