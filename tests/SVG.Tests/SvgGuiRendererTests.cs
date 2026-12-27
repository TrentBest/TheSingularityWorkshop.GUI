using System.Xml.Linq;
using Xunit;
using TheSingularityWorkshop.Workshop.Gui;
using TheSingularityWorkshop.Workshop.Gui.Svg;

namespace TheSingularityWorkshop.GUI.SVG.Tests;

public sealed class SvgGuiRendererTests
{
    private readonly SvgGuiRenderer _renderer = new();

    [Fact]
    public void Renders_coordinate_system_and_maps_cartesian_y_up_to_svg_y_down()
    {
        var scene = CoordinateSystemGuiBuilder.Create("scene")
            .Text("Coordinate proof")
            .Grid()
            .Axes()
            .Point("upper-right", 75, 80)
            .Build();

        var svg = _renderer.Render(scene);

        Assert.Contains("<svg", svg);
        Assert.Contains("scene-grid", svg);
        Assert.Contains("scene-axes", svg);
        Assert.Contains("id=\"upper-right\"", svg);
        Assert.Contains("cx=\"75\"", svg);
        Assert.Contains("cy=\"11.25\"", svg);
    }

    [Fact]
    public void Renders_semantic_buttons_with_stable_target_ids_without_exposing_host_commands()
    {
        var scene = GuiBuilder.Create("svg-scene", "lab-console")
            .Child("Button", "arm-experiment", button => button
                .Text("Arm experiment")
                .Property("x", "5").Property("y", "12")
                .Property("width", "48").Property("height", "9")
                .WithOnClick("laboratories.experiment.arm"))
            .Child("Button", "status-only", button => button.Text("Status"))
            .Build();

        var document = XDocument.Parse(_renderer.Render(scene));
        XNamespace svg = "http://www.w3.org/2000/svg";
        var buttons = document.Descendants(svg + "g")
            .Where(element => (string?)element.Attribute("data-control-kind") == "button")
            .ToDictionary(element => (string)element.Attribute("id")!);

        Assert.Equal(new[] { "arm-experiment", "status-only" }, buttons.Keys.OrderBy(key => key));
        Assert.Equal("true", (string?)buttons["arm-experiment"].Attribute("data-actionable"));
        Assert.Equal("false", (string?)buttons["status-only"].Attribute("data-actionable"));
        Assert.Equal("Button: Arm experiment", (string?)buttons["arm-experiment"].Attribute("aria-label"));
        Assert.Equal("48", (string?)buttons["arm-experiment"].Element(svg + "rect")!.Attribute("width"));
        Assert.Equal("9", (string?)buttons["arm-experiment"].Element(svg + "rect")!.Attribute("height"));
        Assert.Equal("Arm experiment", buttons["arm-experiment"].Element(svg + "text")!.Value);
        Assert.DoesNotContain("laboratories.experiment.arm", document.ToString());
    }

    [Fact]
    public void Renders_embedded_stylesheet_text_for_scene_choreography()
    {
        var scene = GuiBuilder.Create("svg-scene", "scene")
            .Child("svg-style", "scene-style", style => style.Text(".fox { animation: travel 4s linear infinite; }"))
            .Build();

        var document = XDocument.Parse(_renderer.Render(scene));
        XNamespace svg = "http://www.w3.org/2000/svg";

        Assert.Equal(".fox { animation: travel 4s linear infinite; }", document.Root!.Element(svg + "style")!.Value);
    }

    [Fact]
    public void Renders_svg_primitives_and_escapes_text()
    {
        var scene = GuiBuilder.Create("svg-scene", "scene")
            .Child("svg-circle", "marker", marker => marker
                .Property("cx", "50").Property("cy", "50").Property("r", "4")
                .Property("fill", "#ffcf86"))
            .Child("svg-text", "label", label => label.Text("A & B")
                .Property("x", "5").Property("y", "12"))
            .Build();

        var svg = _renderer.Render(scene);

        Assert.Contains("id=\"marker\"", svg);
        Assert.Contains("fill=\"#ffcf86\"", svg);
        Assert.Contains("A &amp; B", svg);
    }

