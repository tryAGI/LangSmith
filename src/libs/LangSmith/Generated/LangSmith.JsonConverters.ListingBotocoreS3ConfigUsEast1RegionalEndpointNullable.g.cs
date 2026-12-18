#nullable enable

namespace LangSmith.JsonConverters
{
    /// <inheritdoc />
    public sealed class ListingBotocoreS3ConfigUsEast1RegionalEndpointNullableJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::LangSmith.ListingBotocoreS3ConfigUsEast1RegionalEndpoint?>
    {
        /// <inheritdoc />
        public override global::LangSmith.ListingBotocoreS3ConfigUsEast1RegionalEndpoint? Read(
            ref global::System.Text.Json.Utf8JsonReader reader,
            global::System.Type typeToConvert,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            switch (reader.TokenType)
            {
                case global::System.Text.Json.JsonTokenType.String:
                {
                    var stringValue = reader.GetString();
                    if (stringValue != null)
                    {
                        return global::LangSmith.ListingBotocoreS3ConfigUsEast1RegionalEndpointExtensions.ToEnum(stringValue);
                    }

                    break;
                }
                case global::System.Text.Json.JsonTokenType.Number:
                {
                    var numValue = reader.GetInt32();
                    return (global::LangSmith.ListingBotocoreS3ConfigUsEast1RegionalEndpoint)numValue;
                }
                case global::System.Text.Json.JsonTokenType.Null:
                {
                    return default(global::LangSmith.ListingBotocoreS3ConfigUsEast1RegionalEndpoint?);
                }
                default:
                    throw new global::System.ArgumentOutOfRangeException(nameof(reader));
            }

            return default;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::LangSmith.ListingBotocoreS3ConfigUsEast1RegionalEndpoint? value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            writer = writer ?? throw new global::System.ArgumentNullException(nameof(writer));

            if (value == null)
            {
                writer.WriteNullValue();
            }
            else
            {
                writer.WriteStringValue(global::LangSmith.ListingBotocoreS3ConfigUsEast1RegionalEndpointExtensions.ToValueString(value.Value));
            }
        }
    }
}
