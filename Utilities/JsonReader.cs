using Selenium_POM_2026.Models;
using System.Text.Json;

namespace Selenium_POM_2026.Utilities
{
    public class JsonReader
    {
        public static LoginData ReadLoginData(string filepath)
        {
            string json = File.ReadAllText(filepath);
            return JsonSerializer.Deserialize<LoginData>(json)
                   ?? throw new InvalidOperationException("Deserialization returned null for LoginData.");
        }

        //using nested json 
        public static LoginTestData ReadLoginTestData(string filepath)
        {
            string json = File.ReadAllText(filepath);
            return JsonSerializer.Deserialize<LoginTestData>(json)
                   ?? throw new InvalidOperationException("Deserialization returned null for LoginTestData.");
        }

        //loop through multiple list
        public static List<LoginData> ReadLoginListData(string filepath)
        {
            string json = File.ReadAllText(filepath);

            return JsonSerializer.Deserialize<List<LoginData>>(json)
                   ?? throw new InvalidOperationException("Deserialization returned null for List<LoginData>.");
        }
    }
}