    [Fact]
    public void Renders_geometry_and_transform_properties_for_composed_scenes()
    {
        var scene = GuiBuilder.Create("svg-scene", "scene")
            .Child("svg-ellipse", "ellipse", e => e.Property("cx", "20").Property("cy", "30")
                .Property("rx", "8").Property("ry", "4").Property("transform", "rotate(15 20 30)"))
            .Child("svg-rect", "rounded", r => r.Property("x", "2").Property("y", "3")
                .Property("width", "40").Property("height", "20").Property("rx", "3")
                .Property("fill", "none").Property("stroke", "#7ee0bd"))
            .Child("svg-polyline", "trace", p => p.Property("points", "0,0 10,15 20,5")
                .Property("fill", "none").Property("stroke", "#ffcf86"))
            .Child("svg-polygon", "facet", p => p.Property("points", "0,0 10,0 5,10")
                .Property("fill", "#7ee0bd"))
            .Child("svg-path", "curve", p => p.Property("d", "M0 0 C10 20 20 20 30 0")
                .Property("fill", "none").Property("stroke-width", "0.5").Property("marker-end", "url(#arrow)"))
            .Build();

        var doc = XDocument.Parse(_renderer.Render(scene));
        XNamespace svg = "http://www.w3.org/2000/svg";

        Assert.NotNull(doc.Root!.Element(svg + "title"));
        Assert.Equal("gui-svg-title", (string?)doc.Root.Attribute("aria-labelledby"));
        Assert.Equal("gui-svg-title", (string?)doc.Root.Element(svg + "title")!.Attribute("id"));
        Assert.Equal("rotate(15 20 30)", (string?)doc.Descendants(svg + "ellipse").Single().Attribute("transform"));
        Assert.Equal("3", (string?)doc.Descendants(svg + "rect").Single().Attribute("rx"));
        Assert.Equal("0,0 10,15 20,5", (string?)doc.Descendants(svg + "polyline").Single().Attribute("points"));
        Assert.NotNull(doc.Descendants(svg + "polygon").Single());
        Assert.Equal("M0 0 C10 20 20 20 30 0", (string?)doc.Descendants(svg + "path").Last().Attribute("d"));
        Assert.Equal("url(#arrow)", (string?)doc.Descendants(svg + "path").Last().Attribute("marker-end"));
    }

    [Fact]
    public void Emits_definitions_gradients_clips_and_masks()
    {
        var scene = GuiBuilder.Create("svg-scene", "scene")
            .Child("svg-defs", "defs", defs => defs
                .Child("svg-linear-gradient", "mint-gradient", gradient => gradient
                    .Property("href", "#base-gradient")
                    .Property("x1", "0%").Property("y1", "0%").Property("x2", "100%").Property("y2", "0%")
                    .Child("svg-stop", "start", stop => stop.Property("offset", "0%").Property("stop-color", "#7ee0bd"))
                    .Child("svg-stop", "end", stop => stop.Property("offset", "100%").Property("stop-color", "#5777ff")))
                .Child("svg-clip-path", "clip", clip => clip
                    .Child("svg-circle", "clip-circle", circle => circle.Property("cx", "10").Property("cy", "10").Property("r", "8"))))
            .Child("svg-rect", "panel", rect => rect.Property("x", "0").Property("y", "0")
                .Property("width", "100").Property("height", "100")
                .Property("fill", "url(#mint-gradient)").Property("clip-path", "url(#clip)"))
            .Child("svg-mask", "soft-mask", mask => mask.Property("maskUnits", "userSpaceOnUse")
                .Child("svg-rect", "mask-rect", rect => rect.Property("width", "100").Property("height", "100")
                    .Property("fill", "white")))
            .Build();

        var doc = XDocument.Parse(_renderer.Render(scene));
        XNamespace svg = "http://www.w3.org/2000/svg";

        Assert.NotNull(doc.Descendants(svg + "linearGradient").Single());
        Assert.Equal("#base-gradient", (string?)doc.Descendants(svg + "linearGradient").Single().Attribute("href"));
        Assert.Equal(2, doc.Descendants(svg + "stop").Count());
        Assert.NotNull(doc.Descendants(svg + "clipPath").Single());
        Assert.NotNull(doc.Descendants(svg + "mask").Single());
        Assert.Equal("url(#mint-gradient)", (string?)doc.Descendants(svg + "rect").First().Attribute("fill"));
    }

