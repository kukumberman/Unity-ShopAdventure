using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine.UIElements;

public static class VisualElementAudioUtilityV2
{
    private static Dictionary<string, Type> _classNameToEventType =
        new()
        {
            { "sound-on-mouse-enter", typeof(MouseEnterEvent) },
            { "sound-on-click", typeof(ClickEvent) },
        };

    private static Dictionary<Type, string> _eventTypeToClassName =
        _classNameToEventType.ToDictionary(kvp => kvp.Value, kvp => kvp.Key);

    private static Type[] _eventTypes = _classNameToEventType.Values.ToArray();

    private static MethodInfo _methodInfoRegisterCallback;
    private static MethodInfo _methodInfoUnregisterCallback;

    private static Dictionary<Type, MethodInfo> _eventTypeToRegisterCallback = new();
    private static Dictionary<Type, MethodInfo> _eventTypeToUnregisterCallback = new();

    private static Dictionary<
        VisualElement,
        List<KeyValuePair<Type, EventCallback<EventBase>>>
    > _registeredCallbacksPerElement = new();

    public static void RegisterEvents(params VisualElement[] elements)
    {
        foreach (var element in elements)
        {
            RegisterEventsPerElement(element);
        }
    }

    public static void UnregisterEvents(params VisualElement[] elements)
    {
        foreach (var element in elements)
        {
            UnregisterEventsPerElement(element);
        }
    }

    public static void RegisterEventsPerElement(VisualElement element)
    {
        if (_methodInfoRegisterCallback == null)
        {
            var registerCallbackMethods = typeof(VisualElement)
                .GetMethods()
                .Where(m => m.Name == "RegisterCallback")
                .ToArray();

            _methodInfoRegisterCallback = registerCallbackMethods[0];

            foreach (var eventType in _eventTypes)
            {
                var method = _methodInfoRegisterCallback.MakeGenericMethod(eventType);
                _eventTypeToRegisterCallback[eventType] = method;
            }
        }

        if (_methodInfoUnregisterCallback == null)
        {
            var unregisterCallbackMethods = typeof(VisualElement)
                .GetMethods()
                .Where(m => m.Name == "UnregisterCallback")
                .ToArray();

            _methodInfoUnregisterCallback = unregisterCallbackMethods[0];

            foreach (var eventType in _eventTypes)
            {
                var method = _methodInfoUnregisterCallback.MakeGenericMethod(eventType);
                _eventTypeToUnregisterCallback[eventType] = method;
            }
        }

        _registeredCallbacksPerElement.Add(element, new());
        var list = _registeredCallbacksPerElement[element];

        EventCallback<EventBase> callback = BaseEventHandler;

        foreach (var eventType in _eventTypes)
        {
            if (!ShouldRegister(element, eventType))
            {
                continue;
            }

            var method = _eventTypeToRegisterCallback[eventType];
            method.Invoke(element, new object[] { callback, TrickleDown.NoTrickleDown });

            var kvp = new KeyValuePair<Type, EventCallback<EventBase>>(eventType, callback);
            list.Add(kvp);
        }
    }

    public static void UnregisterEventsPerElement(VisualElement element)
    {
        if (!_registeredCallbacksPerElement.TryGetValue(element, out var list))
        {
            return;
        }

        foreach (var kvp in list)
        {
            var method = _eventTypeToUnregisterCallback[kvp.Key];
            method.Invoke(element, new object[] { kvp.Value, TrickleDown.NoTrickleDown });
        }
    }

    private static bool ShouldRegister(VisualElement element, Type type)
    {
        if (_eventTypeToClassName.TryGetValue(type, out var className))
        {
            if (element.ClassListContains(className))
            {
                return true;
            }
        }

        return false;
    }

    private static void BaseEventHandler(EventBase baseEvt)
    {
        var eventType = baseEvt.GetType();

        if (_eventTypeToClassName.TryGetValue(eventType, out var className))
        {
            var element = baseEvt.currentTarget as VisualElement;
            VisualElementAudioUtility.HandleSoundEvent(element, className);
        }
    }
}
