using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImageProcessor.Framework
{
    public interface IImageEffect
    {
        string Name { get; }
        string Description { get; }
        Image Apply(Image image, EffectParameter parameter = null);
    }
}
