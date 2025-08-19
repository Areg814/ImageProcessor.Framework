using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace ImageProcessor.Framework
{
    public class ImageEffectManager
    {
        private readonly Dictionary<string, Type> _plugins;

        public ImageEffectManager(string pluginDirectory)
        {
            _plugins = new Dictionary<string, Type>();
            LoadPlugins(pluginDirectory);
        }

        private void LoadPlugins(string directory)
        {
            if (!Directory.Exists(directory))
            {
                Console.WriteLine("Plugin directory not found.");
                return;
            }

            var pluginFiles = Directory.GetFiles(directory, "*.dll");

            foreach (var file in pluginFiles)
            {
                try
                {
                    var assembly = Assembly.LoadFrom(file);
                    var types = assembly.GetTypes()
                        .Where(t => typeof(IImageEffect).IsAssignableFrom(t) && !t.IsInterface && !t.IsAbstract);

                    foreach (var type in types)
                    {
                        var instance = (IImageEffect)Activator.CreateInstance(type);
                        if (!_plugins.ContainsKey(instance.Name))
                        {
                            _plugins.Add(instance.Name, type);
                            Console.WriteLine($"Loaded plugin: {instance.Name}");
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Could not load plugin from {file}: {ex.Message}");
                }
            }
        }

        public IEnumerable<string> GetAvailableEffects()
        {
            return _plugins.Keys;
        }

        public Image ApplyEffects(Image image, IEnumerable<(string effectName, EffectParameter parameter)> effects)
        {
            Image currentImage = image;
            Console.WriteLine($"\nProcessing image: {image.Name}");

            foreach (var (effectName, parameter) in effects)
            {
                if (_plugins.TryGetValue(effectName, out Type pluginType))
                {
                    var plugin = (IImageEffect)Activator.CreateInstance(pluginType);
                    currentImage = plugin.Apply(currentImage, parameter);
                    Console.WriteLine($"\tApplied {effectName}. Current image data: {currentImage.Data}");
                }
                else
                {
                    Console.WriteLine($"\tEffect '{effectName}' not found.");
                }
            }
            return currentImage;
        }
    }
}
