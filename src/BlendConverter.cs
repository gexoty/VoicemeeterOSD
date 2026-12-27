namespace VoicemeeterOSD;
public sealed class BlendConverter:System.Text.Json.Serialization.JsonConverter<double> {
 public override bool HandleNull=>true;
 public override double Read(ref System.Text.Json.Utf8JsonReader reader,Type type,System.Text.Json.JsonSerializerOptions options){double value;if(reader.TokenType==System.Text.Json.JsonTokenType.Number&&reader.TryGetDouble(out value))return GainDisplay.ValidateBlend(value);if(reader.TokenType==System.Text.Json.JsonTokenType.String&&double.TryParse(reader.GetString(),System.Globalization.NumberStyles.Float,System.Globalization.CultureInfo.InvariantCulture,out value))return GainDisplay.ValidateBlend(value);if(reader.TokenType is System.Text.Json.JsonTokenType.StartArray or System.Text.Json.JsonTokenType.StartObject){using var ignored=System.Text.Json.JsonDocument.ParseValue(ref reader);}return .4;}
 public override void Write(System.Text.Json.Utf8JsonWriter writer,double value,System.Text.Json.JsonSerializerOptions options)=>writer.WriteNumberValue(GainDisplay.ValidateBlend(value));
}
