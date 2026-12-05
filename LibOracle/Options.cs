using Menu.Remix.MixedUI;

namespace LibOracle;

public class Options : OptionInterface {
    public static Configurable<bool> DebugLogging;
    public Options() {
        DebugLogging = config.Bind("liboracle_debugLogging", false, new ConfigurableInfo("Makes the debug log much more verbose"));
    }
    public override void Initialize() {
        base.Initialize();
        OpTab tab = new OpTab(this);
        Tabs = [
            tab
        ];
        float y = 0;
        UIQueue.InitializeQueues(tab, 0f, ref y, new OpCheckBox.Queue(DebugLogging));
    }
}