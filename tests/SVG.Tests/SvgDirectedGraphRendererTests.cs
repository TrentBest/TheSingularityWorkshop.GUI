using System.Text.RegularExpressions;
using System.Xml.Linq;
using TheSingularityWorkshop.Workshop.Gui.Svg;
using Xunit;

namespace TheSingularityWorkshop.GUI.SVG.Tests;

public sealed class SvgDirectedGraphRendererTests
{
    private static readonly XNamespace Svg = "http://www.w3.org/2000/svg";
    private readonly SvgDirectedGraphRenderer _renderer = new();

    [Fact]
    public void Output_is_deterministic_when_input_collections_are_reordered()
    {
        var first = CreateGraph();
        var second = first with
        {
            Nodes = first.Nodes.Reverse().ToArray(),
            Edges = first.Edges.Reverse().ToArray(),
            Clusters = first.Clusters!.Reverse().ToArray(),
            Legend = first.Legend!.Reverse().ToArray()
        };

        Assert.Equal(_renderer.Render(first), _renderer.Render(second));
    }

    [Fact]
    public void Renders_accessible_metadata_directional_edges_and_explicit_nested_clusters()
    {
        var document = XDocument.Parse(_renderer.Render(CreateGraph()));
        var root = document.Root!;

        Assert.Equal("img", (string?)root.Attribute("role"));
        Assert.Equal("graph-title graph-description", (string?)root.Attribute("aria-labelledby"));
        Assert.Contains("Repository dependency graph", root.Element(Svg + "title")!.Value);
        Assert.Contains("Read-only configuration projection", root.Element(Svg + "desc")!.Value);
        Assert.Equal(2, root.Descendants(Svg + "g").Count(x => x.Attribute("data-cluster-id") is not null));
        Assert.Contains(root.Descendants(Svg + "path"), x => ((string?)x.Attribute("d"))?.Contains(" V ", StringComparison.Ordinal) == true);
        Assert.Contains(root.Descendants(Svg + "path"), x => (string?)x.Attribute("marker-end") == "url(#graph-arrow)");
        Assert.Contains(root.Descendants(Svg + "text"), x => x.Value == "depends on");
        Assert.Contains(root.Descendants(Svg + "text"), x => x.Value == "ADP");
    }

    [Fact]
    public void Applies_legend_category_shapes_to_nodes_and_legend_swatches()
    {
        var graph = new SvgDirectedGraph(
            new[]
            {
                new SvgGraphNode("diamond-node", "Diamond", Category: "decision"),
                new SvgGraphNode("circle-node", "Circle", Category: "event")
            },
            Array.Empty<SvgGraphEdge>(),
            Legend: new[]
            {
                new SvgGraphLegendEntry("decision", "Decision", "diamond"),
                new SvgGraphLegendEntry("event", "Event", "circle")
            });
        var root = XDocument.Parse(_renderer.Render(graph)).Root!;

        Assert.Contains(root.Descendants(Svg + "polygon"), x =>
            (string?)x.Parent?.Attribute("data-node-id") == "diamond-node");
        Assert.Contains(root.Descendants(Svg + "ellipse"), x =>
            (string?)x.Parent?.Attribute("data-node-id") == "circle-node");
        Assert.Equal(2, root.Descendants(Svg + "polygon").Count());
        Assert.Equal(2, root.Descendants(Svg + "ellipse").Count());
    }

    [Fact]
    public void Rejects_unsupported_legend_category_shapes()
    {
        var graph = new SvgDirectedGraph(
            new[] { new SvgGraphNode("node", "Node", Category: "unknown") },
            Array.Empty<SvgGraphEdge>(),
            Legend: new[] { new SvgGraphLegendEntry("unknown", "Unknown", "starburst") });

        Assert.Throws<ArgumentException>(() => _renderer.Render(graph));
    }

