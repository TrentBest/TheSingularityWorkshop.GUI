using System;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using TheSingularityWorkshop.Workshop.Gui;
using TheSingularityWorkshop.GUI.WPF;

namespace TheSingularityWorkshop.GUI.WPF.Tests;

public sealed class WpfGuiAdaptiveLayoutViewTests
{
    [Fact]
    public void Host_waits_for_positive_size_then_replans_when_collapsed_host_becomes_visible_and_resizes()
    {
        RunOnSta(() =>
        {
            var root = GuiBuilder.Create("Panel", "root")
                .WithLayout(new GuiLayoutIntent(
                    direction: GuiLayoutDirection.Horizontal,
                    alignment: GuiLayoutAlignment.Start))
                .Child("Button", "first", child => child.Text("First")
                    .WithLayout(new GuiLayoutIntent(
                        width: new GuiLayoutAxis(preferred: 40),
                        height: new GuiLayoutAxis(preferred: 20))))
                .Build();

            var host = new WpfGuiAdaptiveLayoutView(root, "window-content", "primary-observer")
            {
                Visibility = Visibility.Collapsed
            };
            var window = new Window
            {
                Width = 360,
                Height = 220,
                Content = host,
                ShowInTaskbar = false
            };

            try
            {
                window.Show();
                window.UpdateLayout();
                Assert.Null(host.CurrentPlan);

                host.Visibility = Visibility.Visible;
                window.UpdateLayout();

                var firstPlan = Assert.IsType<GuiLayoutPlan>(host.CurrentPlan);
                Assert.Equal("window-content", firstPlan.ViewportId);
                Assert.Equal("primary-observer", firstPlan.ObserverId);
                Assert.Equal(host.ActualWidth, firstPlan.Root.Bounds.Width, precision: 3);
                Assert.Equal(host.ActualHeight, firstPlan.Root.Bounds.Height, precision: 3);
                var firstWidth = firstPlan.Root.Bounds.Width;

                window.Width = 520;
                window.UpdateLayout();

                var resizedPlan = Assert.IsType<GuiLayoutPlan>(host.CurrentPlan);
                Assert.True(resizedPlan.Root.Bounds.Width > firstWidth);
                Assert.Equal(host.ActualWidth, resizedPlan.Root.Bounds.Width, precision: 3);
                Assert.Equal(host.ActualHeight, resizedPlan.Root.Bounds.Height, precision: 3);
            }
            finally
            {
                window.Close();
            }
        });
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
