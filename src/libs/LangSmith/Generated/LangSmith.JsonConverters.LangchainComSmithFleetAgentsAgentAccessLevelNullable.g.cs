#nullable enable

namespace LangSmith.JsonConverters
{
    /// <inheritdoc />
    public sealed class LangchainComSmithFleetAgentsAgentAccessLevelNullableJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::LangSmith.LangchainComSmithFleetAgentsAgentAccessLevel?>
    {
        /// <inheritdoc />
        public override global::LangSmith.LangchainComSmithFleetAgentsAgentAccessLevel? Read(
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
                        return global::LangSmith.LangchainComSmithFleetAgentsAgentAccessLevelExtensions.ToEnum(stringValue);
                    }

                    break;
                }
                case global::System.Text.Json.JsonTokenType.Number:
                {
                    var numValue = reader.GetInt32();
                    return (global::LangSmith.LangchainComSmithFleetAgentsAgentAccessLevel)numValue;
                }
                case global::System.Text.Json.JsonTokenType.Null:
                {
                    return default(global::LangSmith.LangchainComSmithFleetAgentsAgentAccessLevel?);
                }
                default:
                    throw new global::System.ArgumentOutOfRangeException(nameof(reader));
            }

            return default;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::LangSmith.LangchainComSmithFleetAgentsAgentAccessLevel? value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            writer = writer ?? throw new global::System.ArgumentNullException(nameof(writer));

            if (value == null)
            {
                writer.WriteNullValue();
            }
            else
            {
                writer.WriteStringValue(global::LangSmith.LangchainComSmithFleetAgentsAgentAccessLevelExtensions.ToValueString(value.Value));
            }
        }
    }
}