    [Fact]
    public void Escapes_text_and_emits_only_validated_https_links()
    {
        var graph = new SvgDirectedGraph(
            new[] { new SvgGraphNode("repo-a", "A < B & C", HttpsLink: "https://example.com/repo-a") },
            Array.Empty<SvgGraphEdge>(),
            Title: "Graph <safe>");
        var markup = _renderer.Render(graph);
        var document = XDocument.Parse(markup);

        Assert.Contains("A &lt; B &amp; C", markup);
        Assert.Contains("Graph &lt;safe&gt;", markup);
        Assert.Equal("https://example.com/repo-a",
            (string?)document.Descendants(Svg + "a").Single().Attribute("href"));
        Assert.Throws<ArgumentException>(() => _renderer.Render(graph with
        {
            Nodes = new[] { new SvgGraphNode("repo-a", "Unsafe", HttpsLink: "javascript:alert(1)") }
        }));
    }

    [Fact]
    public void Rejects_duplicate_ids_dangling_edges_and_cluster_cycles()
    {
        var duplicate = new SvgDirectedGraph(
            new[] { new SvgGraphNode("same", "One"), new SvgGraphNode("same", "Two") },
            Array.Empty<SvgGraphEdge>());
        Assert.Throws<ArgumentException>(() => _renderer.Render(duplicate));

        var dangling = new SvgDirectedGraph(
            new[] { new SvgGraphNode("present", "Present") },
            new[] { new SvgGraphEdge("edge", "present", "missing") });
        Assert.Throws<ArgumentException>(() => _renderer.Render(dangling));

        var cyclic = new SvgDirectedGraph(
            new[] { new SvgGraphNode("node", "Node") },
            Array.Empty<SvgGraphEdge>(),
            new[]
            {
                new SvgGraphCluster("cluster-a", "A", new[] { "node" }, new[] { "cluster-b" }),
                new SvgGraphCluster("cluster-b", "B", new[] { "node" }, new[] { "cluster-a" })
            });
        Assert.Throws<ArgumentException>(() => _renderer.Render(cyclic));
    }

    [Fact]
    public void Wraps_long_legends_into_rows_inside_the_viewBox()
    {
        var labels = Enumerable.Range(0, 5)
            .Select(i => $"Legend category {i:D2} long label")
            .ToArray();
        var graph = new SvgDirectedGraph(
            new[] { new SvgGraphNode("node", "Node") },
            Array.Empty<SvgGraphEdge>(),
            Legend: labels.Select((label, i) =>
                new SvgGraphLegendEntry($"category-{i:D2}", label)).ToArray());

        var root = XDocument.Parse(_renderer.Render(graph)).Root!;
        var viewBox = ((string)root.Attribute("viewBox")!).Split(' ')
            .Select(value => double.Parse(value, System.Globalization.CultureInfo.InvariantCulture))
            .ToArray();
        var legendTexts = root.Descendants(Svg + "text")
            .Where(element => labels.Contains(element.Value))
            .ToArray();
        var yPositions = legendTexts.Select(element =>
            double.Parse((string)element.Attribute("y")!, System.Globalization.CultureInfo.InvariantCulture))
            .Distinct().ToArray();

        Assert.Equal(labels.Length, legendTexts.Length);
        Assert.True(yPositions.Length > 1);
        Assert.All(yPositions, y => Assert.InRange(y, 0, viewBox[3]));
        Assert.True(viewBox[2] >= 220 + 96);
    }

