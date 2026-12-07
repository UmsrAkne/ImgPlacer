using System.Globalization;
using System.Windows.Controls;
using System.Windows.Input;
using ImgPlacer.ViewModels;

namespace ImgPlacer.Views.Controls
{
    public partial class CanvasSliderPanel
    {
        public CanvasSliderPanel()
        {
            InitializeComponent();
        }

        private void DistanceInput_LostKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e)
        {
            CommitDistance();
        }

        private void DistanceInput_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                CommitDistance();
                e.Handled = true;
            }
            else if (e.Key == Key.Escape)
            {
                DistanceInput.GetBindingExpression(TextBox.TextProperty)?.UpdateTarget();
                e.Handled = true;
            }
        }

        private void CommitDistance()
        {
            if (DataContext is CanvasSliderPanelViewModel viewModel &&
                int.TryParse(DistanceInput.Text, NumberStyles.Integer, CultureInfo.CurrentCulture, out var value) &&
                value is >= 0 and <= 2000)
            {
                viewModel.Distance = value;
            }

            DistanceInput.GetBindingExpression(TextBox.TextProperty)?.UpdateTarget();
        }
    }
}