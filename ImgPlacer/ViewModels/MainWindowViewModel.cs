using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using ImgPlacer.Enums;
using ImgPlacer.Models;
using ImgPlacer.Utils;
using Prism.Commands;
using Prism.Mvvm;

namespace ImgPlacer.ViewModels;

public class MainWindowViewModel : BindableBase
{
    private readonly CanvasSliderPanelViewModel canvasSliderPanelViewModel;
    private readonly CopyHistoryListViewModel copyHistoryListViewModel;
    private readonly SettingPanelViewModel settingPanelViewModel;
    private string title = "ImgPlacer";

    public MainWindowViewModel(
        ImageLayerManagerViewModel imageLayerManagerViewModel,
        ImageCanvasViewerViewModel imageCanvasViewerViewModel,
        IEnumerable<IToolPanelViewModel> toolPanelViewModels)
    {
        ImageCanvasViewerViewModel = imageCanvasViewerViewModel;
        ImageLayerManagerViewModel = imageLayerManagerViewModel;

        var panelVms = toolPanelViewModels.ToList();
        canvasSliderPanelViewModel = panelVms.OfType<CanvasSliderPanelViewModel>().FirstOrDefault();
        copyHistoryListViewModel = panelVms.OfType<CopyHistoryListViewModel>().FirstOrDefault();
        settingPanelViewModel = panelVms.OfType<SettingPanelViewModel>().FirstOrDefault();

        foreach (var vm in panelVms)
        {
            ToolPanelViewModelCollection.Add(vm);
        }

        App.Settings.SettingPanelViewModel = settingPanelViewModel;
        App.Settings.ImageCanvasViewerViewModel = ImageCanvasViewerViewModel;

        SetDebugData();
    }

    public string Title { get => title; set => SetProperty(ref title, value); }

    public ImageLayerManagerViewModel ImageLayerManagerViewModel { get; private set; }

    public ImageCanvasViewerViewModel ImageCanvasViewerViewModel { get; private set; }

    public ObservableCollection<IToolPanelViewModel> ToolPanelViewModelCollection { get; set; } = new ();

    public DelegateCommand<string> CopyTagCommand => new ((param) =>
    {
        var toType = param switch
        {
            "animation-image" => TemplateType.Image,
            "animation-draw" => TemplateType.Draw,
            "animation-slide" => TemplateType.Slide,
            _ => TemplateType.Image,
        };

        var sourceData = new TemplateSourceData
        {
            LayerFileNames = ImageLayerManagerViewModel.Layers
                .Select(l => l.SelectedImage?.FileName)
                .ToList(),
            Canvas = new CanvasPlacementParameters
            {
                CenterOffset = ImageCanvasViewerViewModel.GetCenteredOffset(),
                Zoom = ImageCanvasViewerViewModel.Zoom,
                InvertY = settingPanelViewModel?.IsInvertY ?? false,
            },
            Slide = new SlideParameters
            {
                Duration = canvasSliderPanelViewModel?.Duration ?? 0,
                Distance = canvasSliderPanelViewModel?.Distance ?? 0,
                Degree = canvasSliderPanelViewModel?.Degree ?? 0,
                RepeatCount = canvasSliderPanelViewModel?.RepeatCount ?? 1,
            },
        };

        var model = TagTemplateService.CreateModel(toType, sourceData);
        var template = settingPanelViewModel?.TemplateTexts.FirstOrDefault(tpl => tpl.TemplateType == toType);
        var text = TagTemplateService.Render(template?.Text, model);

        if (text != null)
        {
            Clipboard.SetText(text);
            copyHistoryListViewModel?.CopyHistories.Add(ImageCanvasViewerViewModel.GetClone());
        }
    });

    [Conditional("DEBUG")]
    private void SetDebugData()
    {
    }
}