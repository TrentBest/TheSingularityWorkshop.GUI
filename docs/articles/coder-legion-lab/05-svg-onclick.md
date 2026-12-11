# Inline SVG onclick

Click the green rectangle. Its fill should change if SVG event handlers execute.

## Probe

<svg xmlns='http://www.w3.org/2000/svg' width='320' height='100' viewBox='0 0 320 100'><rect x='4' y='4' width='312' height='92' rx='12' fill='#17452c' stroke='#6de39a' stroke-width='5' onclick="this.setAttribute('fill','#a02c48')"/><text x='160' y='60' fill='white' text-anchor='middle' font-size='22'>CLICK RECTANGLE</text></svg>

## Record

Record separately whether the markup appeared, its styling appeared, and its interaction worked. A visible control is not proof that its event handler executed.

---

**The Singularity Workshop · CoderLegion GUI Compatibility Lab**  
[GUI repository](https://github.com/TrentBest/TheSingularityWorkshop.GUI) · [CoderLegion profile](https://coderlegion.com/user/The+Singularity+Workshop)  

**AI elbow grease and Jazz hands.**