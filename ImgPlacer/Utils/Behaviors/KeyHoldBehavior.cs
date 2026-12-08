using System.Windows;
using System;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using Microsoft.Xaml.Behaviors;

namespace ImgPlacer.Utils.Behaviors
{
    public class KeyHoldBehavior : Behavior<FrameworkElement>
    {
        public readonly static DependencyProperty TargetKeyProperty =
            DependencyProperty.Register(
                nameof(TargetKey),
                typeof(Key),
                typeof(KeyHoldBehavior),
                new PropertyMetadata(Key.Space));

        public readonly static DependencyProperty PressCommandProperty =
            DependencyProperty.Register(
                nameof(PressCommand),
                typeof(ICommand),
                typeof(KeyHoldBehavior),
                new PropertyMetadata(null));

        public readonly static DependencyProperty ReleaseCommandProperty =
            DependencyProperty.Register(
                nameof(ReleaseCommand),
                typeof(ICommand),
                typeof(KeyHoldBehavior),
                new PropertyMetadata(null));

        public readonly static DependencyProperty ListenOnWindowProperty =
            DependencyProperty.Register(
                nameof(ListenOnWindow),
                typeof(bool),
                typeof(KeyHoldBehavior),
                new PropertyMetadata(true, OnListenOnWindowChanged));

        public readonly static DependencyProperty IgnoreWhenTextBoxFocusedProperty =
            DependencyProperty.Register(
                nameof(IgnoreWhenTextBoxFocused),
                typeof(bool),
                typeof(KeyHoldBehavior),
                new PropertyMetadata(true));

        private bool isHolding;
        private Window targetWindow;

        public Key TargetKey { get => (Key)GetValue(TargetKeyProperty); set => SetValue(TargetKeyProperty, value); }

        public ICommand PressCommand
        {
            get => (ICommand)GetValue(PressCommandProperty);
            set => SetValue(PressCommandProperty, value);
        }

        public ICommand ReleaseCommand
        {
            get => (ICommand)GetValue(ReleaseCommandProperty);
            set => SetValue(ReleaseCommandProperty, value);
        }

        public bool ListenOnWindow
        {
            get => (bool)GetValue(ListenOnWindowProperty);
            set => SetValue(ListenOnWindowProperty, value);
        }

        public bool IgnoreWhenTextBoxFocused
        {
            get => (bool)GetValue(IgnoreWhenTextBoxFocusedProperty);
            set => SetValue(IgnoreWhenTextBoxFocusedProperty, value);
        }

        protected override void OnAttached()
        {
            base.OnAttached();
            AssociatedObject.Loaded += OnLoaded;
            AssociatedObject.Unloaded += OnUnloaded;
            AssociatedObject.IsVisibleChanged += OnIsVisibleChanged;

            UpdateEventSubscriptions();
        }

        protected override void OnDetaching()
        {
            base.OnDetaching();
            AssociatedObject.Loaded -= OnLoaded;
            AssociatedObject.Unloaded -= OnUnloaded;
            AssociatedObject.IsVisibleChanged -= OnIsVisibleChanged;

            DetachAllEvents();
        }

        private static void OnListenOnWindowChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is KeyHoldBehavior behavior && behavior.AssociatedObject != null)
            {
                behavior.UpdateEventSubscriptions();
            }
        }

        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            UpdateEventSubscriptions();
        }

        private void OnUnloaded(object sender, RoutedEventArgs e)
        {
            DetachAllEvents();
        }

        private void OnIsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            if (AssociatedObject != null && !AssociatedObject.IsVisible)
            {
                ReleaseHold();
            }
        }

        private void OnWindowDeactivated(object sender, EventArgs e)
        {
            ReleaseHold();
        }

        private void UpdateEventSubscriptions()
        {
            DetachAllEvents();

            if (AssociatedObject == null)
            {
                return;
            }

            if (ListenOnWindow)
            {
                targetWindow = Window.GetWindow(AssociatedObject);
                if (targetWindow != null)
                {
                    targetWindow.PreviewKeyDown += OnPreviewKeyDown;
                    targetWindow.PreviewKeyUp += OnPreviewKeyUp;
                    targetWindow.Deactivated += OnWindowDeactivated;
                }
            }
            else
            {
                AssociatedObject.PreviewKeyDown += OnPreviewKeyDown;
                AssociatedObject.PreviewKeyUp += OnPreviewKeyUp;
                AssociatedObject.LostKeyboardFocus += OnLostKeyboardFocus;
            }
        }

        private void DetachAllEvents()
        {
            if (targetWindow != null)
            {
                targetWindow.PreviewKeyDown -= OnPreviewKeyDown;
                targetWindow.PreviewKeyUp -= OnPreviewKeyUp;
                targetWindow.Deactivated -= OnWindowDeactivated;
                targetWindow = null;
            }

            if (AssociatedObject != null)
            {
                AssociatedObject.PreviewKeyDown -= OnPreviewKeyDown;
                AssociatedObject.PreviewKeyUp -= OnPreviewKeyUp;
                AssociatedObject.LostKeyboardFocus -= OnLostKeyboardFocus;
            }

            ReleaseHold();
        }

        private void OnPreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (AssociatedObject == null || !AssociatedObject.IsVisible)
            {
                return;
            }

            if (IgnoreWhenTextBoxFocused && (Keyboard.FocusedElement is TextBoxBase || Keyboard.FocusedElement is PasswordBox))
            {
                return;
            }

            var key = e.Key == Key.System ? e.SystemKey : e.Key;
            if (key != TargetKey || e.IsRepeat)
            {
                return;
            }

            if (!isHolding)
            {
                isHolding = true;
                if (PressCommand != null && PressCommand.CanExecute(null))
                {
                    PressCommand.Execute(null);
                }
            }
        }

        private void OnPreviewKeyUp(object sender, KeyEventArgs e)
        {
            var key = e.Key == Key.System ? e.SystemKey : e.Key;
            if (key != TargetKey)
            {
                return;
            }

            ReleaseHold();
        }

        private void OnLostKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e)
        {
            ReleaseHold();
        }

        private void ReleaseHold()
        {
            if (isHolding)
            {
                isHolding = false;
                if (ReleaseCommand != null && ReleaseCommand.CanExecute(null))
                {
                    ReleaseCommand.Execute(null);
                }
            }
        }
    }
}