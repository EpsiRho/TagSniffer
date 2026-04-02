using Microsoft.Extensions.DependencyInjection;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace TagWatcher.Classes
{
    public static class Storage
    {
        public static T LoadConfigFile<T>(string filename, out bool converted)
        {
            converted = false;
            string configPath = $"{Environment.CurrentDirectory}/Configs/";    
            if (!Directory.Exists(configPath))
            {
                Directory.CreateDirectory(configPath);
            }

            string txt = "";
            try
            {
                txt = File.ReadAllText($"{configPath}/{filename}.json");
            }
            catch (Exception)
            {
                return default(T);
            }

            T config = default(T);

            try
            {
                config = JsonConvert.DeserializeObject<T>(txt);
            }
            catch (Exception)
            {
                converted = true;
            }

            if (config == null)
            {
                return default(T);
            }

            return config;
        }
        public static void SaveConfigFile<T>(string filename, T config)
        {
            string configPath = $"{Environment.CurrentDirectory}/Configs/";
            if (!Directory.Exists(configPath))
            {
                Directory.CreateDirectory(configPath);
            }

            string settingstxt = JsonConvert.SerializeObject(config, Formatting.Indented);
            File.WriteAllText($"{configPath}/{filename}.json", settingstxt);
        }
        public static bool PropertiesEqual<T>(this T self, T to, params string[] ignore) where T : class
        {
            if (self != null && to != null)
            {
                Type type = typeof(T);
                List<string> ignoreList = new List<string>(ignore);
                foreach (System.Reflection.PropertyInfo pi in type.GetProperties(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance))
                {
                    if (!ignoreList.Contains(pi.Name))
                    {
                        object selfValue = type.GetProperty(pi.Name).GetValue(self, null);
                        object toValue = type.GetProperty(pi.Name).GetValue(to, null);

                        if (selfValue.GetType() == typeof(string[]) || selfValue.GetType() == typeof(List<string>))
                        {
                            var check = Enumerable.SequenceEqual((IEnumerable<string>)selfValue, (IEnumerable<string>)toValue);
                            if (check == false)
                            {
                                return false;
                            }
                            else
                            {
                                continue;
                            }
                        }

                        if (selfValue != toValue && (selfValue == null || !selfValue.Equals(toValue)))
                        {
                            return false;
                        }
                    }
                }
                return true;
            }
            return self == to;
        }
    }
}
