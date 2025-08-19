using ImageProcessor.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImageProcessor.Plugins
{
    public class GrayscaleEffect : IImageEffect
    {
        public string Name => "Grayscale";
        public string Description => "Converts an image to grayscale.";

        public Image Apply(Image image, EffectParameter parameter = null)
        {
            image.Data += "-converted-to-grayscale";
            return image;
        }
    }
}
