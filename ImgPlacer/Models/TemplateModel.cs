using System.Linq;
using ImgPlacer.Models.Templates;

namespace ImgPlacer.Models
{
    public class TemplateModel : ITemplateModel
    {
        public string A { get; set; }

        public string B { get; set; }

        public string C { get; set; }

        public string D { get; set; }

        public int X { get; set; }

        public int Y { get; set; }

        /// <summary>
        /// 表示仕様に従ってフォーマット済みのスケール値。
        /// 0.01 単位まで扱い、小数点以下 2 桁で固定した文字列として出力する。
        /// Scriban テンプレートへ直接渡すため double 型では保持しない。
        /// </summary>
        public string Scale { get; set; }

        public static TemplateModel Create(TemplateSourceData sourceData)
        {
            var model = new TemplateModel();
            var fileNames = sourceData.LayerFileNames;
            model.A = fileNames.ElementAtOrDefault(0);
            model.B = fileNames.ElementAtOrDefault(1);
            model.C = fileNames.ElementAtOrDefault(2);
            model.D = fileNames.ElementAtOrDefault(3);
            model.X = (int)sourceData.Canvas.CenterOffset.X;
            model.Y = (int)sourceData.Canvas.CenterOffset.Y;
            if (sourceData.Canvas.InvertY)
            {
                model.Y = -model.Y;
            }

            model.Scale = sourceData.Canvas.Zoom.ToString("0.00");

            return model;
        }
    }
}