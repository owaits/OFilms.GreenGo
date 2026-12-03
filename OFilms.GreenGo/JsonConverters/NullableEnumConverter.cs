using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace OFilms.GreenGo.Project.JsonConverters
{
    internal class NullableEnumConverter<TEnum> : JsonConverter<TEnum?> where TEnum : struct, Enum
    {
        public override TEnum? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {      
            switch(reader.TokenType)
            {
                case JsonTokenType.String:
                    var valueAsString = reader.GetString();

                    if(valueAsString == "--")
                        return null;

                    if (Enum.TryParse<TEnum>(valueAsString, out TEnum enumValue))
                        return enumValue;
                    break;
                case JsonTokenType.Number:
                    if (reader.TryGetInt32(out int intValue))
                        return (TEnum)Enum.ToObject(typeof(TEnum), intValue);
                    break;

            }

            throw new JsonException($"Unable to convert \"{reader.GetString()}\" to {typeof(TEnum).Name}.");
        }

        public override void Write(Utf8JsonWriter writer, TEnum? value, JsonSerializerOptions options)
        {
            if (value == null)
                writer.WriteStringValue("--");
            else
                writer.WriteNumberValue(Convert.ToInt32(value.Value));
        }
    }
}
