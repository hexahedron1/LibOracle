using System;
using System.Collections.Generic;
using System.Reflection;
using JetBrains.Annotations;
using Menu;
using UnityEngine;

namespace LibOracle;

public abstract class OracleDebugInterface {
    public OracleDebugInterface(OracleWrapper owner, string windowLabel = null) {
        Owner = owner;
        WindowLabel = windowLabel ?? owner.GetType().Name;
        /*foreach (var field in GetType().GetFields()) {
            if (Attribute.IsDefined(field, typeof(ButtonAttribute))) {
                Plugin.Logger.LogWarning($"Cannot make a field a button ({field.DeclaringType!.Name}.{field.Name})");
            } else if (Attribute.IsDefined(field, typeof(StringInputAttribute))) {
                if (field.FieldType != typeof(string)) {
                    Plugin.Logger.LogWarning($"A string input must have a string backing field ({field.DeclaringType!.Name}.{field.Name})");
                } else {
                    var attr = field.GetCustomAttribute<StringInputAttribute>()!;
                    Inputs.Add(attr.Label, (field, attr));
                }
            } else if (Attribute.IsDefined(field, typeof(IntegerControlAttribute))) {
                if (field.FieldType != typeof(int)) {
                    Plugin.Logger.LogWarning($"An updown must have an int backing field ({field.DeclaringType!.Name}.{field.Name})");
                } else {
                    var attr = field.GetCustomAttribute<IntegerControlAttribute>()!;
                    Inputs.Add(attr.Label ?? field.Name, (field, attr));
                }
            } else if (Attribute.IsDefined(field, typeof(SliderAttribute))) {
                if (field.FieldType != typeof(int)) {
                    Plugin.Logger.LogWarning($"A slider must have an int backing field ({field.DeclaringType!.Name}.{field.Name})");
                } else {
                    var attr = field.GetCustomAttribute<SliderAttribute>()!;
                    Inputs.Add(attr.Label ?? field.Name, (field, attr));
                }
            } else if (Attribute.IsDefined(field, typeof(HandleAttribute))) {
                if (field.FieldType != typeof(Vector2)) {
                    Plugin.Logger.LogWarning($"A handle must have a Vector2 backing field ({field.DeclaringType!.Name}.{field.Name})");
                } else {
                    var attr = field.GetCustomAttribute<HandleAttribute>()!;
                    Inputs.Add(attr.Label ?? field.Name, (field, attr));
                }
            } else if (Attribute.IsDefined(field, typeof(BoolCyclerAttribute))) {
                if (field.FieldType != typeof(bool)) {
                    Plugin.Logger.LogWarning($"A boolean switcher must have a bool backing field ({field.DeclaringType!.Name}.{field.Name})");
                } else {
                    var attr = field.GetCustomAttribute<BoolCyclerAttribute>()!;
                    Inputs.Add(attr.Label ?? field.Name, (field, attr));
                }
            }
        }*/
        foreach (var method in GetType().GetMethods()) {
            if (!Attribute.IsDefined(method, typeof(ButtonAttribute))) continue;
            if (method.GetParameters().Length > 0) {
                Plugin.Logger.LogWarning($"A button method must not have any parameters ({method.DeclaringType!.Name}.{method.Name})");
                continue;
            }
            var attr = method.GetCustomAttribute<ButtonAttribute>()!;
            Buttons.Add(attr.Label ?? method.Name, method);
        }
        Plugin.DebugInterfaces.Add(this);
    }
    public OracleWrapper Owner { get; set; }
    public string WindowLabel { get; set; }
    public string[] Text { get; set; }
    [AttributeUsage(AttributeTargets.Field)]
    protected abstract class UINodeAttribute(string label = null) : Attribute {
        internal string Label = label;
    }
    [AttributeUsage(AttributeTargets.Method)]
    protected class ButtonAttribute(string label = null) : UINodeAttribute(label);
    // TODO: implement custom nodes for these
    /*public class IntegerControlAttribute(int? min = null, int? max = null, string label = null) : UINodeAttribute(label) {
        public int? Min { get; set; } = min;
        public int? Max { get; set; } = max;
    }*/

    //public class SliderAttribute(string label = null) : UINodeAttribute(label);
    /*public class HandleAttribute(string label = null) : UINodeAttribute(label);
    public class BoolCyclerAttribute(string label = null) : UINodeAttribute(label);*/
    internal Dictionary<string, MethodInfo> Buttons = [];
    //internal Dictionary<string, (FieldInfo field, UINodeAttribute attr)> Inputs = [];
}
