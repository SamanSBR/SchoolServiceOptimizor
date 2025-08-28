using SchoolServiceOptimizor.DomainClasses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Unicode;
using System.Threading.Tasks;

namespace SchoolServiceOptimizor.DataService
{
    public class DataService
    {
        private static readonly string _filePath = Path.Combine(
            AppDomain.CurrentDomain.BaseDirectory, "data.json");

        private static readonly JsonSerializerOptions _jsonOptions = new JsonSerializerOptions
        {
            WriteIndented = true,
            Encoder = JavaScriptEncoder.Create(UnicodeRanges.All), // For Persian characters
            Converters = { new LocationJsonConverter() } // Crucial custom converter
        };

        public static ApplicationData LoadData()
        {
            if (!File.Exists(_filePath))
            {
                // Create a default file if it doesn't exist
                var defaultData = new ApplicationData
                {
                    Drivers = new List<Driver> { new Driver { DriverId = "راننده ۱", Home = new Location(2, 3) } },
                    Schools = new List<School> { new School { SchoolId = "مدرسه الف", SchoolLocation = new Location(5, 5) } },
                    Students = new List<Student> { new Student { Id = "دانش‌آموز ۱", Home = new Location(2, 2), SchoolId = "مدرسه الف" } }
                };
                SaveData(defaultData);
                return defaultData;
            }

            try
            {
                string json = File.ReadAllText(_filePath);
                return JsonSerializer.Deserialize<ApplicationData>(json, _jsonOptions) ?? new ApplicationData();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطا در خواندن فایل اطلاعات:\n{ex.Message}", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return new ApplicationData();
            }
        }

        public static void SaveData(ApplicationData data)
        {
            try
            {
                string json = JsonSerializer.Serialize(data, _jsonOptions);
                File.WriteAllText(_filePath, json);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطا در ذخیره فایل اطلاعات:\n{ex.Message}", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    #region JSON Converter

    /// <summary>
    /// This converter tells System.Text.Json how to convert our Location struct
    /// to and from a simple JSON array like [x, y].
    /// </summary>
    public class LocationJsonConverter : JsonConverter<Location>
    {
        public override Location Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType != JsonTokenType.StartArray)
            {
                throw new JsonException("Expected an array for Location.");
            }

            reader.Read();
            double x = reader.GetDouble();
            reader.Read();
            double y = reader.GetDouble();
            reader.Read(); // EndArray

            if (reader.TokenType != JsonTokenType.EndArray)
            {
                throw new JsonException("Expected end of array for Location.");
            }

            return new Location(x, y);
        }

        public override void Write(Utf8JsonWriter writer, Location value, JsonSerializerOptions options)
        {
            writer.WriteStartArray();
            writer.WriteNumberValue(value.X);
            writer.WriteNumberValue(value.Y);
            writer.WriteEndArray();
        }
    }

    #endregion
}
