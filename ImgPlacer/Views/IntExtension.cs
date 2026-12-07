namespace ImgPlacer.Views
{
    using System;
    using System.Windows.Markup;

    [MarkupExtensionReturnType(typeof(int))]
    public class IntExtension : MarkupExtension
    {
        public IntExtension()
        {
        }

        public IntExtension(int value)
        {
            Value = value;
        }

        public int Value { get; set; }

        public override object ProvideValue(IServiceProvider serviceProvider)
        {
            return Value;
        }
    }
}