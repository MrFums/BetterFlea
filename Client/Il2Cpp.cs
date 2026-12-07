using System;
using System.Collections.Generic;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using UnityEngine;

namespace BetterFlea.Client;

// SPT 5.0 runs the game under IL2CPP. The game's collections are IL2CPP ones, which C#'s LINQ can't walk, and C#
// casts don't work on game objects (TryCast/Cast do).
internal static class Il2Cpp
{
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
