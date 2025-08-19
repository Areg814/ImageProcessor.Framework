using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImageProcessor.Framework
{
    public class Image
    {
        public string Data { get; set; }
        public string Name { get; set; }

        public Image(string name, string data)
        {
            Name = name;
            Data = data;
        }
    }
}
