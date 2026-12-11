# Canvas plus script

The canvas should show a green panel with CANVAS SCRIPT OK.

## Probe

<canvas id='cv' width='320' height='100'>Canvas fallback</canvas><script>const c=document.getElementById('cv');if(c){const x=c.getContext('2d');x.fillStyle='#17452c';x.fillRect(0,0,320,100);x.fillStyle='white';x.font='22px sans-serif';x.fillText('CANVAS SCRIPT OK',35,58);}</script>

## Record

Record separately whether markup appeared, styling appeared, and interaction worked. A visible control is not proof that its event handler executed.

---

**The Singularity Workshop · CoderLegion GUI Compatibility Lab**  
[GUI repository](https://github.com/TrentBest/TheSingularityWorkshop.GUI) · [CoderLegion profile](https://coderlegion.com/user/The+Singularity+Workshop)  

**AI elbow grease and Jazz hands.**