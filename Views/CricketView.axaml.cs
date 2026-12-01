using System.Linq;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;

namespace Spider.Views;

public partial class CricketView : UserControl
{
    public Canvas BodyCanvas => BodyRoot;
    public Control AntennaL => AntL;
    public Control AntennaR => AntR;

    /// <summary>6 条腿 × 4 段，顺序：L1~L3、R1~R3。</summary>
    public Line[][] Legs { get; }

    public CricketView()
    {
        InitializeComponent();
        var list = new Line[6][];
        int n = 0;
        foreach (var side in "LR")
            for (int i = 1; i <= 3; i++)
                list[n++] = "abcd".Select(c => this.FindControl<Line>($"{side}{i}{c}")!).ToArray();
        Legs = list;
    }
}
