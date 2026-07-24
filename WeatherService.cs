using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Script.Serialization;

namespace HotovnistScreensaver
{
    internal sealed class WeatherService
    {
        // Боровики, Чернігівський район, Чернігівська область
        private const double Latitude = 51.29556;
        private const double Longitude = 30.73528;

        private static readonly HttpClient Client = new HttpClient
        {
            Timeout = TimeSpan.FromSeconds(12)
        };

        public async Task<string> GetWeatherAsync()
        {
            string url =
                "https://api.open-meteo.com/v1/forecast" +
                "?latitude=" + Latitude.ToString(CultureInfo.InvariantCulture) +
                "&longitude=" + Longitude.ToString(CultureInfo.InvariantCulture) +
                "&current=temperature_2m,weather_code" +
                "&timezone=auto";

            string json = await Client.GetStringAsync(url).ConfigureAwait(false);

            var serializer = new JavaScriptSerializer();
            var root = serializer.Deserialize<Dictionary<string, object>>(json);

            var current = root["current"] as Dictionary<string, object>;
            if (current == null)
                throw new InvalidOperationException("Не вдалося прочитати поточну погоду.");

            double temperature = Convert.ToDouble(current["temperature_2m"], CultureInfo.InvariantCulture);
            int code = Convert.ToInt32(current["weather_code"], CultureInfo.InvariantCulture);

            return string.Format(
                CultureInfo.GetCultureInfo("uk-UA"),
                "Боровики: {0:+0;-0;0} °C, {1}",
                temperature,
                DescribeWeather(code));
        }

        private static string DescribeWeather(int code)
        {
            switch (code)
            {
                case 0: return "ясно";
                case 1: return "переважно ясно";
                case 2: return "мінлива хмарність";
                case 3: return "хмарно";
                case 45:
                case 48: return "туман";
                case 51:
                case 53:
                case 55: return "мряка";
                case 56:
                case 57: return "крижана мряка";
                case 61:
                case 63:
                case 65: return "дощ";
                case 66:
                case 67: return "крижаний дощ";
                case 71:
                case 73:
                case 75: return "сніг";
                case 77: return "снігові зерна";
                case 80:
                case 81:
                case 82: return "злива";
                case 85:
                case 86: return "снігова злива";
                case 95: return "гроза";
                case 96:
                case 99: return "гроза з градом";
                default: return "погодні дані";
            }
        }
    }
}