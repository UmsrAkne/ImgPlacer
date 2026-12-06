using System.Windows;

namespace ImgPlacer.Models;

public class CanvasPlacementParameters
{
    public Point CenterOffset { get; init; }

    public double Zoom { get; init; } = 1.0;

    public bool InvertY { get; init; }
}