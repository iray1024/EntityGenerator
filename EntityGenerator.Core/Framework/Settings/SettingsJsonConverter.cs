using EntityGenerator.Core.Connector.Abstractions;
using EntityGenerator.Core.Connector.Oracle;
using EntityGenerator.Core.Connector.PostgreSql;
using EntityGenerator.Core.Generator.Options;
using SqlSugar;
using Wpf.Ui.Appearance;

namespace EntityGenerator.Core.Framework.Settings;

internal class ISettingsJsonConverter : SettingsJsonConverter<ISettings>
{

}

internal class SettingsJsonConverter : SettingsJsonConverter<Impl.Settings>
{

}

internal class SettingsJsonConverter<T> : JsonConverter<T>
    where T : ISettings
{
    public override T? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType != JsonTokenType.StartObject)
        {
            throw new JsonException();
        }

        var settings = Activator.CreateInstance<T>();

        while (reader.Read())
        {
            if (reader.TokenType == JsonTokenType.EndObject)
            {
                return settings;
            }

            if (reader.TokenType == JsonTokenType.PropertyName)
            {
                var propertyName = reader.GetString();

                reader.Read();
                switch (propertyName)
                {
                    case nameof(settings.Theme):
                        settings.Theme = (ApplicationTheme)reader.GetInt32();
                        break;
                    case nameof(settings.Connections):
                        {
                            while (reader.Read() && reader.TokenType != JsonTokenType.EndArray)
                            {
                                if (reader.TokenType is JsonTokenType.StartObject)
                                {
                                    using var doc = JsonDocument.ParseValue(ref reader);

                                    if (doc.RootElement.TryGetProperty(nameof(IConnection.DbType), out var dbTypeProperty))
                                    {
                                        var dbType = dbTypeProperty.GetInt32();

                                        switch (dbType)
                                        {
                                            case (int)DbType.Oracle:
                                                var oracleConnection = JsonSerializer.Deserialize<OracleConnection>(doc.RootElement.GetRawText());
                                                if (oracleConnection is not null)
                                                {
                                                    settings.Connections.Add(oracleConnection);
                                                }

                                                break;
                                            case (int)DbType.PostgreSQL:
                                                var postgreSQLConnection = JsonSerializer.Deserialize<PostgreSqlConnection>(doc.RootElement.GetRawText());
                                                if (postgreSQLConnection is not null)
                                                {
                                                    settings.Connections.Add(postgreSQLConnection);
                                                }

                                                break;
                                            default:
                                                break;
                                        }
                                    }
                                }
                            }
                        }

                        break;
                    case nameof(settings.GenerateOptions):
                        {
                            using var doc = JsonDocument.ParseValue(ref reader);

                            var generateOptions = JsonSerializer.Deserialize<GenerateOptions>(doc.RootElement.GetRawText());

                            if (generateOptions is not null)
                            {
                                settings.GenerateOptions = generateOptions;
                            }
                        }

                        break;
                }

                ;
            }
        }

        throw new JsonException();
    }

    public override void Write(Utf8JsonWriter writer, T value, JsonSerializerOptions options)
    {
        writer.WriteStartObject();

        writer.WriteNumber(nameof(value.Theme), Convert.ToDecimal(value.Theme));

        writer.WriteStartArray(nameof(value.Connections));
        foreach (var item in value.Connections)
        {
            writer.WriteStartObject();

            if (item is OracleConnection oracle)
            {
                writer.WriteString(nameof(oracle.Id), oracle.Id);
                writer.WriteNumber(nameof(oracle.Sort), oracle.Sort);
                writer.WriteNumber(nameof(oracle.DbType), Convert.ToDecimal(oracle.DbType));
                writer.WriteString(nameof(oracle.Host), oracle.Host.ToString());
                writer.WriteNumber(nameof(oracle.Port), oracle.Port);
                writer.WriteString(nameof(oracle.Database), oracle.Database);
                writer.WriteNumber(nameof(oracle.Mode), Convert.ToDecimal(oracle.Mode));
                writer.WriteString(nameof(oracle.Username), oracle.Username);
                writer.WriteString(nameof(oracle.Password), oracle.Password);
            }

            writer.WriteEndObject();
        }

        writer.WriteEndArray();

        writer.WritePropertyName(nameof(value.GenerateOptions));
        JsonSerializer.Serialize(writer, value.GenerateOptions, options);

        writer.WriteEndObject();
    }
}