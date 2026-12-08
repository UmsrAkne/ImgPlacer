using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using ImgPlacer.Utils.Behaviors;
using Prism.Commands;

namespace ImgPlacer.Tests.Utils
{
    [TestFixture]
    [Apartment(ApartmentState.STA)]
    public class KeyHoldBehaviorTests
    {
        [Test]
        public void DefaultProperties_AreCorrect()
        {
            var behavior = new KeyHoldBehavior();

            Assert.That(behavior.TargetKey, Is.EqualTo(Key.Space));
            Assert.That(behavior.ListenOnWindow, Is.True);
            Assert.That(behavior.IgnoreWhenTextBoxFocused, Is.True);
            Assert.That(behavior.PressCommand, Is.Null);
            Assert.That(behavior.ReleaseCommand, Is.Null);
        }

        [Test]
        public void Properties_CanBeSet()
        {
            var pressExecuted = false;
            var releaseExecuted = false;
            var pressCommand = new DelegateCommand(() => pressExecuted = true);
            var releaseCommand = new DelegateCommand(() => releaseExecuted = true);

            var behavior = new KeyHoldBehavior
            {
                TargetKey = Key.A,
                ListenOnWindow = false,
                IgnoreWhenTextBoxFocused = false,
                PressCommand = pressCommand,
                ReleaseCommand = releaseCommand,
            };

            Assert.That(behavior.TargetKey, Is.EqualTo(Key.A));
            Assert.That(behavior.ListenOnWindow, Is.False);
            Assert.That(behavior.IgnoreWhenTextBoxFocused, Is.False);
            Assert.That(behavior.PressCommand, Is.EqualTo(pressCommand));
            Assert.That(behavior.ReleaseCommand, Is.EqualTo(releaseCommand));

            behavior.PressCommand.Execute(null);
            Assert.That(pressExecuted, Is.True);

            behavior.ReleaseCommand.Execute(null);
            Assert.That(releaseExecuted, Is.True);
        }

        [Test]
        public void WindowKeyEvents_TriggerPressAndReleaseCommands()
        {
            var pressCount = 0;
            var releaseCount = 0;

            var window = new Window();
            var panel = new StackPanel();
            window.Content = panel;

            var behavior = new KeyHoldBehavior
            {
                TargetKey = Key.Space,
                ListenOnWindow = true,
                PressCommand = new DelegateCommand(() => pressCount++),
                ReleaseCommand = new DelegateCommand(() => releaseCount++),
            };

            panel.Resources.Add("Behavior", behavior);
            Microsoft.Xaml.Behaviors.Interaction.GetBehaviors(panel).Add(behavior);

            window.Show();

            try
            {
                // Simulate PreviewKeyDown for Space on Window
                var keyDownArgs = new KeyEventArgs(
                    Keyboard.PrimaryDevice,
                    new System.Windows.Interop.HwndSource(0, 0, 0, 0, 0, "test", IntPtr.Zero),
                    0,
                    Key.Space)
                {
                    RoutedEvent = Keyboard.PreviewKeyDownEvent,
                };

                window.RaiseEvent(keyDownArgs);
                Assert.That(pressCount, Is.EqualTo(1));

                // Repeat key press should be ignored
                window.RaiseEvent(keyDownArgs);
                Assert.That(pressCount, Is.EqualTo(1));

                // Simulate PreviewKeyUp for Space on Window
                var keyUpArgs = new KeyEventArgs(
                    Keyboard.PrimaryDevice,
                    new System.Windows.Interop.HwndSource(0, 0, 0, 0, 0, "test", IntPtr.Zero),
                    0,
                    Key.Space)
                {
                    RoutedEvent = Keyboard.PreviewKeyUpEvent,
                };

                window.RaiseEvent(keyUpArgs);
                Assert.That(releaseCount, Is.EqualTo(1));
            }
            finally
            {
                window.Close();
            }
        }

        [Test]
        public void WhenPanelIsCollapsed_WindowKeyPressDoesNotTriggerCommand()
        {
            var pressCount = 0;

            var window = new Window();
            var panel = new StackPanel { Visibility = Visibility.Collapsed };
            window.Content = panel;

            var behavior = new KeyHoldBehavior
            {
                TargetKey = Key.Space,
                ListenOnWindow = true,
                PressCommand = new DelegateCommand(() => pressCount++),
            };

            Microsoft.Xaml.Behaviors.Interaction.GetBehaviors(panel).Add(behavior);

            window.Show();

            try
            {
                var keyDownArgs = new KeyEventArgs(
                    Keyboard.PrimaryDevice,
                    new System.Windows.Interop.HwndSource(0, 0, 0, 0, 0, "test", IntPtr.Zero),
                    0,
                    Key.Space)
                {
                    RoutedEvent = Keyboard.PreviewKeyDownEvent,
                };

                window.RaiseEvent(keyDownArgs);
                Assert.That(pressCount, Is.EqualTo(0));
            }
            finally
            {
                window.Close();
            }
        }

        [Test]
        public void WhenTextBoxIsFocused_AndIgnoreWhenTextBoxFocusedIsTrue_KeyPressIsIgnored()
        {
            var pressCount = 0;

            var window = new Window();
            var panel = new StackPanel();
            var textBox = new TextBox();
            panel.Children.Add(textBox);
            window.Content = panel;

            var behavior = new KeyHoldBehavior
            {
                TargetKey = Key.Space,
                ListenOnWindow = true,
                IgnoreWhenTextBoxFocused = true,
                PressCommand = new DelegateCommand(() => pressCount++),
            };

            Microsoft.Xaml.Behaviors.Interaction.GetBehaviors(panel).Add(behavior);

            window.Show();

            try
            {
                textBox.Focus();
                Keyboard.Focus(textBox);

                var keyDownArgs = new KeyEventArgs(
                    Keyboard.PrimaryDevice,
                    new System.Windows.Interop.HwndSource(0, 0, 0, 0, 0, "test", IntPtr.Zero),
                    0,
                    Key.Space)
                {
                    RoutedEvent = Keyboard.PreviewKeyDownEvent,
                };

                window.RaiseEvent(keyDownArgs);
                Assert.That(pressCount, Is.EqualTo(0));
            }
            finally
            {
                window.Close();
            }
        }
    }
}
