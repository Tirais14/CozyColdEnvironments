using CCEnvs.Json;
using CCEnvs.Reflection;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json.Serialization;
using System;

#nullable enable
namespace CCEnvs.Saves.Json
{
    public class SaveEntryJsonConverter : JsonConverter<SaveEntry>
    {
        public override SaveEntry ReadJson(
            JsonReader reader,
            Type objectType,
            SaveEntry existingValue,
            bool hasExistingValue,
            JsonSerializer serializer
            )
        {
            var jObj = JObject.Load(reader);

            var instance = JsonSerializerInternalReaderHelper.CreateNewObject(objectType, jObj.CreateReader(), serializer);

            serializer.Populate(jObj.CreateReader(), instance);

            var saveEntry = (SaveEntry)instance;

            if (serializer.Context.Context is not SaveSystemStreamingContext saveSysCtx)
                return saveEntry;

            if (saveSysCtx.SaveDataVersion != saveEntry.Version)
            {
                using var versions = SaveEntryVersionHandler.GetVersionsFromPooled(saveEntry.Version);
                for (int i = 0; i < versions.Count; i++)
                {
                    var version = versions[i];
                    SaveEntryVersionHandler.TryUpgrade(saveEntry, version, out saveEntry);
                }
            }

            return saveEntry;
        }

        public override void WriteJson(
            JsonWriter writer,
            SaveEntry value,
            JsonSerializer serializer
            )
        {
            var contract = (JsonObjectContract)serializer.ContractResolver.ResolveContract(TypeofCache<SaveEntry>.Type);

            writer.WriteStartObject();
            JsonSerializerInternalWriterHelper.WriteObjectBody(writer, contract, serializer, value);
            writer.WriteEndObject();
        }
    }
}