    [Fact]
    public void Rejects_null_graph_entries_and_missing_cluster_or_legend_data()
    {
        var nullNode = new SvgDirectedGraph(
            new SvgGraphNode[] { null! },
            Array.Empty<SvgGraphEdge>());
        Assert.Throws<ArgumentException>(() => _renderer.Render(nullNode));

        var nullEdge = new SvgDirectedGraph(
            new[] { new SvgGraphNode("node", "Node") },
            new SvgGraphEdge[] { null! });
        Assert.Throws<ArgumentException>(() => _renderer.Render(nullEdge));

        var nullCluster = new SvgDirectedGraph(
            new[] { new SvgGraphNode("node", "Node") },
            Array.Empty<SvgGraphEdge>(),
            new SvgGraphCluster[] { null! });
        Assert.Throws<ArgumentException>(() => _renderer.Render(nullCluster));

        var missingMembers = new SvgDirectedGraph(
            new[] { new SvgGraphNode("node", "Node") },
            Array.Empty<SvgGraphEdge>(),
            new[] { new SvgGraphCluster("cluster", "Cluster", null!) });
        Assert.Throws<ArgumentException>(() => _renderer.Render(missingMembers));

        var nullLegend = new SvgDirectedGraph(
            new[] { new SvgGraphNode("node", "Node") },
            Array.Empty<SvgGraphEdge>(),
            Legend: new SvgGraphLegendEntry[] { null! });
        Assert.Throws<ArgumentException>(() => _renderer.Render(nullLegend));

        var emptyLegendLabel = new SvgDirectedGraph(
            new[] { new SvgGraphNode("node", "Node") },
            Array.Empty<SvgGraphEdge>(),
            Legend: new[] { new SvgGraphLegendEntry("category", " ") });
        Assert.Throws<ArgumentException>(() => _renderer.Render(emptyLegendLabel));
    }

    [Fact]
    public void Rejects_unbounded_graphs_and_non_https_links()
    {
        var nodes = Enumerable.Range(0, 251).Select(i => new SvgGraphNode($"node-{i}", $"Node {i}")).ToArray();
        Assert.Throws<ArgumentException>(() => _renderer.Render(new SvgDirectedGraph(nodes, Array.Empty<SvgGraphEdge>())));
        Assert.Throws<ArgumentException>(() => _renderer.Render(new SvgDirectedGraph(
            new[] { new SvgGraphNode("node", "Node", HttpsLink: "http://example.com") },
            Array.Empty<SvgGraphEdge>())));
    }

    [Fact]
    public void Centers_the_focal_node_in_the_final_viewBox()
    {
        var graph = new SvgDirectedGraph(
            new[]
            {
                new SvgGraphNode("a", "A"),
                new SvgGraphNode("b", "B"),
                new SvgGraphNode("c", "C")
            },
            Array.Empty<SvgGraphEdge>(),
            FocalNodeId: "a");
        var root = XDocument.Parse(_renderer.Render(graph)).Root!;
        var viewBox = ((string)root.Attribute("viewBox")!).Split(' ').Select(double.Parse).ToArray();
        var focal = root.Descendants(Svg + "g").Single(x => (string?)x.Attribute("data-node-id") == "a")
            .Element(Svg + "rect")!;
        var x = double.Parse((string)focal.Attribute("x")!, System.Globalization.CultureInfo.InvariantCulture);
        var y = double.Parse((string)focal.Attribute("y")!, System.Globalization.CultureInfo.InvariantCulture);
        var width = double.Parse((string)focal.Attribute("width")!, System.Globalization.CultureInfo.InvariantCulture);
        var height = double.Parse((string)focal.Attribute("height")!, System.Globalization.CultureInfo.InvariantCulture);

        Assert.Equal(viewBox[2] / 2, x + width / 2, 3);
        Assert.Equal(viewBox[3] / 2, y + height / 2, 3);
    }

    [Fact]
    public void Preserves_parallel_edges_self_loops_and_disconnected_nodes()
    {
        var graph = new SvgDirectedGraph(
            new[]
            {
                new SvgGraphNode("a", "Node A"),
                new SvgGraphNode("b", "Node B"),
                new SvgGraphNode("isolated", "Isolated node")
            },
            new[]
            {
                new SvgGraphEdge("self", "a", "a", "loops"),
                new SvgGraphEdge("parallel-a", "a", "b", "first"),
                new SvgGraphEdge("parallel-b", "a", "b", "second")
            });
        var root = XDocument.Parse(_renderer.Render(graph)).Root!;

        Assert.Equal(3, root.Descendants(Svg + "path").Count(x => x.Attribute("marker-end") is not null));
        Assert.Contains(root.Descendants(Svg + "text"), x => x.Value == "Isolated node");
        Assert.Contains(root.Descendants(Svg + "text"), x => x.Value == "first");
        Assert.Contains(root.Descendants(Svg + "text"), x => x.Value == "second");
    }

