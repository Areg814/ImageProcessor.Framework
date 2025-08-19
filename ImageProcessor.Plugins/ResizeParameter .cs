using ImageProcessor.Framework;

namespace ImageProcessor.Plugins
{
    public class ResizeParameter : EffectParameter
    {
        public int Size { get; set; }
        public ResizeParameter(int size)
        {
            Size = size;
            Type = "numeric";
        }
    }
}
