using ImageProcessor.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImageProcessor.Plugins
{
    public class BlurEffect : IImageEffect
    {
        public string Name => "Blur";
        public string Description => "Applies a blur effect to an image.";

        public Image Apply(Image image, EffectParameter parameter = null)
        {
            if (parameter is BlurParameter blurParam)
            {
                image.Data += $"-blurred-with-radius-{blurParam.Radius}px";
            }
            return image;
        }
    }
}
