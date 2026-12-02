using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading;
using BTD_Mod_Helper.Api.Helpers;
using Il2CppAssets.Scripts.Models;
using Il2CppAssets.Scripts.Models.Towers.Mods;
using Il2CppAssets.Scripts.Simulation.Objects;
using Il2CppInterop.Runtime;
using Il2CppSystem.Collections;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json.Serialization;
using UnityEngine;
using Enumerable = Il2CppSystem.Linq.Enumerable;
using Object = Il2CppSystem.Object;
using ValueType = Il2CppSystem.ValueType;

namespace BTD_Mod_Helper.Api.Internal;

/// <summary>
/// A version of JsonConvert that uses modified settings for handling IL2Cpp types, in particular BTD6's Model types
/// </summary>
public static class Il2CppJsonConvert
{
    /// <summary>
    /// Modified settings for handling IL2Cpp types, in particular BTD6's Model types
    /// </summary>
    public static readonly JsonSerializerSettings Settings = new()
    {
        ContractResolver = new ModelContractResolver(),
        Converters =
        {
            new Il2CppConverter(), new UnityColorConverter(), new UnityVectorConverter(), new NegativeZeroConverter()
        },
        TypeNameHandling = TypeNameHandling.Objects,
        SerializationBinder = new Il2CppSerializationBinder(),
        ReferenceLoopHandling = ReferenceLoopHandling.Ignore,
        Formatting = Formatting.Indented
    };

    /// <summary>
    /// Serializer for IL2Cpp types, in particular BTD6's Model types
    /// </summary>
    public static readonly JsonSerializer Serializer = JsonSerializer.Create(Settings);

    /// <inheritdoc cref="JsonConvert.SerializeObject(object)"/>
    public static string SerializeObject(Object obj) => JsonConvert.SerializeObject(obj, Settings);

    /// <inheritdoc cref="JsonConvert.DeserializeObject(string)"/>
    public static object DeserializeObject(string value) => JsonConvert.DeserializeObject(value, Settings);

    /// <inheritdoc cref="JsonConvert.DeserializeObject{T}(string)"/>
    public static T DeserializeObject<T>(string value) => JsonConvert.DeserializeObject<T>(value, Settings);

    internal class Il2CppConverter : JsonConverter
    {
        private static readonly AsyncLocal<bool> SkipOnce = new();

        public override bool CanRead => false;

        public override bool CanConvert(Type objectType)
        {
            if (SkipOnce.Value)
            {
                SkipOnce.Value = false;
                return false;
            }

            return objectType.IsAssignableTo(typeof(Il2CppObjectBase)) &&
                   !objectType.IsAssignableTo(typeof(GameObject));
        }

        public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
        {
            if (value is not Il2CppObjectBase baseObj ||
                !baseObj.Is(out Object obj) ||
                obj.GetCSharpType() is not { } realType)
            {
                serializer.Serialize(writer, null);
                return;
            }

            if (realType.IsValueType || realType == typeof(string))
            {
                var il2cppJson = Il2CppNewtonsoft.Json.JsonConvert.SerializeObject(obj, FileIOHelper.Settings);

                using var sr = new StringReader(il2cppJson);
                using var jr = new JsonTextReader(sr);

                writer.WriteToken(jr);
            }
            else if (obj.Is(out IDictionary dictionary))
            {

                var keys = Enumerable.ToArray(Enumerable.Cast<Object>(dictionary.Keys.Cast<IEnumerable>()));

                writer.WriteStartObject();
                if (serializer.TypeNameHandling is TypeNameHandling.Objects or TypeNameHandling.All)
                {
                    writer.WritePropertyName("$type");
                    writer.WriteValue(value.GetType().AssemblyQualifiedName);
                }

                foreach (var key in keys)
                {
                    writer.WritePropertyName(key.ToString());
                    serializer.Serialize(writer, dictionary[key]);
                }

                writer.WriteEndObject();
            }
            else if (serializer.ContractResolver.ResolveContract(realType) is JsonArrayContract &&
                     obj.Is(out IEnumerable enumerable))
            {
                var array = Enumerable.ToArray(Enumerable.Cast<Object>(enumerable));

                writer.WriteStartArray();
                foreach (var o in array)
                {
                    serializer.Serialize(writer, o);
                }
                writer.WriteEndArray();
            }
            else
            {
                var newValue = typeof(Object).GetMethod(nameof(Object.Cast))!.MakeGenericMethod(realType).Invoke(value, []);

                SkipOnce.Value = true;
                serializer.Serialize(writer, newValue);
            }

        }

