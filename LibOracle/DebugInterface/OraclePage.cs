using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using DevInterface;
using RWCustom;
using UnityEngine;

namespace LibOracle.DebugInterface;

class OraclePage : Page {
    public OraclePage(DevUI owner, string IDstring, DevUINode parentNode, string name) : base(owner, IDstring, parentNode, name) {
        OracleDebugInterface[] odis = Plugin.DebugInterfaces.Where(x => x.Owner.room == owner.room).ToArray();
        var fsdajjswwe = (from x in owner.room.physicalObjects select from y in x where y is OracleWrapper select (OracleWrapper)y);
        List<OracleWrapper> oracles = [];
        foreach (var asrwsar in fsdajjswwe) 
            oracles.AddRange(asrwsar);
        int configurable = oracles.Count(x => odis.Any(y => y.Owner == x));
        subNodes.Add(new DevUILabel(owner, "Oracle_Count", this, new Vector2(100f, 670f), 200f, $"In room: {oracles.Count} (configurable: {configurable})"));
        int i = 0;
        foreach (OracleDebugInterface odi in odis) {
            Panel p = new OraclePanel(odi, owner, $"OraclePanel_{i++}", this, new Vector2(200f, 600f-i*250f), new Vector2(200f, 200f), odi.WindowLabel);
            subNodes.Add(p);
            Panels.Add(p);
        }
    }
    private List<Panel> Panels = [];
}

class OraclePanel : Panel, IDevUISignals {
    public OraclePanel(OracleDebugInterface odi, DevUI owner, string IDstring, OraclePage parentNode, Vector2 pos, Vector2 size, string title) : base(owner, IDstring, parentNode, pos, size, title) {
        Interface = odi;
        fSprites.Add(new FSprite("pixel"));
        line = fSprites.Count - 1;
        //FieldInputs = new DevUINode[odi.Inputs.Count];
        Buttons = new Button[odi.Buttons.Count];
        this.size.y = 20f * /*(FieldInputs.Length + Buttons.Length)*/ (Buttons.Length + odi.Text.Length) + 10f;
        int i = 0;
        float y = 5f;
        foreach (var pair in odi.Buttons) {
            var method = pair.Value;
            var label = pair.Key;
            Button b = new Button(owner, $"Button{i}", this, new Vector2(5f, y), 190f, label);
            subNodes.Add(b);
            Buttons[i] = b;
            methods.Add(b.IDstring, method);
            y += 20;
            i++;
        }/*
        i = 0;
        foreach (var pair in odi.Inputs) {
            var field = pair.Value.field;
            var attr = pair.Value.attr;
            Vector2 p = new Vector2(5f, y);
            DevUINode node = attr switch {
                //OracleDebugInterface.IntegerControlAttribute => new IntegerControl(owner, $"{odi.WindowLabel}_IntegerControl{i}", this, p, attr.Label),
                //OracleDebugInterface.SliderAttribute => new Slider(owner, $"{odi.WindowLabel}_Slider{i}", this, p, attr.Label, false, 80f),
                OracleDebugInterface.HandleAttribute => new Handle(owner, $"{odi.WindowLabel}_Handle{i}", parentNode, pos - new Vector2(0, 40f)),
                OracleDebugInterface.BoolCyclerAttribute => new Cycler(owner, $"BoolCycler{i}", this, p, 190f, $"{attr.Label}: True", [ $"{attr.Label}: False" ]),
                _ => null
            };
            if (node == null) continue;
            subNodes.Add(node);
            FieldInputs[i] = node;
            fields.Add(node.IDstring, field);
            y += 20;
            i++;
        }*/
        Labels = new DevUILabel[odi.Text.Length];
        i = 0;
        foreach (string l in odi.Text) {
            var label = new DevUILabel(owner, $"{odi.WindowLabel}_InfoLabel{i}", this, new Vector2(5, y), 190f, l);
            Labels[i] = label;
            subNodes.Add(label);
            y += 20;
        }
    }
    //private Dictionary<string, FieldInfo> fields = [];
    //private DevUINode[] FieldInputs;
    private Dictionary<string, MethodInfo> methods = [];
    private Button[] Buttons;
    private readonly int line = 0;
    private readonly OracleDebugInterface Interface;
    private DevUILabel[] Labels;
    public override void Refresh() {
        base.Refresh();
        var oraclePos = Interface.Owner.firstChunk.pos + owner.room.game.cameras[0].pos;
        MoveSprite(line, oraclePos);
        fSprites[line].scaleY = pos.magnitude;
        fSprites[line].rotation = Custom.AimFromOneVectorToAnother(oraclePos, absPos);
        int i = 0;
        foreach (string l in Interface.Text) {
            Labels[i].Text = l;
        }
        /*foreach (var input in FieldInputs) {
            if (!fields.TryGetValue(input.IDstring, out var field)) continue;
            switch (input) {
                case Handle slider:
                    field.SetValue(Interface, slider.);
                    break;
            }
        }*/
    }
    public void Signal(DevUISignalType type, DevUINode sender, string message) {
        if (type == DevUISignalType.ButtonClick && methods.TryGetValue(sender.IDstring, out var method)) {
            method.Invoke(Interface, []);
        }
    }
}