using ImageProcessor.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImageProcessor.Plugins
{
    public class BlurParameter : EffectParameter
    {
        public int Radius { get; set; }
        public BlurParameter(int radius)
        {
            Radius = radius;
            Type = "slider";
        }
    }
}