    [Fact]
    public void Emits_image_text_spans_and_accessible_description()
    {
        var scene = GuiBuilder.Create("svg-scene", "scene")
            .Text("Workshop map")
            .Property("description", "A map of the demonstration floor.")
            .Child("svg-image", "map", image => image.Image("https://example.invalid/map.png")
                .Text("Demonstration floor map").Property("x", "5").Property("y", "5")
                .Property("width", "90").Property("height", "50"))
            .Child("svg-text", "caption", text => text.Property("x", "5").Property("y", "70")
                .Property("font-size", "4").Property("text-anchor", "start")
                .Child("svg-tspan", "line-one", span => span.Text("Line one"))
                .Child("svg-tspan", "line-two", span => span.Text("Line two").Property("x", "5").Property("y", "76")))
            .Build();

        var doc = XDocument.Parse(_renderer.Render(scene));
        XNamespace svg = "http://www.w3.org/2000/svg";

        Assert.Equal("Workshop map", (string?)doc.Root!.Attribute("aria-label"));
        Assert.Equal("gui-svg-title gui-svg-description", (string?)doc.Root.Attribute("aria-labelledby"));
        Assert.Equal("gui-svg-title", (string?)doc.Root.Element(svg + "title")!.Attribute("id"));
        Assert.Equal("gui-svg-description", (string?)doc.Root.Element(svg + "desc")!.Attribute("id"));
        Assert.Equal("A map of the demonstration floor.", doc.Root.Element(svg + "desc")!.Value);
        Assert.Equal("https://example.invalid/map.png", (string?)doc.Descendants(svg + "image").Single().Attribute("href"));
        Assert.Equal("Demonstration floor map", (string?)doc.Descendants(svg + "image").Single().Attribute("aria-label"));
        Assert.Equal(new[] { "Line one", "Line two" }, doc.Descendants(svg + "tspan").Select(x => x.Value).ToArray());
    }

    [Fact]
    public void Emits_navigable_svg_links_and_semantic_metadata_nodes()
    {
        var scene = GuiBuilder.Create("svg-scene", "scene")
            .Child("svg-a", "guide-link", link => link
                .Property("href", "https://example.invalid/guide")
                .Property("target", "_blank")
                .Property("rel", "noopener")
                .Child("svg-text", "link-label", label => label.Text("Open guide")
                    .Property("x", "5").Property("y", "10")))
            .Child("svg-desc", "scene-description", description => description.Text("A navigable learning diagram."))
            .Child("svg-metadata", "scene-metadata", metadata => metadata.Text("Workshop sample metadata"))
            .Child("svg-view", "detail-view", view => view.Property("viewBox", "0 0 50 50")
                .Property("preserveAspectRatio", "xMidYMid meet"))
            .Build();

        var doc = XDocument.Parse(_renderer.Render(scene));
        XNamespace svg = "http://www.w3.org/2000/svg";

        var link = doc.Descendants(svg + "a").Single();
        Assert.Equal("https://example.invalid/guide", (string?)link.Attribute("href"));
        Assert.Equal("_blank", (string?)link.Attribute("target"));
        Assert.Equal("noopener", (string?)link.Attribute("rel"));
        Assert.Equal("Open guide", link.Descendants(svg + "text").Single().Value);
        Assert.Equal("A navigable learning diagram.", doc.Descendants(svg + "desc").Single().Value);
        Assert.Equal("Workshop sample metadata", doc.Descendants(svg + "metadata").Single().Value);
        Assert.Equal("0 0 50 50", (string?)doc.Descendants(svg + "view").Single().Attribute("viewBox"));
    }

    [Fact]
    public void Rejects_svg_links_without_a_destination()
    {
        var scene = GuiBuilder.Create("svg-scene", "scene")
            .Child("svg-a", "empty-link", _ => { })
            .Build();

        Assert.Throws<ArgumentException>(() => _renderer.Render(scene));
    }

