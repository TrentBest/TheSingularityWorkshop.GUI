# SVG foreignObject

Does inline SVG preserve an embedded HTML foreignObject?

## Probe

<svg xmlns='http://www.w3.org/2000/svg' width='100%' height='120' viewBox='0 0 420 120'><rect x='2' y='2' width='416' height='116' rx='12' fill='#173044' stroke='#4bc6e8' stroke-width='4'/><foreignObject x='12' y='12' width='396' height='96'><div xmlns='http://www.w3.org/1999/xhtml' style='color:white;font:bold 22px sans-serif;padding:18px'>HTML INSIDE SVG foreignObject</div></foreignObject></svg>

## Record

Record separately whether markup appeared, styling appeared, and interaction worked. A visible control is not proof that its event handler executed.

---

**The Singularity Workshop · CoderLegion GUI Compatibility Lab**  
[GUI repository](https://github.com/TrentBest/TheSingularityWorkshop.GUI) · [CoderLegion profile](https://coderlegion.com/user/The+Singularity+Workshop)  

**AI elbow grease and Jazz hands.**