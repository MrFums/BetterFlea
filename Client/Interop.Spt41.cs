global using GameAction = System.Action;
global using GameStrings = string[];
global using ItemLimits = EFT.RagfairItemRestrictions[];
global using Vector3s = UnityEngine.Vector3[];

using System;
using System.Collections.Generic;
using EFT.UI;
using Newtonsoft.Json;
using UnityEngine;

namespace BetterFlea.Client;

// SPT 4.1's game is plain .NET. The same calls as Interop.Spt5.cs, so the rest is written once.
internal static class Interop
{
    public static T TryCast<T>(this object obj) where T : class => obj as T;

    public static T Cast<T>(this object obj) where T : class => (T)obj;

    public static T ReadJson<T>(string text) where T : class => JsonConvert.DeserializeObject<T>(text ?? "null");

    public static Vector3s Vectors(int count) => new Vector3[count];

    public static void OnHover(HoverTrigger hover, Action start, Action end)
    {
        hover.OnHoverStart += _ => start();
        hover.OnHoverEnd += _ => end();
    }

    public static IEnumerable<T> Items<T>(IEnumerable<T> source) => source ?? Array.Empty<T>();

    public static GameObject NewObject(string name, params Type[] components) => new GameObject(name, components);

    public static RectTransform Rect(Component component) => component == null ? null : component.transform as RectTransform;

    public static RectTransform Rect(GameObject gameObject) => gameObject == null ? null : gameObject.transform as RectTransform;
}