    [Fact]
    public void Renders_reusable_symbols_patterns_markers_and_filter_primitives()
    {
        var scene = GuiBuilder.Create("svg-scene", "scene")
            .Child("svg-defs", "defs", defs => defs
                .Child("svg-symbol", "marker-symbol", symbol => symbol
                    .Property("viewBox", "0 0 10 10")
                    .Child("svg-circle", "symbol-dot", dot => dot.Property("cx", "5").Property("cy", "5").Property("r", "4")))
                .Child("svg-pattern", "stripe-pattern", pattern => pattern
                    .Property("width", "8").Property("height", "8").Property("patternUnits", "userSpaceOnUse")
                    .Child("svg-path", "stripe", path => path.Property("d", "M0 0L8 8").Property("stroke", "#7ee0bd")))
                .Child("svg-marker", "arrowhead", marker => marker
                    .Property("refX", "5").Property("refY", "5").Property("markerWidth", "6")
                    .Property("markerHeight", "6").Property("orient", "auto")
                    .Child("svg-polygon", "arrow", polygon => polygon.Property("points", "0,0 10,5 0,10")))
                .Child("svg-filter", "soft-glow", filter => filter
                    .Child("svg-fe-gaussian-blur", "blur", blur => blur.Property("in", "SourceGraphic").Property("stdDeviation", "1.5"))
                    .Child("svg-fe-offset", "offset", offset => offset.Property("in", "blur").Property("dx", "0").Property("dy", "1"))
                    .Child("svg-fe-merge", "merge", merge => merge
                        .Child("svg-fe-merge-node", "merge-shadow", node => node.Property("in", "offset"))
                        .Child("svg-fe-merge-node", "merge-source", node => node.Property("in", "SourceGraphic")))))
            .Child("svg-use", "reused-marker", use => use.Property("href", "#marker-symbol").Property("x", "10").Property("y", "10"))
            .Child("svg-rect", "patterned-panel", panel => panel.Property("width", "50").Property("height", "20")
                .Property("fill", "url(#stripe-pattern)").Property("filter", "url(#soft-glow)"))
            .Child("svg-line", "default-line", line => line.Property("x1", "0").Property("y1", "0")
                .Property("x2", "20").Property("y2", "20"))
            .Build();

        var doc = XDocument.Parse(_renderer.Render(scene));
        XNamespace svg = "http://www.w3.org/2000/svg";

        Assert.NotNull(doc.Descendants(svg + "symbol").Single());
        Assert.NotNull(doc.Descendants(svg + "pattern").Single());
        Assert.NotNull(doc.Descendants(svg + "marker").Single());
        Assert.NotNull(doc.Descendants(svg + "filter").Single());
        Assert.NotNull(doc.Descendants(svg + "feGaussianBlur").Single());
        Assert.Equal("#7ee0bd", (string?)doc.Descendants(svg + "line").Single().Attribute("stroke"));
        Assert.Equal("url(#stripe-pattern)", (string?)doc.Descendants(svg + "rect").Single().Attribute("fill"));
        Assert.Equal("#marker-symbol", (string?)doc.Descendants(svg + "use").Single().Attribute("href"));
    }

    [Fact]
    public void Emits_explicit_svg_animation_and_transform_nodes_from_gui_model()
    {
        var scene = GuiBuilder.Create("svg-scene", "scene")
            .Child("svg-path", "motion-route", path => path.Property("d", "M10 10L90 10").Property("display", "none"))
            .Child("svg-circle", "marker", marker => marker
                .Property("cx", "50").Property("cy", "25").Property("r", "2")
                .Child("svg-animate", "pulse", animation => animation
                    .Property("attributeName", "r").Property("values", "2;4;2")
                    .Property("dur", "2s").Property("repeatCount", "indefinite"))
                .Child("svg-animate-transform", "spin", animation => animation
                    .Property("attributeName", "transform").Property("type", "rotate")
                    .Property("from", "0").Property("to", "360")
                    .Property("dur", "4s").Property("repeatCount", "indefinite"))
                .Child("svg-animate-motion", "motion", motion => motion
                    .Property("dur", "4s").Property("repeatCount", "indefinite")
                    .Child("svg-mpath", "motion-reference", reference => reference.Property("href", "#motion-route")))
                .Child("svg-set", "reveal", set => set.Property("attributeName", "opacity")
                    .Property("to", "1").Property("begin", "1s").Property("dur", "1s")))
            .Build();

        var svg = _renderer.Render(scene);

        Assert.Contains("<animate", svg);
        Assert.Contains("<animateTransform", svg);
        Assert.Contains("<animateMotion", svg);
        Assert.Contains("id=\"motion-route\"", svg);
        Assert.Contains("<mpath href=\"#motion-route\"", svg);
        Assert.Contains("<set", svg);
        Assert.Contains("to=\"1\"", svg);
        Assert.Contains("values=\"2;4;2\"", svg);
        Assert.Contains("repeatCount=\"indefinite\"", svg);
        Assert.Contains("viewBox=\"0 0 100 56.25\"", svg);
    }

