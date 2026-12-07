using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using TheSingularityWorkshop.GUI.Tests.Shared;
using TheSingularityWorkshop.GUI.WPF;
using Xunit;

namespace TheSingularityWorkshop.GUI.WPF.Tests;

public sealed class CapsuleClinicPresentationTests
{
    [Fact]
    public void Wpf_manifests_the_shared_experience_projection_and_dispatches_explicit_player_intent()
    {
        RunOnSta(() =>
        {
            string? dispatched = null;
            var snapshot = new CapsuleClinicSnapshot(
                Score: 120,
                Level: 3,
                Progress: 45,
                Player: "Ada",
                Room: "Clinic 7",
                Connected: true,
                Paused: false);
            var tree = CapsuleClinicPresentation.Build(snapshot);
            var view = WpfGuiRenderer.Render(tree, commandId => dispatched = commandId);
            var elements = Enumerate(view).OfType<FrameworkElement>().ToArray();

            Assert.Contains(elements.OfType<TextBlock>(), text => text.Text == "Capsule Clinic");
            Assert.Contains(elements.OfType<TextBlock>(), text => text.Text == "Score: 120");
            Assert.Contains(elements.OfType<TextBlock>(), text => text.Text == "Progress: 45%");
            Assert.Contains(elements.OfType<TextBlock>(), text => text.Text == "Connected");

            var cell = elements.OfType<Button>()
                .Single(button => WpfGuiIdentity.GetNodeId(button) == "board.cell.0.0");
            cell.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));

            Assert.Equal("capsule.cell.select.0.0", dispatched);
        });
    }

    private static IEnumerable<DependencyObject> Enumerate(DependencyObject root)
    {
        yield return root;
        foreach (var child in LogicalTreeHelper.GetChildren(root).OfType<DependencyObject>())
        {
            foreach (var descendant in Enumerate(child))
                yield return descendant;
        }
    }

    private static void RunOnSta(Action action)
    {
        Exception? failure = null;
        var thread = new Thread(() =>
        {
            try { action(); }
            catch (Exception exception) { failure = exception; }
        });
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        thread.Join();

        if (failure is not null)
            throw new Xunit.Sdk.XunitException($"STA test action failed: {failure}");
    }
}
