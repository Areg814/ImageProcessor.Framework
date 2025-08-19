using ImageProcessor.Framework;
using ImageProcessor.Plugins;
using System;
using System.Collections.Generic;
using System.IO;

namespace ImageProcessor.ConsoleApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string pluginDirectory = Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "ImageProcessor.Plugins", "bin", "Debug", "net8.0");

            Console.WriteLine("Initializing Image Effect Framework...");
            var effectManager = new ImageEffectManager(pluginDirectory);

            Console.WriteLine("\nAvailable Effects:");
            foreach (var effectName in effectManager.GetAvailableEffects())
            {
                Console.WriteLine($"- {effectName}");
            }


            var image1 = new Image("Image#1", "Original-Image-Data");
            var effects1 = new List<(string, EffectParameter)>
            {
                ("Resize", new ResizeParameter(100)),
                ("Blur", new BlurParameter(2))
            };
            var processedImage1 = effectManager.ApplyEffects(image1, effects1);
            Console.WriteLine($"\nFinal state of {processedImage1.Name}: {processedImage1.Data}");

            var image2 = new Image("Image#2", "Original-Image-Data");
            var effects2 = new List<(string, EffectParameter)>
            {
                ("Resize", new ResizeParameter(100))
            };
            var processedImage2 = effectManager.ApplyEffects(image2, effects2);
            Console.WriteLine($"\nFinal state of {processedImage2.Name}: {processedImage2.Data}");

            var image3 = new Image("Image#3", "Original-Image-Data");
            var effects3 = new List<(string, EffectParameter)>
            {
                ("Resize", new ResizeParameter(150)),
                ("Blur", new BlurParameter(5)),
                ("Grayscale", null)
            };
            var processedImage3 = effectManager.ApplyEffects(image3, effects3);
            Console.WriteLine($"\nFinal state of {processedImage3.Name}: {processedImage3.Data}");

            Console.WriteLine("\nTask complete. Press any key to exit.");
            Console.ReadKey();
        }
    }
}