    [Fact]
    public void Emits_svg_title_switch_and_radial_gradient_nodes()
    {
        var scene = GuiBuilder.Create("svg-scene", "scene")
            .Child("svg-title", "named-title", title => title.Text("Named scene title"))
            .Child("svg-switch", "alternate", alternate => alternate
                .Child("svg-g", "fallback-group", group => group
                    .Child("svg-circle", "fallback-marker", circle => circle.Property("r", "3"))))
            .Child("svg-defs", "defs", defs => defs
                .Child("svg-radial-gradient", "radial", gradient => gradient
                    .Property("cx", "50%").Property("cy", "50%").Property("r", "50%")
                    .Property("fx", "35%").Property("fy", "35%")
                    .Child("svg-stop", "radial-start", stop => stop.Property("offset", "0%").Property("stop-color", "#ffffff"))
                    .Child("svg-stop", "radial-end", stop => stop.Property("offset", "100%").Property("stop-color", "#000000"))))
            .Build();

        var doc = XDocument.Parse(_renderer.Render(scene));
        XNamespace svg = "http://www.w3.org/2000/svg";

        Assert.Contains(doc.Descendants(svg + "title"), title => title.Value == "Named scene title");
        Assert.Equal("alternate", (string?)doc.Descendants(svg + "switch").Single().Attribute("id"));
        Assert.Equal("fallback-marker", (string?)doc.Descendants(svg + "circle").Single().Attribute("id"));
        Assert.Equal("50%", (string?)doc.Descendants(svg + "radialGradient").Single().Attribute("r"));
        Assert.Equal("35%", (string?)doc.Descendants(svg + "radialGradient").Single().Attribute("fx"));
        Assert.Equal(2, doc.Descendants(svg + "radialGradient").Single().Elements(svg + "stop").Count());
    }

    [Fact]
    public void Emits_color_matrix_blend_flood_composite_tile_and_all_channel_functions()
    {
        var scene = GuiBuilder.Create("svg-scene", "scene")
            .Child("svg-filter", "filter", filter => filter
                .Child("svg-fe-color-matrix", "matrix", matrix => matrix
                    .Property("type", "saturate").Property("values", "0.5"))
                .Child("svg-fe-blend", "blend", blend => blend
                    .Property("in", "SourceGraphic").Property("in2", "texture").Property("mode", "multiply"))
                .Child("svg-fe-flood", "flood", flood => flood
                    .Property("flood-color", "#7ee0bd").Property("flood-opacity", "0.4"))
                .Child("svg-fe-composite", "composite", composite => composite
                    .Property("in", "SourceGraphic").Property("in2", "flood").Property("operator", "in"))
                .Child("svg-fe-tile", "tile", tile => tile.Property("in", "SourceGraphic"))
                .Child("svg-fe-component-transfer", "transfer", transfer => transfer
                    .Child("svg-fe-func-r", "red", channel => channel.Property("type", "linear").Property("slope", "1"))
                    .Child("svg-fe-func-g", "green", channel => channel.Property("type", "linear").Property("slope", "0.9"))
                    .Child("svg-fe-func-b", "blue", channel => channel.Property("type", "linear").Property("slope", "0.8"))
                    .Child("svg-fe-func-a", "alpha", channel => channel.Property("type", "identity"))))
            .Build();

        var doc = XDocument.Parse(_renderer.Render(scene));
        XNamespace svg = "http://www.w3.org/2000/svg";

        Assert.Equal("saturate", (string?)doc.Descendants(svg + "feColorMatrix").Single().Attribute("type"));
        Assert.Equal("0.5", (string?)doc.Descendants(svg + "feColorMatrix").Single().Attribute("values"));
        Assert.Equal("multiply", (string?)doc.Descendants(svg + "feBlend").Single().Attribute("mode"));
        Assert.Equal("#7ee0bd", (string?)doc.Descendants(svg + "feFlood").Single().Attribute("flood-color"));
        Assert.Equal("in", (string?)doc.Descendants(svg + "feComposite").Single().Attribute("operator"));
        Assert.Equal("SourceGraphic", (string?)doc.Descendants(svg + "feTile").Single().Attribute("in"));
        Assert.Equal("linear", (string?)doc.Descendants(svg + "feFuncR").Single().Attribute("type"));
        Assert.Equal("0.9", (string?)doc.Descendants(svg + "feFuncG").Single().Attribute("slope"));
        Assert.Equal("0.8", (string?)doc.Descendants(svg + "feFuncB").Single().Attribute("slope"));
        Assert.Equal("identity", (string?)doc.Descendants(svg + "feFuncA").Single().Attribute("type"));
    }

