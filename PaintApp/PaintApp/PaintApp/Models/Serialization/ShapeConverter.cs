using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Rectangle = PaintApp.Models.Shapes.Rectangle;
using System;
using System.Collections.Generic;
using PaintApp.Models.Shapes;

namespace PaintApp.Serialization
{
    public class ShapeConverter : JsonConverter
    {
        private const string TypeProperty = "ShapeType";

        public override bool CanConvert(Type objectType)
        {
            return typeof(Shape).IsAssignableFrom(objectType);
        }

        private JsonSerializer GetSafeSerializer(JsonSerializer serializer)
        {
            var tempSerializer = new JsonSerializer();
            foreach (var conv in serializer.Converters)
            {
                if (!(conv is ShapeConverter))
                    tempSerializer.Converters.Add(conv);
            }

            tempSerializer.NullValueHandling = serializer.NullValueHandling;
            tempSerializer.ReferenceLoopHandling = ReferenceLoopHandling.Ignore;
            return tempSerializer;
        }


        public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
        {
            if (value == null)
            {
                writer.WriteNull();
                return;
            }

            var tempSerializer = GetSafeSerializer(serializer);

            JObject jo = JObject.FromObject(value, tempSerializer);
            jo.AddFirst(new JProperty("ShapeType", value.GetType().Name));
            jo.WriteTo(writer);
        }






        public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
        {
            JObject obj = JObject.Load(reader);

            if (!obj.TryGetValue("ShapeType", out JToken typeToken))
                throw new JsonSerializationException("Missing ShapeType discriminator.");

            string typeName = typeToken.ToString();
            Type targetType = typeName switch
            {
                nameof(Rectangle) => typeof(Rectangle),
                nameof(Circle) => typeof(Circle),
                nameof(Triangle) => typeof(Triangle),
                _ => throw new JsonSerializationException($"Unknown ShapeType: {typeName}")
            };

            var tempSerializer = GetSafeSerializer(serializer);
            return obj.ToObject(targetType, tempSerializer);
        }


    }
}
