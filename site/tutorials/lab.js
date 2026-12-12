(() => {
"use strict";
const lessons=[
["foundations","SVG foundations","Coordinates, primitives, groups and reusable paint.","Change the viewBox, add a shape, and reuse a gradient.","primitives"],
["weekend-workshop","Weekend Workshop","Compose props as grouped objects and animate their presentation.","Add a new tool and group its parts.","orbit"],
["operational-mine","Operational Mine","Layer a cave, tunnels, signal lamps and active machinery.","Add a second tunnel and a status lamp.","mine"],
["abandoned-mine","Abandoned Mine","Use silhouette and stillness to preserve a retired idea.","Add an archive plaque and seal the entrance.","gate"],
["sith-policy","Sith Policy states","Distinguish unavailable evidence, observed failure and verified compliance.","Change the state and explain its evidence.","badge"],
["gui-svg","GUI.SVG adapter","Translate semantic UI intent into a vector manifestation.","Add a semantic control and its label.","interface"],
["data-driven","Data-driven SVG","Bind dimensions to source values rather than hard-coded conclusions.","Change a value and resize its bar.","bars"],
["uml","UML diagrams","Turn relationships and ownership into nodes and edges.","Add a node and label its dependency.","graph"],
["event-horizons","Event Horizons","Show representation states without pretending to show telemetry.","Add a state and clarify sequence direction.","horizons"],
["renderer-composition","Renderer composition","Separate selection, representation buckets and frame handoff.","Add a bucket and label its owner.","pipeline"],
["renderer-frame-inspector","RenderFrame inspector","Expose frame data as inspectable fields.","Add a draw-command row with resource and entity IDs.","frame"],
["creator-network","CreatorNetwork publication","Separate immutable publication from replaceable providers and clients.","Connect a second client to the publication.","publication"],
["economy-boundary","Economy boundary","Keep commerce vocabulary separate from execution and policy.","Add a policy gate before execution.","boundary"],
["experience-manifestations","Experience manifestations","Show one definition feeding multiple host manifestations.","Add a host and mark untested capability unknown.","manifestations"],
["fox-sheepdog","Fox and sheepdog","Use a grid, paths and markers to teach a spatial problem.","Move an actor and add a safe route.","grid"],
["semantic-boundary","Semantic boundary","Keep meaning stable while changing visual manifestation.","Create compact and expanded views of one object.","semantic"],
["energy-vortex","Energy vortex","Use paths, transforms and gradients to suggest motion.","Change orbit count and add a reduced-motion fallback.","vortex"],
["badge-families","Badge families","Use one visual language while preserving distinct authorities.","Add a badge and identify its source of truth.","badgefamily"],
["fleet-map","SVG fleet map","Use a map key and visual grouping to guide readers.","Add a marker and matching legend entry.","map"],
["workshop-moniker","Workshop moniker","Animate text while preserving readable identity.","Stagger glyphs and provide a static fallback.","moniker"],
["universe-scale-journey","Universe Scale Journey","Tell a journey through scale without claiming scientific proportions.","Add a stage and label it conceptual.","scale"],
["fsm-cos-composition","FSM_COS composition","Separate request, assembly, execution and host manifestation.","Add a host handoff stage.","composition"],
["ciai-authority-boundary","CiAi authority boundary","Separate evidence, reasoning and consequential permission.","Add a human approval gate after evidence.","authority"],
["living-city-atlas","Living City atlas","Organize interdependent systems in a conceptual map.","Add a water-to-energy relationship.","city"],
["ontology-nine-layers","Nine-layer ontology","Order concepts without flattening relationships and context.","Add a cross-layer relationship, not a tenth level.","layers"],
["laboratory-lifecycle","Laboratory lifecycle","Represent inquiry as a loop with evidence and correction.","Add a feedback edge to the next question.","loop"],
["publication-lineage","Publication lineage","Preserve immutable editions while showing a correction branch.","Add a new edition without rewriting the first.","lineage"],
["visualize-surface-normals","Surface normals","Show direction vectors against a surface.","Add a normal and label the preview illustrative.","normals"],
["fsm-cos-dependency-order","Dependency order","Validate a complete graph before loading bundles.","Add an edge and recompute dependency order.","dependencies"],
["fsm-cos-arbitration","Arbitration convergence","Repeat bounded rounds until no changes remain.","Add a round and show the stable handoff condition.","convergence"],
["ciai-evidence-flow","CiAi evidence flow","Preserve commit identity through CI observation and evidence packaging.","Add a job/step; keep evidence separate from permission.","evidence"],
["storybuilder-temporal-model","StoryBuilder temporal model","Separate world chronology, reader order and edition coverage.","Reorder a chapter without changing world time.","temporal"],
["storybuilder-evidence-wall","StoryBuilder evidence wall","Connect typed records with provenance-bearing claims.","Add a labeled relationship and source reference.","evidencewall"],
["interaction-session-reset","Interaction validation sessions","Bound active interactions and replay tombstones to a host-managed session.","Add a producer-quiescence gate before reset and use fresh IDs afterward.","session"],
["bar-chart-renderer","Chart data to SVG","Manifest a neutral categorical chart model as accessible SVG and preserve missing values.","Add a category, keep missing distinct from zero, and label the chart.","chart"]
];
const $=s=>document.querySelector(s);
const esc=s=>String(s).replace(/[&<>"]/g,c=>({"&":"&amp;","<":"&lt;",">":"&gt;",'"':"&quot;"}[c]));
function svg(kind){
let a="", names=[], x;
const text=(x,y,t,n)=>'<text x="'+x+'" y="'+y+'" fill="#eef6ff" font-family="system-ui" font-size="'+(n||19)+'" font-weight="650">'+esc(t)+'</text>';
const box=(x,y,w,h,t,c)=>'<rect x="'+x+'" y="'+y+'" width="'+w+'" height="'+h+'" rx="13" fill="#17364d" stroke="'+c+'" stroke-width="3"/>'+text(x+18,y+h/2+6,t,17);
const line=(x1,y1,x2,y2,c)=>'<path d="M'+x1+' '+y1+'L'+x2+' '+y2+'" stroke="'+(c||"#8cebd0")+'" stroke-width="4" stroke-linecap="round"/>';
switch(kind){
case "primitives":a='<rect x="70" y="110" width="130" height="100" rx="14" fill="#8cebd0"/><circle cx="310" cy="160" r="52" fill="#f4c779"/><path d="M440 210L520 100L600 210Z" fill="#ff8795"/>'+text(85,270,"rect")+text(280,270,"circle")+text(475,270,"path");break;
case "orbit":a='<circle cx="380" cy="200" r="105" fill="none" stroke="#8cebd0" stroke-dasharray="7 10"/><circle cx="380" cy="200" r="25" fill="#f4c779"/><circle cx="275" cy="200" r="15" fill="#ff8795"/><circle cx="485" cy="200" r="15" fill="#a9d8ff"/>'+text(250,355,"Grouped props · transform motion");break;
case "mine":a='<path d="M90 340V240Q90 100 220 100H540Q670 100 670 240V340Z" fill="#263c4c" stroke="#8aa8b8" stroke-width="8"/><path d="M220 340V240Q220 180 280 180H480Q540 180 540 240V340Z" fill="#07101d"/><path d="M150 310H610" stroke="#f4c779" stroke-width="8" stroke-dasharray="18 12"/><circle cx="220" cy="170" r="22" fill="#8cebd0"/>'+text(285,270,"ACTIVE WORKSITE",22);break;
case "gate":a='<path d="M230 340V205Q230 85 380 85T530 205V340Z" fill="#31485a" stroke="#9bb2c4" stroke-width="12"/><path d="M285 340V220Q285 145 380 145T475 220V340Z" fill="#081421" stroke="#f4c779" stroke-width="6"/><path d="M300 225L460 325M460 225L300 325M380 150V340" stroke="#a9b8c5" stroke-width="10"/>'+text(300,390,"PRESERVED · CLOSED",20);break;
case "badge":a='<rect x="210" y="145" width="340" height="100" rx="50" fill="#3a2930" stroke="#ff8795" stroke-width="3"/><circle cx="265" cy="195" r="18" fill="#ff8795"/>'+text(305,204,"NON-COMPLIANT",24)+text(220,300,"Evidence state ≠ build health");break;
case "interface":a=box(150,95,460,245,"Semantic window","#8cebd0")+box(185,205,175,92,"Action","#a9d8ff")+box(390,205,175,92,"Status","#f4c779");break;
case "bars":for(let i=0;i<4;i++){let h=[95,155,120,205][i];a+='<rect x="'+(90+i*105)+'" y="'+(310-h)+'" width="48" height="'+h+'" rx="7" fill="'+["#8cebd0","#a9d8ff","#f4c779","#ff8795"][i]+'"/>';}a+=line(70,310,520,310)+text(555,200,"source values",17);break;
case "graph":a=box(90,140,145,70,"A","#8cebd0")+box(310,75,145,70,"B","#a9d8ff")+box(530,140,145,70,"C","#f4c779")+line(235,175,310,110)+line(455,110,530,175);break;
case "horizons":for(let i=0;i<5;i++)a+='<circle cx="'+(120+i*130)+'" cy="190" r="'+(18+i*10)+'" fill="none" stroke="'+["#8cebd0","#a9d8ff","#f4c779","#ff8795","#8cebd0"][i]+'" stroke-width="4"/>';a+=text(115,310,"Semantic")+text(250,310,"Aggregate")+text(390,310,"Distant")+text(520,310,"Near")+text(650,310,"Interactive",15);break;
case "pipeline":case "composition":case "dependencies":case "evidence":case "publication":case "boundary":case "authority":case "manifestations":case "lineage":case "temporal":case "convergence":case "evidencewall":
names=({pipeline:["Select","Bucket","Frame"],composition:["Request","Assemble","Handoff"],dependencies:["Resolve","Validate","Load"],evidence:["Commit","Observe","Package"],publication:["Publication","Provider","Client"],boundary:["Vocabulary","Policy","Execution"],authority:["Evidence","Review","Permission"],manifestations:["Definition","Browser","Native"],lineage:["Edition 1","Correction","Edition 2"],temporal:["World time","Reader order","Coverage"],convergence:["Round 1","Round 2","Stable"],evidencewall:["Source","Typed claim","Record"]})[kind];
for(let i=0;i<3;i++)a+=box(55+i*235,145,185,105,names[i],["#8cebd0","#a9d8ff","#f4c779"][i]);
a+=line(240,195,290,195)+line(475,195,525,195);break;
case "frame":a=box(90,90,580,250,"FRAME CONTRACT","#8cebd0");["Observer","Draw command","Resource ID","Entity ID"].forEach((n,i)=>a+=box(120,125+i*48,520,34,n,"#45627a"));break;
case "grid":for(let i=0;i<10;i++)a+='<path d="M'+(180+i*42)+' 90V330M180 '+(90+i*27)+'H558" stroke="#36536a"/>';a+='<circle cx="264" cy="171" r="13" fill="#f4c779"/><circle cx="432" cy="279" r="13" fill="#8cebd0"/>'+text(590,180,"A → B");break;
case "semantic":a=box(90,140,250,120,"Compact","#8cebd0")+box(420,110,250,180,"Expanded","#a9d8ff")+line(340,200,420,200);break;
case "vortex":for(let i=0;i<7;i++)a+='<ellipse cx="380" cy="205" rx="'+(55+i*28)+'" ry="'+(22+i*13)+'" fill="none" stroke="'+(i%2?"#8cebd0":"#a9d8ff")+'" stroke-width="3" transform="rotate('+(i*18)+' 380 205)"/>';a+='<circle cx="380" cy="205" r="20" fill="#f4c779"/>';break;
case "badgefamily":["UNVERIFIED","NON-COMPLIANT","COMPLIANT"].forEach((n,i)=>a+=box(70,100+i*85,620,62,n,["#a9d8ff","#ff8795","#8cebd0"][i]));break;
case "map":a='<path d="M70 100L260 80L400 135L650 90V320L460 345L270 300L70 340Z" fill="#122c40" stroke="#45627a" stroke-width="4"/><path d="M120 290L280 180L440 230L590 130" fill="none" stroke="#8cebd0" stroke-width="7" stroke-dasharray="12 8"/>';[[120,290],[280,180],[440,230],[590,130]].forEach((p,i)=>a+='<circle cx="'+p[0]+'" cy="'+p[1]+'" r="13" fill="'+["#8cebd0","#a9d8ff","#f4c779","#ff8795"][i]+'"/>');break;
case "moniker":"SINGULARITY".split("").forEach((c,i)=>a+='<text x="'+(105+i*50)+'" y="220" fill="'+(i%2?"#8cebd0":"#f4c779")+'" font-family="system-ui" font-size="42" font-weight="800">'+c+'</text>');break;
case "scale":[190,135,85,42].forEach((r,i)=>a+='<circle cx="380" cy="210" r="'+r+'" fill="none" stroke="'+["#8cebd0","#a9d8ff","#f4c779","#ff8795"][i]+'" stroke-width="4"/>');a+=text(285,390,"Journey · not to scale");break;
case "city":a='<path d="M80 330V210H150V155H215V235H280V120H350V220H425V165H500V245H585V185H670V330Z" fill="#23465c" stroke="#8cebd0" stroke-width="3"/>'+line(80,340,680,340,"#f4c779")+text(270,385,"Systems map · conceptual");break;
case "layers":for(let i=0;i<9;i++)a+=box(130+i*5,70+i*34,500-i*10,25,"Layer "+(i+1),"#8cebd0");break;
case "loop":a=box(270,75,220,58,"Question","#8cebd0")+box(510,180,180,58,"Evidence","#a9d8ff")+box(270,290,220,58,"Correction","#f4c779")+'<path d="M490 105Q650 100 600 180M600 238Q620 330 490 320M270 320Q110 320 170 150" fill="none" stroke="#8cebd0" stroke-width="4" stroke-dasharray="8 6"/>';break;
case "chart":a='<path d="M95 70V320H690" fill="none" stroke="#b8c9d8" stroke-width="3"/>';[42,null,58,73].forEach((v,i)=>{const x=165+i*135;if(v===null){a+='<path d="M'+(x-28)+' 315h56" stroke="#f4c779" stroke-width="5" stroke-dasharray="6 5"/>'+text(x-16,285,"MISSING",13);}else{const h=v*2.7;a+='<rect x="'+(x-28)+'" y="'+(315-h)+'" width="56" height="'+h+'" rx="6" fill="#8cebd0"/>'+text(x-12,310-h,String(v),15);}a+=text(x-12,355,"Q"+(i+1),16);});a+=text(110,45,"QUARTERLY REVENUE · TEACHING MODEL",17);break;
case "session":a=box(48,105,190,170,"OLD SESSION","#a9d8ff")+box(285,105,190,170,"QUIESCE + RESET","#f4c779")+box(522,105,190,170,"NEW SESSION","#8cebd0")+line(238,190,285,190)+line(475,190,522,190)+text(62,305,"Active entries",15)+text(62,330,"Replay tombstones",15)+text(315,305,"Clear atomically",15)+text(540,305,"Fresh interaction IDs",15)+text(540,330,"New sequence",15);break;
case "normals":a='<path d="M150 300L380 120L610 300Z" fill="#24516a" stroke="#8cebd0" stroke-width="3"/>';[260,380,500].forEach((x,i)=>a+='<path d="M'+x+' '+[215,190,215][i]+'v-90m-10 12l10 -12l10 12" fill="none" stroke="#f4c779" stroke-width="5"/>');a+=text(280,365,"Surface + direction vectors");break;
default:a=box(150,120,460,180,"SVG lesson","#8cebd0");
}
return '<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 760 420" role="img" aria-labelledby="title desc"><title id="title">Runnable tutorial starter</title><desc id="desc">An editable SVG teaching model. Change the source to alter this composition.</desc><defs><linearGradient id="wash" x2="1" y2="1"><stop stop-color="#173c58"/><stop offset="1" stop-color="#091421"/></linearGradient></defs><rect width="760" height="420" rx="24" fill="url(#wash)"/><path d="M28 350H732" stroke="#38536a" stroke-width="2"/>'+a+'</svg>';
}
const panel=$("#tutorial-lab");if(!panel)return;
const select=$("#lab-lesson"),editor=$("#lab-code"),preview=$("#lab-preview"),status=$("#lab-status");
let active=lessons[0][0];
function render(){preview.srcdoc=editor.value;status.textContent="Rendered in a sandboxed local preview. No source is sent to a server.";}
function load(id){const item=lessons.find(x=>x[0]===id);if(!item)return;active=id;select.value=id;editor.value=svg(item[4]);$("#lab-concept").textContent=item[2];$("#lab-challenge").textContent="Your challenge: "+item[3];render();}
lessons.forEach(item=>{const o=document.createElement("option");o.value=item[0];o.textContent=item[1];select.append(o);const chapter=document.getElementById(item[0]);if(chapter){const a=document.createElement("a");a.className="lab-launch";a.href="#tutorial-lab";a.textContent="▶ Open this lesson in the SVG workbench";a.addEventListener("click",()=>load(item[0]));const h=chapter.querySelector(".chapter-head");if(h)h.append(a);}});
select.addEventListener("change",()=>load(select.value));
$("#lab-run").addEventListener("click",render);
$("#lab-reset").addEventListener("click",()=>load(active));
$("#lab-download").addEventListener("click",()=>{const u=URL.createObjectURL(new Blob([editor.value],{type:"image/svg+xml;charset=utf-8"}));const a=document.createElement("a");a.href=u;a.download=active+".svg";a.click();URL.revokeObjectURL(u);status.textContent="Downloaded "+active+".svg";});
$("#lab-copy").addEventListener("click",async()=>{try{await navigator.clipboard.writeText(editor.value);status.textContent="SVG source copied.";}catch{status.textContent="Clipboard unavailable; select the source text and copy it manually."; }});
const hash=location.hash.slice(1);load(lessons.some(x=>x[0]===hash)?hash:active);
})();