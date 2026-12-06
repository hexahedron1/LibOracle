using Menu.Remix.MixedUI;

namespace LibOracle;

public class Options : OptionInterface {
    public static Configurable<bool> DebugLogging;
    public static Configurable<bool> DebugInterface;
    public Options() {
        DebugLogging = config.Bind("liboracle_debugLogging", false, new ConfigurableInfo("Makes the debug log much more verbose"));
        DebugInterface = config.Bind("liboracle_debugInterface", false, new ConfigurableInfo("Enables the Oracles devtools page"));
    }
    public override void Initialize() {
        base.Initialize();
        OpTab tab = new OpTab(this);
        Tabs = [
            tab
        ];
        float y = 0;
        UIQueue.InitializeQueues(tab, 0f, ref y, new OpCheckBox.Queue(DebugLogging), new OpCheckBox.Queue(DebugInterface));
    }
}