using Selenium_POM_2026.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;

namespace Selenium_POM_2026.Utilities
{
    public class JsonReader
    {
        public static LoginData ReadLoginData(string filepath)
        {
            string json = File.ReadAllText(filepath);
            return JsonSerializer.Deserialize<LoginData>(json);
        }

        //using nested json 
        public static LoginTestData ReadLoginTestData(string filepath)
        {
            string json = File.ReadAllText(filepath);
            return JsonSerializer.Deserialize<LoginTestData>(json);
        }

        //loop through multiple list
        public static List<LoginData> ReadLoginListData(string filepath)
        {
            string json = File.ReadAllText(filepath);

            return JsonSerializer.Deserialize<List<LoginData>>(json);
        }
    }
}
