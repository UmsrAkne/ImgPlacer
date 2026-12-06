using System.Windows;
using ImgPlacer.Models;
using ImgPlacer.Models.Templates;

namespace ImgPlacer.Tests.Models
{
    [TestFixture]
    public class TemplateModelTests
    {
        [Test]
        public void Create_TemplateModel_MapsCorrectly()
        {
            var sourceData = new TemplateSourceData
            {
                LayerFileNames = new[] { "A.png", "B.png", "C.png", "D.png" },
                Canvas = new CanvasPlacementParameters
                {
                    CenterOffset = new Point(10.5, 20.8),
                    Zoom = 2.0,
                    InvertY = true,
                },
            };

            var model = TemplateModel.Create(sourceData);

            Assert.Multiple(() =>
            {
                Assert.That(model.A, Is.EqualTo("A.png"));
                Assert.That(model.B, Is.EqualTo("B.png"));
                Assert.That(model.C, Is.EqualTo("C.png"));
                Assert.That(model.D, Is.EqualTo("D.png"));
                Assert.That(model.X, Is.EqualTo(10));
                Assert.That(model.Y, Is.EqualTo(-20));
                Assert.That(model.Scale, Is.EqualTo("2.00"));
            });
        }

        [Test]
        public void Create_TemplateModel_FewerLayers_DoesNotThrow()
        {
            var sourceData = new TemplateSourceData
            {
                LayerFileNames = new[] { "A.png" },
                Canvas = new CanvasPlacementParameters
                {
                    CenterOffset = new Point(5, 5),
                    Zoom = 1.0,
                    InvertY = false,
                },
            };

            var model = TemplateModel.Create(sourceData);

            Assert.Multiple(() =>
            {
                Assert.That(model.A, Is.EqualTo("A.png"));
                Assert.That(model.B, Is.Null);
                Assert.That(model.C, Is.Null);
                Assert.That(model.D, Is.Null);
                Assert.That(model.X, Is.EqualTo(5));
                Assert.That(model.Y, Is.EqualTo(5));
                Assert.That(model.Scale, Is.EqualTo("1.00"));
            });
        }

        [Test]
        public void Create_DrawTemplateModel_MapsCorrectly()
        {
            var sourceData = new TemplateSourceData
            {
                LayerFileNames = new[] { "A.png", "B.png" },
            };

            var model = DrawTemplateModel.Create(sourceData);

            Assert.Multiple(() =>
            {
                Assert.That(model.A, Is.EqualTo("A.png"));
                Assert.That(model.B, Is.EqualTo("B.png"));
                Assert.That(model.C, Is.Null);
                Assert.That(model.D, Is.Null);
            });
        }

        [Test]
        public void Create_SlideTemplateModel_MapsCorrectly()
        {
            var sourceData = new TemplateSourceData
            {
                Slide = new SlideParameters
                {
                    Duration = 1000.5,
                    Distance = 250.2,
                    Degree = 45.9,
                    RepeatCount = 3,
                },
            };

            var model = SlideTemplateModel.Create(sourceData);

            Assert.Multiple(() =>
            {
                Assert.That(model.Duration, Is.EqualTo(1000));
                Assert.That(model.Distance, Is.EqualTo(250));
                Assert.That(model.Degree, Is.EqualTo(45));
                Assert.That(model.RepeatCount, Is.EqualTo(3));
            });
        }
    }
}