# GUI.SVG Recipes

**Live recreation lessons:** [SVG Field Guide](https://trentbest.github.io/TheSingularityWorkshop.GUI/tutorials/index.html) · [primitive geometry and SVG foundations](https://trentbest.github.io/TheSingularityWorkshop.GUI/tutorials/index.html#foundations) · [GUI.SVG adapter](https://trentbest.github.io/TheSingularityWorkshop.GUI/tutorials/index.html#gui-svg) · [data-driven Physics/FSM visuals](https://trentbest.github.io/TheSingularityWorkshop.GUI/tutorials/index.html#data-driven). The live Pages guide is the tutorial destination; the recipes below are source/evidence references.

A visual index organized by the packages and repositories each example actually uses. Each entry has a two-sentence summary and one link to its full walkthrough or source.

## GUI.SVG only

### Recipe 01 — Primitive geometry

![Recipe 01: primitive geometry — a rounded panel and marker](01-primitive-geometry.svg)

Define a small semantic `GuiNode` tree and turn it into inspectable SVG markup with GUI.SVG. The first generated artifact exposed a clipped panel that basic XML checks missed. The corrected generator now verifies stroke-aware bounds, and the artifact from [run 39454324734](https://github.com/TrentBest/TheSingularityWorkshop.GUI/actions/runs/39454324734) has been visually reviewed: the full rounded panel fits inside the viewBox. The package job passed; a later, separate WPF test-host crash remains tracked independently.

[**Live SVG tutorial — foundations and geometry**](https://trentbest.github.io/TheSingularityWorkshop.GUI/tutorials/index.html#foundations) · [**Read Recipe 01 — Primitive geometry**](recipes/01-primitive-geometry.md)

### Recipe 02 — Cartesian coordinates and f(x) = x²

The generator builds a Cartesian coordinate system and computes 33 samples from the function before handing the semantic scene to GUI.SVG. The artifact from [workflow run 39452760590](https://github.com/TrentBest/TheSingularityWorkshop.GUI/actions/runs/39452760590) was visually reviewed; that review found formula/curve overlap, the legend was moved to the right, and the revised SVG generation and structural checks passed CI.

[**Live SVG tutorial — data-driven diagrams**](https://trentbest.github.io/TheSingularityWorkshop.GUI/tutorials/index.html#data-driven) · [**Read Recipe 02 — Cartesian coordinates and sampled function**](recipes/02-coordinate-functions.md)

### Recipe 04 — Animated scene

![Animated GUI.SVG adapter gallery with a filled star following a motion path](../../docs/assets/svg-adapter-gallery.svg)

Explore reusable SVG definitions, filters, and declarative animation, including a filled star moving along a referenced path. The animation is interpreted by a compatible SVG viewer; it is not an FSM_API clock or proof of GPU rendering.

[**Live SVG tutorial — animation and GUI.SVG**](https://trentbest.github.io/TheSingularityWorkshop.GUI/tutorials/index.html#gui-svg) · [**Read Recipe 04 — Animated scene**](recipes/04-animated-scene.md)

## GUI Core + GUI.SVG + Physics run data

### Recipe 05 — Seeded point set from Physics

Physics generates a bounded, seeded point set and exports its actual coordinates into a versioned JSON run record; GUI.SVG consumes that record without regenerating the points. The consumer verifies the record identity, count, bounds, and every rendered marker against the source data, so the image is a manifestation of Physics output rather than a mock-up.

[**Live SVG tutorial — data-driven diagrams**](https://trentbest.github.io/TheSingularityWorkshop.GUI/tutorials/index.html#data-driven) · [**Read Recipe 05 — Physics seeded point set**](recipes/05-seeded-point-set.md)

### Recipe 03 — Projectile trajectory from a recorded Physics run

The generator consumes the Physics-owned JSON run record at a pinned source commit, then renders its recorded X/Z positions through GUI Core and the actual GUI.SVG adapter. [The full workflow passed and uploaded the generated SVG artifact](https://github.com/TrentBest/TheSingularityWorkshop.GUI/actions/runs/39453243758/artifacts/12277859868); visual review confirmed the nine plotted state markers match the input record.

[**Read Recipe 03 — Physics-backed projectile trajectory**](recipes/03-projectile-trajectory.md)

### Recipe 06 — Parameterized Mandelbrot field from Physics

Physics generates a default overview and a configurable detail window using its actual escape-time sampler; GUI.SVG consumes each versioned run record and verifies every rendered cell against the stored classification. CI uploads both records and both SVGs, so resolution, iteration cap, and complex-plane bounds can be compared without moving mathematical work into the renderer.

[**Read Recipe 06 — Parameterized Physics-backed Mandelbrot field**](recipes/06-mandelbrot-field.md)

### Recipe 08 — Contact impulse from a recorded Physics result

The consumer reads the actual `ContactImpulseResolver` run record and manifests the two bodies, equal-and-opposite normal impulses, and before/after velocities. It labels impulse in N*s—not force in N—and preserves the resolver's zero-time and pose-preservation limits; its [dedicated workflow passed](https://github.com/TrentBest/TheSingularityWorkshop.GUI/actions/runs/45103020144), validating the SVG and uploading the source record alongside the artifact.

[**Read Recipe 08 — Physics-backed contact impulse**](recipes/08-contact-impulse.md)

### Recipe 07 — FSM-driven bounded oscillator

The oscillator sample connects actual FSM_API state transitions to a sampled curve and a static GUI.SVG snapshot. The generated artifact shows the final state and marker; it is not a continuously running SVG simulation.

[**Read Recipe 07 — FSM-driven bounded oscillator**](recipes/07-fsm-driven-oscillator.md)

## Harvested from TheSingularityWorkshop.Physics

These SVGs remain owned by Physics; this gallery links to the source rather than copying or implying GUI.SVG generated them. They are candidates for richer step-by-step lessons once their equations, data, and run records are connected to the displayed progression.

### Spring and damper

![Physics spring-damper living illustration](https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Physics/development/docs/images/spring-damper-living.svg)

A spring-damper system is a natural bridge from a formula to visible motion and changing system state. The source repository owns the illustration and its underlying lesson.

[**Open the Physics source**](https://github.com/TrentBest/TheSingularityWorkshop.Physics/blob/development/docs/images/spring-damper-living.svg)

### Lookup-table interpolation

![Physics lookup-table interpolation illustration](https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Physics/development/docs/images/lookup-table-interpolation.svg)

Interpolation can be taught by showing sample points, the interval being evaluated, and the changing estimate between known values. This is a harvested Physics illustration, not yet a GUI.SVG-generated scene.

[**Open the Physics source**](https://github.com/TrentBest/TheSingularityWorkshop.Physics/blob/development/docs/images/lookup-table-interpolation.svg)

### Projectile trajectory

![Physics projectile trajectory illustration](https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Physics/development/docs/experiments/projectile-trajectory.svg)

A projectile lesson can progress from initial conditions to trajectory, then compare how changing a parameter changes the path. The Physics repository retains the authoritative illustration, lesson, and run record.

[**Open the Physics experiment**](https://github.com/TrentBest/TheSingularityWorkshop.Physics/blob/development/docs/experiments/projectile-trajectory.md)

## Harvested from TheSingularityWorkshop.Visualize

### Primitive gallery: connected points

![Visualize primitive gallery connected points SVG proof](https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/samples/PrimitiveGallery/generated/07-gui-svg-connected-points.svg)

This artifact belongs to Visualize's primitive gallery and demonstrates a GUI.SVG proof output in that consuming repository. The linked source preserves its generation context and the boundary between an SVG proof and Visualize's own rendering path.

[**Open the Visualize gallery**](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/tree/development/samples/PrimitiveGallery)

---

[Demonstration roadmap and evidence policy](README.md) · [SVG adapter contract](../../docs/SVG_ADAPTER.md)


### Directed repository graph with explicit ADP clusters

![Directed graph SVG gallery example](directed-graph.svg)

A focal repository, directed relationships, and a dashed cluster whose membership is supplied explicitly. This is a static gallery plate, not live build evidence.

[**Read the directed graph renderer walkthrough**](directed-graph.md)
