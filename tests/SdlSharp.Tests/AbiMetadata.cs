using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text.Json;
using SdlSharp;

internal static class AbiMetadata
{
    internal static void Write(string output)
    {
        var types = typeof(Sdl).Assembly.GetTypes().Where(t => t.Namespace == "SdlSharp.Native" && (t.IsPublic || t.IsNestedPublic)).ToArray();
        var sizes = new Dictionary<string, int>();
        var offsets = new Dictionary<string, int>();
        var constants = new Dictionary<string, string>();
        var functions = new List<object>();
        foreach (var type in types)
        {
            if (type.IsValueType && type.Name.StartsWith("SDL_") && !type.Name.Contains('`'))
            {
                var fields = type.GetFields(BindingFlags.Instance | BindingFlags.Public);
                if (type.IsEnum || fields.Length > 0 || type.GetProperty("Value") != null)
                    sizes[type.Name] = (int)typeof(Unsafe).GetMethod(nameof(Unsafe.SizeOf))!.MakeGenericMethod(type).Invoke(null, null)!;
                foreach (var field in fields.Where(f => !type.IsEnum))
                {
                    // Measure managed layout, not Marshal.OffsetOf's transformed bool layout.
                    var method = new DynamicMethod("Offset", typeof(int), Type.EmptyTypes, typeof(Program).Module, true);
                    var il = method.GetILGenerator();
                    var local = il.DeclareLocal(type);
                    il.Emit(OpCodes.Ldloca, local); il.Emit(OpCodes.Ldflda, field); il.Emit(OpCodes.Conv_I);
                    il.Emit(OpCodes.Ldloca, local); il.Emit(OpCodes.Conv_I); il.Emit(OpCodes.Sub);
                    il.Emit(OpCodes.Conv_I4); il.Emit(OpCodes.Ret);
                    offsets[$"{type.Name}.{field.Name}"] = ((Func<int>)method.CreateDelegate(typeof(Func<int>)))();
                }
            }
            foreach (var field in type.GetFields(BindingFlags.Public | BindingFlags.Static).Where(f => f.IsLiteral))
            {
                if (field.Name.StartsWith("SDL_") && field.GetRawConstantValue() is { } value)
                    constants[field.Name] = Convert.ToString(value, System.Globalization.CultureInfo.InvariantCulture)!;
            }
            foreach (var property in type.GetProperties(BindingFlags.Public | BindingFlags.Static))
                if (property.Name.StartsWith("SDL_") && property.PropertyType == typeof(ReadOnlySpan<byte>))
                    constants[property.Name] = System.Text.Encoding.UTF8.GetString(property.GetMethod!.CreateDelegate<Utf8Constant>()());
            foreach (var method in type.GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static))
            {
                if (method.GetCustomAttribute<LibraryImportAttribute>() is { } import)
                    functions.Add(new { name = import.EntryPoint ?? method.Name, result = TypeName(method.ReturnType),
                        parameters = method.GetParameters().Select(p => TypeName(p.ParameterType)).ToArray() });
            }
        }
        File.WriteAllText(output, JsonSerializer.Serialize(new { sizes, offsets, constants, functions }, new JsonSerializerOptions { WriteIndented = true }));
    }

    private static string TypeName(Type type)
    {
        if (type.IsByRef || type.IsPointer || type.IsGenericType && type.GetGenericTypeDefinition() == typeof(ReadOnlySpan<>))
            return TypeName(type.GetElementType() ?? type.GetGenericArguments()[0]) + "*";
        if (type.IsFunctionPointer)
            return CallbackSignature(type.GetFunctionPointerParameterTypes(), type.GetFunctionPointerReturnType());
        if (typeof(Delegate).IsAssignableFrom(type))
        {
            var invoke = type.GetMethod("Invoke")!;
            return CallbackSignature(invoke.GetParameters().Select(p => p.ParameterType), invoke.ReturnType);
        }
        return type.Name;
    }

    private static string CallbackSignature(IEnumerable<Type> parameters, Type result) =>
        $"callback({string.Join(",", parameters.Select(TypeName))})->{TypeName(result)}";

    private delegate ReadOnlySpan<byte> Utf8Constant();
}