        public override object ReadJson(JsonReader reader, Type type, object existing, JsonSerializer serializer) => null;
    }

    internal class UnityColorConverter : JsonConverter
    {
        public override bool CanConvert(Type objectType) =>
            objectType == typeof(Color) || objectType == typeof(Color?);

        public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
        {
            if (value == null)
            {
                writer.WriteNull();
                return;
            }

            var color = (Color) value;

            writer.WriteStartObject();
            if (serializer.TypeNameHandling is TypeNameHandling.Objects or TypeNameHandling.All)
            {
                writer.WritePropertyName("$type");
                writer.WriteValue(value.GetType().AssemblyQualifiedName);
            }
            writer.WritePropertyName("r");
            writer.WriteValue(color.r);
            writer.WritePropertyName("g");
            writer.WriteValue(color.g);
            writer.WritePropertyName("b");
            writer.WriteValue(color.b);
            writer.WritePropertyName("a");
            writer.WriteValue(color.a);
            writer.WriteEndObject();
        }


        public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
        {
            if (reader.TokenType == JsonToken.Null)
                return objectType == typeof(Color?) ? null : default(Color);

            if (reader.TokenType != JsonToken.StartObject)
                throw new JsonSerializationException($"Expected StartObject for {nameof(Color)}, got {reader.TokenType}.");

            var jo = JObject.Load(reader);

            var c = new Color(jo.TryGetValue("r", out var r) ? r.Value<float>() : 0f,
                jo.TryGetValue("g", out var g) ? g.Value<float>() : 0f,
                jo.TryGetValue("b", out var b) ? b.Value<float>() : 0f,
                jo.TryGetValue("a", out var a) ? a.Value<float>() : 1f);

            return objectType == typeof(Color?) ? (Color?) c : (object) c;
        }
    }

    internal class UnityVectorConverter : JsonConverter
    {
        public override bool CanWrite => false;

        public override bool CanConvert(Type objectType)
        {
            var type = Nullable.GetUnderlyingType(objectType) ?? objectType;
            return type == typeof(Vector2) || type == typeof(Vector3) || type == typeof(Vector4);
        }

        public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
        {
            throw new NotSupportedException($"{nameof(UnityVectorConverter)} is only used for reading.");
        }

        public override object ReadJson(JsonReader reader, Type objectType, object existingValue,
            JsonSerializer serializer)
        {
            var type = Nullable.GetUnderlyingType(objectType) ?? objectType;
            var nullable = Nullable.GetUnderlyingType(objectType) != null;

            if (reader.TokenType == JsonToken.Null)
            {
                return nullable ? null : Activator.CreateInstance(type);
            }

            var token = JToken.Load(reader);
            return token switch
            {
                JArray array => ReadArray(array, type),
                JObject obj => ReadObject(obj, type),
                _ => throw new JsonSerializationException($"Unexpected token {token.Type} when parsing {type}.")
            };
        }

        private static object ReadArray(JArray array, Type type)
        {
            if (type == typeof(Vector2))
            {
                RequireCount(array, 2, type);
                return new Vector2(array[0].Value<float>(), array[1].Value<float>());
            }

            if (type == typeof(Vector3))
            {
                RequireCount(array, 3, type);
                return new Vector3(array[0].Value<float>(), array[1].Value<float>(), array[2].Value<float>());
            }

            if (type == typeof(Vector4))
            {
                RequireCount(array, 4, type);
                return new Vector4(array[0].Value<float>(), array[1].Value<float>(), array[2].Value<float>(),
                    array[3].Value<float>());
            }

            throw new JsonSerializationException($"Unsupported vector type {type}.");
        }

        private static object ReadObject(JObject obj, Type type)
        {
            if (type == typeof(Vector2))
            {
                return new Vector2(ReadFloat(obj, "x"), ReadFloat(obj, "y"));
            }

            if (type == typeof(Vector3))
            {
                return new Vector3(ReadFloat(obj, "x"), ReadFloat(obj, "y"), ReadFloat(obj, "z"));
            }

