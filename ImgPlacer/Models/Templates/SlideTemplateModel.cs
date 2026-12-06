namespace ImgPlacer.Models.Templates
{
    public class SlideTemplateModel : ITemplateModel
    {
        public int Duration { get; set; }

        public int Distance { get; set; }

        public int Degree { get; set; }

        public int RepeatCount { get; set; }

        public static SlideTemplateModel Create(TemplateSourceData sourceData)
        {
            var model = new SlideTemplateModel
            {
                Duration = (int)sourceData.Slide.Duration,
                Distance = (int)sourceData.Slide.Distance,
                Degree = (int)sourceData.Slide.Degree,
                RepeatCount = sourceData.Slide.RepeatCount,
            };

            return model;
        }
    }
}