using System;
using System.Collections.Generic;
using Injection;
using UnityEngine;
using UnityEngine.UIElements;

public static class VisualElementAudioUtility
{
    public const string kClassNameSoundOnMouseEnter = "sound-on-mouse-enter";
    public const string kClassNameSoundOnClick = "sound-on-click";

    private static Dictionary<
        VisualElement,
        EventCallback<MouseEnterEvent>
    > _onMouseEnterCallbacks = new();

    private static Dictionary<VisualElement, EventCallback<ClickEvent>> _clickEventCallbacks =
        new();

    public static void RootRegisterSoundOnMouseEnterEvent(VisualElement root)
    {
        VisualElementUtility.TraverseChildren(
            root,
            (element) =>
            {
                if (element.ClassListContains(kClassNameSoundOnMouseEnter))
                {
                    RegisterSoundOnMouseEnterEvent(element);
                }
            }
        );
    }

    public static void RootRegisterSoundOnClickEvent(VisualElement root)
    {
        VisualElementUtility.TraverseChildren(
            root,
            (element) =>
            {
                if (element.ClassListContains(kClassNameSoundOnClick))
                {
                    RegisterSoundOnClickEvent(element);
                }
            }
        );
    }

    public static void RootUnregisterSoundOnMouseEnterEvent(VisualElement root)
    {
        VisualElementUtility.TraverseChildren(root, UnregisterSoundOnMouseEnterEvent);
    }

    public static void RootUnregisterSoundOnClickEvent(VisualElement root)
    {
        VisualElementUtility.TraverseChildren(root, UnregisterSoundOnClickEvent);
    }

    public static void RegisterSoundOnMouseEnterEvent(VisualElement element)
    {
        if (_onMouseEnterCallbacks.ContainsKey(element))
        {
            return;
        }

        _onMouseEnterCallbacks.Add(element, MouseEnterEventHandler);

        element.RegisterCallback<MouseEnterEvent>(MouseEnterEventHandler);
    }

    public static void RegisterSoundOnClickEvent(VisualElement element)
    {
        if (_clickEventCallbacks.ContainsKey(element))
        {
            return;
        }

        _clickEventCallbacks.Add(element, ClickEventHandler);

        element.RegisterCallback<ClickEvent>(ClickEventHandler);
    }

    public static void UnregisterSoundOnMouseEnterEvent(VisualElement element)
    {
        if (_onMouseEnterCallbacks.ContainsKey(element))
        {
            element.UnregisterCallback(_onMouseEnterCallbacks[element]);
            var removed = _onMouseEnterCallbacks.Remove(element);
            Debug.Assert(removed);
        }
    }

    public static void UnregisterSoundOnClickEvent(VisualElement element)
    {
        if (_clickEventCallbacks.ContainsKey(element))
        {
            element.UnregisterCallback(_clickEventCallbacks[element]);
            var removed = _clickEventCallbacks.Remove(element);
            Debug.Assert(removed);
        }
    }

    private static void MouseEnterEventHandler(MouseEnterEvent evt)
    {
        var element = evt.currentTarget as VisualElement;
        HandleSoundEvent(element, kClassNameSoundOnMouseEnter);
    }

    private static void ClickEventHandler(ClickEvent evt)
    {
        var element = evt.currentTarget as VisualElement;
        HandleSoundEvent(element, kClassNameSoundOnClick);
    }

    public static void HandleSoundEvent(VisualElement element, string className)
    {
        var classList = element.GetClasses() as List<string>;

        var indexFirst = classList.IndexOf(className);

        if (indexFirst == -1)
        {
            return;
        }

        var indexSecond = indexFirst + 1;

        if (indexSecond >= classList.Count)
        {
            return;
        }

        var id = classList[indexSecond];

        var audioManager = Context.Current.Get<AudioManager>();

        audioManager.PlaySoundAudioClipById(id);
    }
}

public static class VisualElementUtility
{
    public static void TraverseChildren(VisualElement root, Action<VisualElement> callback)
    {
        var queue = new Queue<VisualElement>();

        queue.Enqueue(root);

        while (queue.Count > 0)
        {
            var element = queue.Dequeue();

            var children = element.Children() as List<VisualElement>;

            foreach (var child in children)
            {
                queue.Enqueue(child);
            }

            callback(element);
        }
    }
}

public static class PolyoshapesUI
{
    private static string[] _classNames = new string[]
    {
        "sound-on-mouse-enter",
        "ui-mouse-enter",
        "sound-on-click",
        "ui-mouse-click"
    };

    public static void RegisterSoundClassNamesForElements(params VisualElement[] elements)
    {
        for (int i = 0; i < elements.Length; i++)
        {
            RegisterSoundClassNamesForElement(elements[i]);
        }
    }

    public static void RegisterSoundClassNamesForElement(VisualElement element)
    {
        for (int i = 0; i < _classNames.Length; i++)
        {
            element.AddToClassList(_classNames[i]);
        }
    }
}