            if (type == typeof(Vector4))
            {
                return new Vector4(ReadFloat(obj, "x"), ReadFloat(obj, "y"), ReadFloat(obj, "z"),
                    ReadFloat(obj, "w"));
            }

            throw new JsonSerializationException($"Unsupported vector type {type}.");
        }

        private static void RequireCount(JArray array, int count, Type type)
        {
            if (array.Count < count)
            {
                throw new JsonSerializationException(
                    $"Expected at least {count} values when parsing {type}, got {array.Count}.");
            }
        }

        private static float ReadFloat(JObject obj, string name) =>
            obj.TryGetValue(name, out var value) ? value.Value<float>() : 0f;
    }

    internal class Il2CppSerializationBinder : DefaultSerializationBinder
    {
        public override Type BindToType(string assemblyName, string typeName)
        {
            switch (assemblyName)
            {
                case "Assembly-CSharp" when typeName.StartsWith("Assets."):
                    typeName = typeName.Replace("Assets.", "Il2CppAssets.");
                    break;
                case "Il2CppNinjaKiwi.Common":
                    assemblyName = "NinjaKiwi.Common";
                    typeName = typeName.Replace("Il2CppNinjaKiwi.Common", "NinjaKiwi.Common");
                    break;
            }

            return base.BindToType(assemblyName, typeName);
        }
    }

    internal static readonly Il2CppNewtonsoft.Json.Serialization.DefaultContractResolver Il2CppDefaultContractResolver =
        new();

    internal class Il2CppContractResolver : DefaultContractResolver
    {
        protected override IValueProvider CreateMemberValueProvider(MemberInfo member)
        {
            if (member.GetUnderlyingType().IsIl2CppNullable())
            {
                var il2cppMember = Il2CppType.From(member.DeclaringType!)
                    .GetMember(member.Name, Il2CppSystem.Reflection.BindingFlags.Instance |
                                            Il2CppSystem.Reflection.BindingFlags.Public |
                                            Il2CppSystem.Reflection.BindingFlags.NonPublic)
                    .First();

                return new Il2CppValueProvider(Il2CppDefaultContractResolver.CreateMemberValueProvider(il2cppMember));
            }

            return base.CreateMemberValueProvider(member);
        }

        protected override List<MemberInfo> GetSerializableMembers(Type objectType)
        {
            var il2cppType = Il2CppType.From(objectType, false);

            if (il2cppType == null)
            {
                return base.GetSerializableMembers(objectType);
            }

            var memberNames = il2cppType
                .GetMembers(Il2CppSystem.Reflection.BindingFlags.Instance |
                            Il2CppSystem.Reflection.BindingFlags.Public |
                            Il2CppSystem.Reflection.BindingFlags.NonPublic)
                .Select(info => info.Name)
                .ToHashSet();

            return base
                .GetSerializableMembers(objectType)
                .Where(member => memberNames.Contains(member.Name) &&
                                 !(member is PropertyInfo && member.Name.Contains('.')) &&
                                 member.GetUnderlyingType() != typeof(IntPtr) &&
                                 !member.GetUnderlyingType().ContainsType<GameObject>() &&
                                 !member.GetUnderlyingType().ContainsType<Component>() &&
                                 !member.GetUnderlyingType().ContainsType<Il2CppSystem.Delegate>())
                .ToList();
        }

        public List<MemberInfo> GetAllSerializableMembers(Type objectType) => GetSerializableMembers(objectType);
    }

    internal class NegativeZeroConverter : JsonConverter
    {
        public override bool CanRead => true;
        public override bool CanWrite => true;

        public override bool CanConvert(Type objectType) =>
            objectType == typeof(float) ||
            objectType == typeof(double) ||
            objectType == typeof(decimal) ||
            objectType == typeof(float?) ||
            objectType == typeof(double?) ||
            objectType == typeof(decimal?);

        public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
        {
            if (value == null)
            {
                writer.WriteNull();
                return;
            }

            switch (value)
            {
                case double d:
                    writer.WriteValue(d == 0.0 ? 0.0 : d);
                    break;
                case float f:
                    writer.WriteValue(f == 0f ? 0f : f);
                    break;
                case decimal m:
                    writer.WriteValue(m == 0m ? 0m : m);
                    break;
                default:
                    serializer.Serialize(writer, value);
                    break;
            }
        }

