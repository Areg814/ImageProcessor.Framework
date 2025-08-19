using ImageProcessor.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImageProcessor.Plugins
{
    public class ResizeEffect : IImageEffect
    {
        public string Name => "Resize";
        public string Description => "Resizes an image to a specified size.";

        public Image Apply(Image image, EffectParameter parameter = null)
        {
            if (parameter is ResizeParameter resizeParam)
            {
                image.Data += $"-resized-to-{resizeParam.Size}px";
            }
            return image;
        }
    }
}
