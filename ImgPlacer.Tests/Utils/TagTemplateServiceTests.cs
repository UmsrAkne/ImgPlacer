using ImgPlacer.Enums;
using ImgPlacer.Models;
using ImgPlacer.Models.Templates;
using ImgPlacer.Utils;

namespace ImgPlacer.Tests.Utils
{
    [TestFixture]
    public class TagTemplateServiceTests
    {
        [Test]
        public void Render_Basic()
        {
            var model = new TemplateModel
            {
                A = "a.png",
                B = "b.png",
                C = "c.png",
                D = "d.png",
                X = 10,
                Y = 20,
                Scale = "2.00",
            };

            var template =
                """<image a="{{ a }}" b="{{ b }}" c="{{ c }}" d="{{ d }}" x="{{ x }}" y="{{ y }}" scale="{{ scale }}">""";

            var act = TagTemplateService.Render(template, model);
            Assert.That(act,
                Is.EqualTo("""<image a="a.png" b="b.png" c="c.png" d="d.png" x="10" y="20" scale="2.00">"""));
        }

        [Test]
        public void CreateModel_Image_ReturnsTemplateModel()
        {
            var data = new TemplateSourceData
            {
                LayerFileNames = new[] { "1.png", "2.png" },
            };

            var model = TagTemplateService.CreateModel(TemplateType.Image, data);
            Assert.That(model, Is.TypeOf<TemplateModel>());
            var tm = (TemplateModel)model;
            Assert.That(tm.A, Is.EqualTo("1.png"));
            Assert.That(tm.B, Is.EqualTo("2.png"));
        }

        [Test]
        public void CreateModel_Draw_ReturnsDrawTemplateModel()
        {
            var data = new TemplateSourceData
            {
                LayerFileNames = new[] { "1.png" },
            };

            var model = TagTemplateService.CreateModel(TemplateType.Draw, data);
            Assert.That(model, Is.TypeOf<DrawTemplateModel>());
            var dm = (DrawTemplateModel)model;
            Assert.That(dm.A, Is.EqualTo("1.png"));
        }

        [Test]
        public void CreateModel_Slide_ReturnsSlideTemplateModel()
        {
            var data = new TemplateSourceData
            {
                Slide = new SlideParameters
                {
                    Duration = 500,
                    Distance = 100,
                    Degree = 90,
                    RepeatCount = 2,
                },
            };

            var model = TagTemplateService.CreateModel(TemplateType.Slide, data);
            Assert.That(model, Is.TypeOf<SlideTemplateModel>());
            var sm = (SlideTemplateModel)model;
            Assert.That(sm.Duration, Is.EqualTo(500));
            Assert.That(sm.Distance, Is.EqualTo(100));
            Assert.That(sm.Degree, Is.EqualTo(90));
            Assert.That(sm.RepeatCount, Is.EqualTo(2));
        }
    }
}