        public override object ReadJson(JsonReader reader, Type objectType, object existingValue,
            JsonSerializer serializer)
        {
            if (reader.TokenType == JsonToken.Null)
            {
                return Nullable.GetUnderlyingType(objectType) != null
                    ? null
                    : throw new JsonSerializationException($"Cannot convert null to {objectType}.");
            }

            if (reader.TokenType != JsonToken.Float && reader.TokenType != JsonToken.Integer)
                throw new JsonSerializationException($"Unexpected token {reader.TokenType} when parsing {objectType}.");

            if (objectType == typeof(double) || objectType == typeof(double?))
            {
                var d = Convert.ToDouble(reader.Value);
                return d == 0.0 ? 0.0 : d;
            }

            if (objectType == typeof(float) || objectType == typeof(float?))
            {
                var f = Convert.ToSingle(reader.Value);
                return f == 0f ? 0f : f;
            }

            if (objectType == typeof(decimal) || objectType == typeof(decimal?))
            {
                var m = Convert.ToDecimal(reader.Value);
                return m == 0m ? 0m : m;
            }

            throw new JsonSerializationException($"Unsupported type {objectType} in NegativeZeroConverter.");
        }
    }

    internal class ModelContractResolver : Il2CppContractResolver
    {
        protected virtual bool AllowedMemberType(Type type) =>
            !type.IsAssignableTo(typeof(BehaviorMutator)) &&
            !type.IsAssignableTo(typeof(Il2CppAssets.Scripts.ObjectId)) &&
            !type.ContainsType<GameObject>() &&
            !type.ContainsType<Component>() &&
            !type.ContainsType<Il2CppSystem.Delegate>() &&
            !(type.IsGenericType && type.GenericTypeArguments.Any(t => !AllowedMemberType(t)));

        protected virtual bool AllowedMember(MemberInfo member) =>
            AllowedMemberType(member.GetUnderlyingType()) &&
            member.Name != nameof(Model.childDependants) &&
            member.Name != nameof(Model.ImplementationType) &&
            member.Name != nameof(Model._name) &&
            member.Name != nameof(Model.isTower) &&
            member.Name != nameof(Model.runtimeTypeIndex) &&
            member.Name != nameof(Model._nodeNumber) &&
            member.Name != nameof(ApplyModModel.TypeInfo);

        protected override List<MemberInfo> GetSerializableMembers(Type objectType) => base
            .GetSerializableMembers(objectType)
            .Where(AllowedMember)
            .ToList();
    }

    internal class Il2CppValueProvider(Il2CppNewtonsoft.Json.Serialization.IValueProvider il2CppValueProvider)
        : IValueProvider
    {
        public void SetValue(object target, object value)
        {
            il2CppValueProvider.SetValue(target as Object, value as Object);
        }

        public object GetValue(object target)
        {
            return il2CppValueProvider.GetValue(target as Object);
        }
    }

    internal static Type GetCSharpType(this Object obj) => obj.GetIl2CppType().GetCSharpType();

    internal static Type GetCSharpType(this Il2CppSystem.Type il2cppType)
    {
        var name = il2cppType.AssemblyQualifiedName
            .Replace("Assets.Scripts", "Il2CppAssets.Scripts")
            .Replace("NinjaKiwi.", "Il2CppNinjaKiwi.");

        return Type.GetType(name);
    }

    internal static bool IsIl2CppNullable(this Type type) =>
        type.IsGenericType && type.GetGenericTypeDefinition() == typeof(Il2CppSystem.Nullable<>);

    internal static bool IsIl2CppDictionary(this Type type) =>
        type.IsGenericType && type.GetGenericTypeDefinition() == typeof(Il2CppSystem.Collections.Generic.Dictionary<,>);

    internal static bool IsIl2CppValueType(this Type type) => type.IsAssignableTo(typeof(ValueType));

    internal static bool ContainsType<T>(this Type type) =>
        type.IsAssignableTo(typeof(T)) ||
        (type.HasElementType && type.GetElementType() is { } elementType && elementType.ContainsType<T>()) ||
        (type.IsGenericType && type.GenericTypeArguments.Any(ContainsType<T>));
}
