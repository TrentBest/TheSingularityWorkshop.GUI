# CoderLegion GUI Compatibility Lab

Twenty-eight isolated article-sized probes. Publish one at a time and record three independent outcomes: **markup**, **visual styling**, and **interaction**. Each probe varies one capability.

- [Bordered label](https://github.com/TrentBest/TheSingularityWorkshop.GUI/blob/development/docs/articles/coder-legion-lab/01-bordered-label.md)
- [Native fieldset](https://github.com/TrentBest/TheSingularityWorkshop.GUI/blob/development/docs/articles/coder-legion-lab/02-fieldset.md)
- [Text anchor](https://github.com/TrentBest/TheSingularityWorkshop.GUI/blob/development/docs/articles/coder-legion-lab/03-anchor.md)
- [HTML anchor around SVG](https://github.com/TrentBest/TheSingularityWorkshop.GUI/blob/development/docs/articles/coder-legion-lab/04-svg-anchor.md)
- [Inline SVG onclick](https://github.com/TrentBest/TheSingularityWorkshop.GUI/blob/development/docs/articles/coder-legion-lab/05-svg-onclick.md)
- [SVG-native anchor](https://github.com/TrentBest/TheSingularityWorkshop.GUI/blob/development/docs/articles/coder-legion-lab/06-svg-native-link.md)
- [External SVG via img](https://github.com/TrentBest/TheSingularityWorkshop.GUI/blob/development/docs/articles/coder-legion-lab/07-svg-img.md)
- [Details and summary](https://github.com/TrentBest/TheSingularityWorkshop.GUI/blob/development/docs/articles/coder-legion-lab/08-details.md)
- [Checkbox input](https://github.com/TrentBest/TheSingularityWorkshop.GUI/blob/development/docs/articles/coder-legion-lab/09-checkbox.md)
- [Radio group](https://github.com/TrentBest/TheSingularityWorkshop.GUI/blob/development/docs/articles/coder-legion-lab/10-radio.md)
- [Select menu](https://github.com/TrentBest/TheSingularityWorkshop.GUI/blob/development/docs/articles/coder-legion-lab/11-select.md)
- [Text input](https://github.com/TrentBest/TheSingularityWorkshop.GUI/blob/development/docs/articles/coder-legion-lab/12-text-input.md)
- [Form submit](https://github.com/TrentBest/TheSingularityWorkshop.GUI/blob/development/docs/articles/coder-legion-lab/13-form.md)
- [CSS hover selector](https://github.com/TrentBest/TheSingularityWorkshop.GUI/blob/development/docs/articles/coder-legion-lab/14-css-hover.md)
- [CSS focus selector](https://github.com/TrentBest/TheSingularityWorkshop.GUI/blob/development/docs/articles/coder-legion-lab/15-css-focus.md)
- [CSS keyframe animation](https://github.com/TrentBest/TheSingularityWorkshop.GUI/blob/development/docs/articles/coder-legion-lab/16-css-animation.md)
- [CSS :target panel](https://github.com/TrentBest/TheSingularityWorkshop.GUI/blob/development/docs/articles/coder-legion-lab/17-css-target.md)
- [HTML onclick text update](https://github.com/TrentBest/TheSingularityWorkshop.GUI/blob/development/docs/articles/coder-legion-lab/18-onclick-text.md)
- [Native dialog](https://github.com/TrentBest/TheSingularityWorkshop.GUI/blob/development/docs/articles/coder-legion-lab/19-dialog.md)
- [Iframe element](https://github.com/TrentBest/TheSingularityWorkshop.GUI/blob/development/docs/articles/coder-legion-lab/20-iframe.md)
- [Object SVG embed](https://github.com/TrentBest/TheSingularityWorkshop.GUI/blob/development/docs/articles/coder-legion-lab/21-object-svg.md)
- [Embed SVG resource](https://github.com/TrentBest/TheSingularityWorkshop.GUI/blob/development/docs/articles/coder-legion-lab/22-embed-svg.md)
- [Canvas plus script](https://github.com/TrentBest/TheSingularityWorkshop.GUI/blob/development/docs/articles/coder-legion-lab/23-canvas.md)
- [Inline script execution](https://github.com/TrentBest/TheSingularityWorkshop.GUI/blob/development/docs/articles/coder-legion-lab/24-inline-script.md)
- [External JavaScript](https://github.com/TrentBest/TheSingularityWorkshop.GUI/blob/development/docs/articles/coder-legion-lab/25-external-script.md)
- [External stylesheet](https://github.com/TrentBest/TheSingularityWorkshop.GUI/blob/development/docs/articles/coder-legion-lab/26-external-css.md)
- [SVG foreignObject](https://github.com/TrentBest/TheSingularityWorkshop.GUI/blob/development/docs/articles/coder-legion-lab/27-svg-foreignobject.md)
- [CSS checkbox state](https://github.com/TrentBest/TheSingularityWorkshop.GUI/blob/development/docs/articles/coder-legion-lab/28-css-only-checkbox.md)

## Interpretation

- If anchors work but scripts do not, test fragment navigation and CSS-only state.
- If CSS works, `:hover`, `:focus`, `:target`, and `:checked` may provide constrained interaction.
- If inline handlers work, build stateful GUI behavior incrementally.
- If scripts work but iframe fails, local execution may be allowed while nested browsing contexts are blocked.
- If iframe works, host the Workshop GUI as a standalone web application and investigate frame policy and sandbox permissions.
- A browser cannot load an arbitrary .NET DLL as a plugin. .NET assemblies need a compatible runtime, such as WebAssembly, plus a browser host.

Do not infer support from the editor preview alone. The published article is the test environment.

---

**The Singularity Workshop · CoderLegion GUI Compatibility Lab**  
[GUI repository](https://github.com/TrentBest/TheSingularityWorkshop.GUI) · [CoderLegion profile](https://coderlegion.com/user/The+Singularity+Workshop)  

**AI elbow grease and Jazz hands.**