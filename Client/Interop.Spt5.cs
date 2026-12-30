global using GameAction = Il2CppSystem.Action;
global using GameStrings = Il2CppInterop.Runtime.InteropTypes.Arrays.Il2CppStringArray;
global using ItemLimits = Il2CppInterop.Runtime.InteropTypes.Arrays.Il2CppReferenceArray<EFT.RagfairItemRestrictions>;
global using Vector3s = Il2CppInterop.Runtime.InteropTypes.Arrays.Il2CppStructArray<UnityEngine.Vector3>;

using System;
using System.Collections.Generic;
using System.Text.Json;
using EFT.UI;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using UnityEngine;
using UnityEngine.EventSystems;

namespace BetterFlea.Client;

// SPT 5.0 runs the game under IL2CPP. The game's collections are IL2CPP ones, which C#'s LINQ can't walk, and C#
// casts don't work on game objects (TryCast/Cast do). Interop.Spt41.cs has the same calls for SPT 4.1's plain .NET game.
internal static class Interop
{
    // Matches names in any case, as Newtonsoft does on 4.1.
    private static readonly JsonSerializerOptions Json = new() { PropertyNameCaseInsensitive = true };

    // Only reads properties, not fields.
    public static T ReadJson<T>(string text) where T : class => JsonSerializer.Deserialize<T>(text ?? "null", Json);

    // An IL2CPP array: Unity fills it in. A C# array would only have a copy filled.
    public static Vector3s Vectors(int count) => new Vector3s(count);

    // IL2CPP events are add_ methods taking IL2CPP delegates; the lambdas are converted.
    public static void OnHover(HoverTrigger hover, Action start, Action end)
    {
        hover.add_OnHoverStart((Action<PointerEventData>)(_ => start()));
        hover.add_OnHoverEnd((Action<PointerEventData>)(_ => end()));
    }

    // An IL2CPP IEnumerable as a C# one. Its generic enumerator has Current, but MoveNext sits on the non-generic one.
    public static IEnumerable<T> Items<T>(Il2CppSystem.Collections.Generic.IEnumerable<T> source) where T : Il2CppObjectBase
    {
        if (source == null)
        {
            yield break;
        }

        var enumerator = source.GetEnumerator();
        var plain = enumerator.Cast<Il2CppSystem.Collections.IEnumerator>();
        while (plain.MoveNext())
        {
            yield return enumerator.Current;
        }
    }

    // A new GameObject with these components (4.1: new GameObject(name, typeof(...), ...)).
    public static GameObject NewObject(string name, params Type[] components)
    {
        var types = new Il2CppReferenceArray<Il2CppSystem.Type>(components.Length);
        for (var i = 0; i < components.Length; i++)
        {
            types[i] = Il2CppType.From(components[i]);
        }

        return new GameObject(name, types);
    }

    public static RectTransform Rect(Component component) => component == null ? null : component.transform.TryCast<RectTransform>();

    public static RectTransform Rect(GameObject gameObject) => gameObject == null ? null : gameObject.transform.TryCast<RectTransform>();
}
