using System.Collections.ObjectModel;
using ImgPlacer.Enums;
using ImgPlacer.Models;
using ImgPlacer.Utils;
using Prism.Commands;
using Prism.Mvvm;

namespace ImgPlacer.ViewModels
{
    public class SettingPanelViewModel : BindableBase, IToolPanelViewModel
    {
        private readonly ImageCanvasViewerViewModel imageCanvasViewerViewModel;
        private readonly ImageLayerManagerViewModel imageLayerManagerViewModel;
        private bool isExpanded;
        private bool visibleFourthLayer = true;
        private double canvasWidth;
        private bool isInvertY;

        public SettingPanelViewModel(
            ImageCanvasViewerViewModel imageCanvasViewerViewModel,
            ImageLayerManagerViewModel imageLayerManagerViewModel)
        {
            var def = AppSettings.LoadOrDefault();
            TemplateTexts = new ObservableCollection<TemplateText>(def.Templates);
            IsInvertY = def.IsInvertY;
            AddDefaultTemplatesIfEmpty();

            this.imageCanvasViewerViewModel = imageCanvasViewerViewModel;
            this.imageLayerManagerViewModel = imageLayerManagerViewModel;
        }

        public double CanvasWidth
        {
            get => imageCanvasViewerViewModel.CanvasWidth;
            set
            {
                if (SetProperty(ref canvasWidth, value))
                {
                    AppSettings.CanvasWidth = value;
                    imageCanvasViewerViewModel.CanvasWidth = value;
                }
            }
        }

        public ObservableCollection<TemplateText> TemplateTexts { get; set; }

        public SideBarPanelKind PanelKind { get; } = SideBarPanelKind.Setting;

        public bool IsExpanded { get => isExpanded; set => SetProperty(ref isExpanded, value); }

        public bool VisibleFourthLayer
        {
            get => visibleFourthLayer;
            set => SetProperty(ref visibleFourthLayer, value);
        }

        public bool IsInvertY { get => isInvertY; set => SetProperty(ref isInvertY, value); }

        public DelegateCommand ToggleExpandedCommand => new(() =>
        {
            IsExpanded = !IsExpanded;
        });

        public DelegateCommand ToggleFourthLayerVisibilityCommand => new (() =>
        {
            imageLayerManagerViewModel.IsFourthColumnVisible = VisibleFourthLayer;
        });

        public DelegateCommand SetDefaultTemplatesCommand => new DelegateCommand(() =>
        {
            TemplateTexts.Clear();
            AddDefaultTemplatesIfEmpty();
        });

        public DelegateCommand SetInvertYFlagCommand => new DelegateCommand(() =>
        {
            AppSettings.IsInvertY = IsInvertY;
            AppSettings.Save();
        });

        private AppSettings AppSettings { get; } = new AppSettings();

        private void AddDefaultTemplatesIfEmpty()
        {
            if (TemplateTexts.Count != 0)
            {
                return;
            }

            TemplateTexts.Add(new TemplateText
            {
                ShortcutLabel = "Ctrl + Shift + I",
                Text = @"<anime name=""image"" a=""{{ a }}"" b=""{{ b }}""  c=""{{ c }}"" d=""{{ d }}"" x=""{{ x }}"" y=""{{ y }}""  scale=""{{ scale }}"" />",
                TemplateType = TemplateType.Image,
            });
            TemplateTexts.Add(new TemplateText
            {
                ShortcutLabel = "Ctrl + Shift + D",
                Text = @"<anime name=""draw"" b=""{{ b }}""  c=""{{ c }}"" d=""{{ d }}"" />",
                TemplateType = TemplateType.Draw,
            });
            TemplateTexts.Add(new TemplateText
            {
                ShortcutLabel = "Ctrl + S",
                Text = @"<anime name=""slide"" duration=""{{ duration }}"" distance=""{{ distance }}""  degree=""{{ degree }}"" repeatCount=""{{ repeatCount }}"" />",
                TemplateType = TemplateType.Slide,
            });
        }
    }
}