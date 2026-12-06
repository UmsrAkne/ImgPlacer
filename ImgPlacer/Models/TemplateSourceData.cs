using System;
using System.Collections.Generic;

namespace ImgPlacer.Models;

public class TemplateSourceData
{
    public IReadOnlyList<string?> LayerFileNames { get; init; } = Array.Empty<string?>();

    public CanvasPlacementParameters Canvas { get; init; } = new ();

    public SlideParameters Slide { get; init; } = new ();
}