    [Fact]
    public void Emits_extended_filter_primitives_and_lighting_sources()
    {
        var scene = GuiBuilder.Create("svg-scene", "scene")
            .Child("svg-filter", "advanced-filter", filter => filter
                .Child("svg-fe-turbulence", "noise", noise => noise
                    .Property("baseFrequency", "0.03 0.08").Property("numOctaves", "2").Property("type", "fractalNoise"))
                .Child("svg-fe-displacement-map", "displace", displacement => displacement
                    .Property("in", "SourceGraphic").Property("in2", "noise").Property("scale", "3")
                    .Property("xChannelSelector", "R").Property("yChannelSelector", "G"))
                .Child("svg-fe-morphology", "erode", morphology => morphology
                    .Property("in", "SourceGraphic").Property("operator", "erode").Property("radius", "1"))
                .Child("svg-fe-convolve-matrix", "sharpen", convolution => convolution
                    .Property("order", "3").Property("kernelMatrix", "0 -1 0 -1 5 -1 0 -1 0"))
                .Child("svg-fe-component-transfer", "tone", transfer => transfer
                    .Child("svg-fe-func-r", "red-curve", curve => curve.Property("type", "gamma")
                        .Property("amplitude", "1.1").Property("exponent", "0.9").Property("offset", "0")))
                .Child("svg-fe-diffuse-lighting", "diffuse", lighting => lighting
                    .Property("surfaceScale", "2").Property("diffuseConstant", "1")
                    .Child("svg-fe-distant-light", "sun", light => light.Property("azimuth", "225").Property("elevation", "45")))
                .Child("svg-fe-specular-lighting", "specular", lighting => lighting
                    .Property("specularConstant", "0.7").Property("specularExponent", "12")
                    .Child("svg-fe-point-light", "point-source", light => light.Property("x", "10").Property("y", "10").Property("z", "20")))
                .Child("svg-fe-spot-light", "spot-source", light => light
                    .Property("x", "0").Property("y", "0").Property("z", "10")
                    .Property("pointsAtX", "20").Property("pointsAtY", "20").Property("pointsAtZ", "0"))
                .Child("svg-fe-image", "image-source", image => image.Property("href", "#texture"))).Build();

        var doc = XDocument.Parse(_renderer.Render(scene));
        XNamespace svg = "http://www.w3.org/2000/svg";

        Assert.NotNull(doc.Descendants(svg + "feTurbulence").Single());
        Assert.Equal("3", (string?)doc.Descendants(svg + "feDisplacementMap").Single().Attribute("scale"));
        Assert.NotNull(doc.Descendants(svg + "feMorphology").Single());
        Assert.Equal("0 -1 0 -1 5 -1 0 -1 0", (string?)doc.Descendants(svg + "feConvolveMatrix").Single().Attribute("kernelMatrix"));
        Assert.Equal("gamma", (string?)doc.Descendants(svg + "feFuncR").Single().Attribute("type"));
        Assert.NotNull(doc.Descendants(svg + "feDistantLight").Single());
        Assert.NotNull(doc.Descendants(svg + "fePointLight").Single());
        Assert.NotNull(doc.Descendants(svg + "feSpotLight").Single());
        Assert.Equal("#texture", (string?)doc.Descendants(svg + "feImage").Single().Attribute("href"));
    }