    [Fact]
    public void Keeps_parallel_self_loop_curves_inside_the_viewBox()
    {
        var graph = new SvgDirectedGraph(
            new[] { new SvgGraphNode("node", "Node") },
            new[]
            {
                new SvgGraphEdge("loop-a", "node", "node"),
                new SvgGraphEdge("loop-b", "node", "node"),
                new SvgGraphEdge("loop-c", "node", "node")
            });
        var root = XDocument.Parse(_renderer.Render(graph)).Root!;
        var viewBox = ((string)root.Attribute("viewBox")!).Split(' ')
            .Select(value => double.Parse(value, System.Globalization.CultureInfo.InvariantCulture))
            .ToArray();
        var node = root.Descendants(Svg + "g")
            .Single(element => (string?)element.Attribute("data-node-id") == "node")
            .Element(Svg + "rect")!;
        var nodeRight = double.Parse((string)node.Attribute("x")!, System.Globalization.CultureInfo.InvariantCulture)
            + double.Parse((string)node.Attribute("width")!, System.Globalization.CultureInfo.InvariantCulture);

        var loopPaths = root.Descendants(Svg + "path")
            .Where(element => element.Attribute("marker-end") is not null)
            .ToArray();
        Assert.Equal(3, loopPaths.Length);
        foreach (var path in loopPaths)
        {
            var coordinates = Regex.Matches((string)path.Attribute("d")!, @"-?\\d+(?:\\.\\d+)?")
                .Cast<Match>()
                .Select(match => double.Parse(match.Value, System.Globalization.CultureInfo.InvariantCulture))
                .ToArray();
            Assert.All(coordinates.Where((_, index) => index % 2 == 0),
                x => Assert.InRange(x, 0, viewBox[2]));
            Assert.All(coordinates.Where((_, index) => index % 2 == 1),
                y => Assert.InRange(y, 0, viewBox[3]));
        }

        Assert.True(viewBox[2] >= nodeRight + 55);
    }

    [Fact]
    public void Preserves_long_labels_and_bounds_large_graphs()
    {
        const string longLabel = "A deliberately long repository label that remains caller-owned and is not silently truncated";
        var graph = new SvgDirectedGraph(
            new[] { new SvgGraphNode("long-label", longLabel) },
            Array.Empty<SvgGraphEdge>());
        var root = XDocument.Parse(_renderer.Render(graph)).Root!;

        Assert.Contains(root.Descendants(Svg + "text"), x => x.Value == longLabel);
        var nodes = Enumerable.Range(0, 250).Select(i => new SvgGraphNode($"node-{i}", $"Node {i}")).ToArray();
        Assert.NotEmpty(XDocument.Parse(_renderer.Render(new SvgDirectedGraph(nodes, Array.Empty<SvgGraphEdge>()))).Root!.Elements());
    }

    private static SvgDirectedGraph CreateGraph() => new(
        new[]
        {
            new SvgGraphNode("repo-a", "Repository A", "Focal repository", "repository"),
            new SvgGraphNode("repo-b", "Repository B", "Shared dependency", "repository"),
            new SvgGraphNode("repo-c", "Repository C", "Dependent", "repository")
        },
        new[]
        {
            new SvgGraphEdge("edge-a-b", "repo-a", "repo-b", "depends on"),
            new SvgGraphEdge("edge-c-a", "repo-c", "repo-a", "depends on")
        },
        new[]
        {
            new SvgGraphCluster("cluster-adp", "ADP", new[] { "repo-a" }, new[] { "cluster-member" }),
            new SvgGraphCluster("cluster-member", "Member set", new[] { "repo-a", "repo-b" })
        },
        new[] { new SvgGraphLegendEntry("repository", "Repository") },
        "Repository dependency graph",
        "Read-only configuration projection",
        "Source: exact commit SHA; evidence is read-only",
        "repo-a");
}
