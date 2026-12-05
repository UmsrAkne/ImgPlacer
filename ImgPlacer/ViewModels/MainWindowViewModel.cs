using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using ImgPlacer.Enums;
using ImgPlacer.Utils;
using Prism.Commands;
using Prism.Mvvm;

namespace ImgPlacer.ViewModels;

public class MainWindowViewModel : BindableBase
{
    private readonly ToolPanelContext context;
    private string title = "ImgPlacer";

    public MainWindowViewModel(
        ImageLayerManagerViewModel imageLayerManagerViewModel,
        ImageCanvasViewerViewModel imageCanvasViewerViewModel,
        IEnumerable<IToolPanelViewModel> toolPanelViewModels)
    {
        ImageCanvasViewerViewModel = imageCanvasViewerViewModel;
        ImageLayerManagerViewModel = imageLayerManagerViewModel;
        ImageLayerManagerViewModel.ImageCanvasViewerViewModel = ImageCanvasViewerViewModel;

        var panelVms = toolPanelViewModels.ToList();
        CanvasSliderPanelViewModel = panelVms.OfType<CanvasSliderPanelViewModel>().FirstOrDefault();
        XElementInputPanelViewModel = panelVms.OfType<XElementInputPanelViewModel>().FirstOrDefault();
        CopyHistoryListViewModel = panelVms.OfType<CopyHistoryListViewModel>().FirstOrDefault();
        XmlEditorPanelViewModel = panelVms.OfType<XmlEditorPanelViewModel>().FirstOrDefault();
        SettingPanelViewModel = panelVms.OfType<SettingPanelViewModel>().FirstOrDefault();

        context = new ToolPanelContext
        {
            ImageLayerManagerViewModel = ImageLayerManagerViewModel,
            ImageCanvasViewerViewModel = ImageCanvasViewerViewModel,
            CanvasSliderPanelViewModel = CanvasSliderPanelViewModel,
            XElementInputPanelViewModel = XElementInputPanelViewModel,
            CopyHistoryListViewModel = CopyHistoryListViewModel,
        };

        foreach (var vm in panelVms)
        {
            ToolPanelViewModelCollection.Add(vm);
        }

        App.Settings.SettingPanelViewModel = SettingPanelViewModel;
        App.Settings.ImageCanvasViewerViewModel = ImageCanvasViewerViewModel;

        SetDebugData();
    }

    public string Title
    {
        get => title;
        set => SetProperty(ref title, value);
    }

    public ImageLayerManagerViewModel ImageLayerManagerViewModel { get; private set; }

    public ImageCanvasViewerViewModel ImageCanvasViewerViewModel { get; private set; }

    public CanvasSliderPanelViewModel CanvasSliderPanelViewModel { get; private set; }

    public XElementInputPanelViewModel XElementInputPanelViewModel { get; private set; }

    public CopyHistoryListViewModel CopyHistoryListViewModel { get; private set; }

    public XmlEditorPanelViewModel XmlEditorPanelViewModel { get; private set; }

    public SettingPanelViewModel SettingPanelViewModel { get; private set; }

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

        var model = TagTemplateService.CreateModel(toType, context, SettingPanelViewModel.IsInvertY);
        var template = SettingPanelViewModel.TemplateTexts.FirstOrDefault(tpl => tpl.TemplateType == toType);
        var text = TagTemplateService.Render(template?.Text, model);

        if (text != null)
        {
            Clipboard.SetText(text);
            CopyHistoryListViewModel.CopyHistories.Add(ImageCanvasViewerViewModel.GetClone());
        }
    });

    [Conditional("DEBUG")]
    private void SetDebugData()
    {
    }
}