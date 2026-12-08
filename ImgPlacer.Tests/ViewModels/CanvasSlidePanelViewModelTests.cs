using System.Windows;
using ImgPlacer.ViewModels;

namespace ImgPlacer.Tests.ViewModels
{
    [TestFixture]
    public class CanvasSlidePanelViewModelTests
    {
        // 壁：100x100 の矩形
        private static Rect Wall => new (0, 0, 100, 100);

        [Test]
        public void Repeat_DefaultsToOne()
        {
            var vm = new CanvasSliderPanelViewModel(null!);

            Assert.That(vm.RepeatPreset, Is.EqualTo("1"));
            Assert.That(vm.RepeatCount, Is.EqualTo(1));
            Assert.That(vm.IsRepeatOne, Is.True);
            Assert.That(vm.IsRepeatCustom, Is.False);
        }

        [TestCase("0", 0)]
        [TestCase("1", 1)]
        [TestCase("∞", 999)]
        public void Repeat_PresetSetsCount(string preset, int count)
        {
            var vm = new CanvasSliderPanelViewModel(null!) { RepeatPreset = "Custom", RepeatCount = 42 };

            vm.RepeatPreset = preset;

            Assert.That(vm.RepeatCount, Is.EqualTo(count));
            Assert.That(vm.IsRepeatCustom, Is.False);
        }

        [Test]
        public void Repeat_CustomValueIsRestoredAndSelectionNotifies()
        {
            var vm = new CanvasSliderPanelViewModel(null!);
            var notifications = new List<string?>();
            vm.PropertyChanged += (_, e) => notifications.Add(e.PropertyName);
            vm.IsRepeatCustomSelected = true;
            vm.RepeatCount = 42;
            vm.IsRepeatInfinite = true;

            Assert.That(vm.RepeatCount, Is.EqualTo(999));
            Assert.That(vm.IsRepeatCustom, Is.False);
            vm.IsRepeatCustomSelected = true;

            Assert.That(vm.RepeatCount, Is.EqualTo(42));
            Assert.That(vm.IsRepeatCustom, Is.True);
            Assert.That(vm.IsRepeatInfinite, Is.False);
            Assert.That(notifications, Does.Contain(nameof(vm.RepeatPreset)));
            Assert.That(notifications, Does.Contain(nameof(vm.IsRepeatCustom)));
            Assert.That(notifications, Does.Contain(nameof(vm.IsRepeatInfinite)));
        }

        [Test]
        public void Center_Right_HitsRightWall()
        {
            // 中心から右へ
            var origin = new Point(50, 50);
            var degree = 0; // 右

            var dist = CanvasSliderPanelViewModel.CalcDistance(origin, degree, Wall);

            Assert.That(dist, Is.EqualTo(50f).Within(0.001f));
        }

        [Test]
        public void Center_Left_HitsLeftWall()
        {
            var origin = new Point(50, 50);
            var degree = 180; // 左

            var dist = CanvasSliderPanelViewModel.CalcDistance(origin, degree, Wall);

            Assert.That(dist, Is.EqualTo(50f).Within(0.001f));
        }

        [Test]
        public void Center_Up_HitsTopWall()
        {
            var origin = new Point(50, 50);
            var degree = 90; // 上（※ Y反転補正込み）

            var dist = CanvasSliderPanelViewModel.CalcDistance(origin, degree, Wall);

            Assert.That(dist, Is.EqualTo(50f).Within(0.001f));
        }

        [Test]
        public void Center_Down_HitsBottomWall()
        {
            var origin = new Point(50, 50);
            var degree = -90; // 下

            var dist = CanvasSliderPanelViewModel.CalcDistance(origin, degree, Wall);

            Assert.That(dist, Is.EqualTo(50f).Within(0.001f));
        }

        [Test]
        public void RayAwayFromWall_ReturnsZero()
        {
            // 矩形の外から、さらに外へ
            var origin = new Point(-10, 50);
            var degree = 180; // 左

            var dist = CanvasSliderPanelViewModel.CalcDistance(origin, degree, Wall);

            Assert.That(dist, Is.EqualTo(0f));
        }

        [Test]
        public void Corner_45Degree_HitsOppositeCorner()
        {
            var wall = new Rect(0, 0, 100, 100);

            var origin = new Point(0, 0);
            var degree = -45; // 右下（Y反転補正込み）

            var dist = CanvasSliderPanelViewModel.CalcDistance(origin, degree, wall);

            var expected = MathF.Sqrt(100 * 100 + 100 * 100); // 100√2

            Assert.That(dist, Is.EqualTo(expected).Within(0.001f));
        }
    }
}