    [Fact]
    public void Rejects_non_positive_surface_dimensions()
    {
        var scene = GuiBuilder.Create("svg-scene", "scene").Build();

        Assert.Throws<ArgumentOutOfRangeException>(() => _renderer.Render(scene, width: 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => _renderer.Render(scene, height: -1));
    }

    [Fact]
    public void Rejects_invalid_coordinate_range()
    {
        var scene = GuiBuilder.Create("coordinate-system", "scene")
            .Property("minimum", "10")
            .Property("maximum", "10")
            .Build();

        Assert.Throws<ArgumentException>(() => _renderer.Render(scene));
    }

    [Fact]
    public void Rejects_duplicate_node_ids_before_emitting_ambiguous_svg_references()
    {
        var scene = GuiBuilder.Create("svg-scene", "scene")
            .Child("svg-circle", "marker", circle => circle.Property("r", "2"))
            .Child("svg-rect", "marker", rect => rect.Property("width", "10").Property("height", "10"))
            .Build();

        var error = Assert.Throws<ArgumentException>(() => _renderer.Render(scene));
        Assert.Contains("marker", error.Message);
        Assert.Contains("unique", error.Message);
    }

    [Fact]
    public void Rejects_collisions_with_synthesized_coordinate_overlay_ids()
    {
        var scene = GuiBuilder.Create("coordinate-system", "plot")
            .Property("grid", "visible")
            .Child("svg-circle", "plot-grid", circle => circle.Property("r", "1"))
            .Build();

        var error = Assert.Throws<ArgumentException>(() => _renderer.Render(scene));
        Assert.Contains("plot-grid", error.Message);
    }

    [Fact]
    public void Rejects_coordinate_ranges_whose_finite_endpoints_overflow_the_span()
    {
        var scene = GuiBuilder.Create("coordinate-system", "scene")
            .Property("minimum", "-1e308")
            .Property("maximum", "1e308")
            .Build();

        Assert.Throws<ArgumentException>(() => _renderer.Render(scene));
    }

    [Theory]
    [InlineData("svg-circle", "r")]
    [InlineData("svg-ellipse", "rx")]
    [InlineData("svg-ellipse", "ry")]
    [InlineData("svg-rect", "width")]
    [InlineData("svg-rect", "height")]
    [InlineData("svg-line", "stroke-width")]
    [InlineData("coordinate-point", "radius")]
    public void Rejects_negative_geometry_dimensions(string kind, string property)
    {
        var scene = GuiBuilder.Create("svg-scene", "scene")
            .Child(kind, "invalid", node => node.Property(property, "-1"))
            .Build();

        Assert.Throws<ArgumentOutOfRangeException>(() => _renderer.Render(scene));
    }
    [Fact]
    public void Accepts_tree_at_the_configured_maximum_depth()
    {
        // The root is depth zero, so 256 parent nodes above a leaf reach depth 256.
        GuiNode tree = new GuiNode("svg-circle", "leaf");
        for (var depth = 0; depth < 256; depth++)
            tree = new GuiNode("svg-g", $"group-{depth}", children: new[] { tree });

        var svg = _renderer.Render(tree);

        Assert.Contains("id=\"leaf\"", svg);
    }

    [Fact]
    public void Rejects_excessive_tree_depth_before_recursive_svg_serialization()
    {
        GuiNode tree = new GuiNode("svg-circle", "leaf");
        for (var depth = 0; depth < 300; depth++)
            tree = new GuiNode("svg-g", $"group-{depth}", children: new[] { tree });

        var error = Assert.Throws<InvalidOperationException>(() => _renderer.Render(tree));
        Assert.Contains("maximum depth", error.Message);
        Assert.Contains("256", error.Message);
    }


    [Fact]
    public void Escapes_xml_attribute_values_and_preserves_non_ascii_text()
    {
        const string destination = "https://example.invalid/search?q=one&label=\"two\"";
        const string label = "R&D <atelier> — café";

        var scene = GuiBuilder.Create("svg-scene", "scene")
            .Child("svg-a", "external-link", link => link
                .Property("href", destination)
                .Child("svg-text", "link-label", text => text.Text(label)))
            .Build();

        var serialized = _renderer.Render(scene);
        var document = XDocument.Parse(serialized);
        XNamespace svg = "http://www.w3.org/2000/svg";
        var link = document.Descendants(svg + "a").Single();

        Assert.Equal(destination, (string?)link.Attribute("href"));
        Assert.Equal(label, link.Element(svg + "text")?.Value);
        Assert.Contains("&amp;", serialized);
        Assert.Contains("&lt;", serialized);
        Assert.Contains("café", serialized);
    }

    [Fact]
    public void Rendering_the_same_scene_twice_produces_identical_bytes()
    {
        var scene = GuiBuilder.Create("svg-scene", "scene")
            .Child("svg-defs", "defs", defs => defs
                .Child("svg-linear-gradient", "gradient", gradient => gradient
                    .Property("x1", "0%").Property("x2", "100%")
                    .Child("svg-stop", "start", stop => stop
                        .Property("offset", "0%").Property("stop-color", "#7ee0bd"))))
            .Child("svg-text", "caption", text => text.Text("Deterministic — scene")
                .Property("x", "4").Property("y", "12"))
            .Build();

        var first = _renderer.Render(scene);
        var second = _renderer.Render(scene);

        Assert.Equal(first, second);
    }


    [Theory]
    [InlineData("NaN")]
    [InlineData("Infinity")]
    [InlineData("-Infinity")]
    [InlineData("not-a-number")]
    public void Rejects_non_finite_or_malformed_numeric_geometry_properties(string value)
    {
        var scene = GuiBuilder.Create("svg-scene", "scene")
            .Child("svg-circle", "marker", circle => circle.Property("cx", value))
            .Build();

        var error = Assert.Throws<ArgumentException>(() => _renderer.Render(scene));
        Assert.Contains("invalid numeric 'cx'", error.Message);
    }

    [Theory]
    [InlineData("svg-a", "href")]
    [InlineData("svg-mpath", "href")]
    public void Rejects_blank_required_reference_properties(string kind, string property)
    {
        var scene = GuiBuilder.Create("svg-scene", "scene")
            .Child(kind, "reference", node => node.Property(property, "   "))
            .Build();

        Assert.Throws<ArgumentException>(() => _renderer.Render(scene));
    }

    [Fact]
    public void Rejects_duplicate_ids_for_any_enabled_coordinate_overlay()
    {
        var scene = GuiBuilder.Create("coordinate-system", "plot")
            .Property("grid", "visible")
            .Property("axes", "visible")
            .Child("svg-circle", "plot-axes", circle => circle.Property("r", "1"))
            .Build();

        var error = Assert.Throws<ArgumentException>(() => _renderer.Render(scene));
        Assert.Contains("plot-axes", error.Message);
        Assert.Contains("synthesized coordinate overlay", error.Message);
    }

    [Fact]
    public void Preserves_root_node_identity_as_the_svg_document_id()
    {
        var scene = GuiBuilder.Create("svg-scene", "workshop-scene")
            .Child("svg-circle", "marker", marker => marker.Property("r", "4"))
            .Build();

        var document = XDocument.Parse(_renderer.Render(scene));
        XNamespace svg = "http://www.w3.org/2000/svg";

        Assert.Equal("workshop-scene", (string?)document.Root!.Attribute("id"));
        Assert.Equal("marker", (string?)document.Descendants(svg + "circle").Single().Attribute("id"));
    }

    [Theory]
    [InlineData("gui-svg-title")]
    [InlineData("gui-svg-description")]
    public void Rejects_node_ids_that_collide_with_generated_accessibility_ids(string reservedId)
    {
        var scene = GuiBuilder.Create("svg-scene", "scene")
            .Property("description", "Scene description.")
            .Child("svg-circle", reservedId, marker => marker.Property("r", "4"))
            .Build();

        var error = Assert.Throws<ArgumentException>(() => _renderer.Render(scene));

        Assert.Contains(reservedId, error.Message);
    }

    [Fact]
    public void Rejects_scene_with_more_than_the_maximum_node_count_before_serialization()
    {
        var builder = GuiBuilder.Create("svg-scene", "scene");
        for (var i = 0; i < 100_000; i++)
            builder = builder.Child("svg-circle", $"marker-{i}");

        var scene = builder.Build();
        var error = Assert.Throws<InvalidOperationException>(() => _renderer.Render(scene));

        Assert.Contains("maximum node count (100000)", error.Message);
    }

}
