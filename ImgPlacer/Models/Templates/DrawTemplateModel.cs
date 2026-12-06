using System.Linq;

namespace ImgPlacer.Models.Templates
{
    public class DrawTemplateModel : ITemplateModel
    {
        public string A { get; set; }

        public string B { get; set; }

        public string C { get; set; }

        public string D { get; set; }

        public static DrawTemplateModel Create(TemplateSourceData sourceData)
        {
            var model = new DrawTemplateModel();
            var fileNames = sourceData.LayerFileNames;
            model.A = fileNames.ElementAtOrDefault(0);
            model.B = fileNames.ElementAtOrDefault(1);
            model.C = fileNames.ElementAtOrDefault(2);
            model.D = fileNames.ElementAtOrDefault(3);

            return model;
        }
    }
}