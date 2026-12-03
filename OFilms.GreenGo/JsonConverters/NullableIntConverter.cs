using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace OFilms.GreenGo.Project.JsonConverters
{
    internal class NullableIntConverter : JsonConverter<int?>
    {
        public override int? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {      
            switch(reader.TokenType)
            {
                case JsonTokenType.String:
                    var valueAsString = reader.GetString();

                    if(valueAsString == "--")
                        return null;
                    break;
                case JsonTokenType.Number:
                    if (reader.TryGetInt32(out int intValue))
                        return intValue;
                    break;

            }

            throw new JsonException($"Unable to convert \"{reader.GetString()}\" to {typeof(int).Name}.");
        }

        public override void Write(Utf8JsonWriter writer, int? value, JsonSerializerOptions options)
        {
            if (value == null)
                writer.WriteStringValue("--");
            else
                writer.WriteNumberValue(value.Value);
        }
    }
}
