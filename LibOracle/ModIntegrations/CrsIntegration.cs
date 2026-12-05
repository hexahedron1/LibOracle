
namespace LibOracle.ModIntegrations;

public class CrsIntegration {
    public static void LoadEventsFromFile(Conversation self, string fileName, Oracle.OracleID id, SlugcatStats.Name saveFile = null, bool oneRandomLine = false, int randomSeed = 0) {
        Plugin.Logger.LogInfo($"Loading conversations from file '{fileName}' for oracle {id}, save file {saveFile?.value ?? "null"}");
        CustomRegions.Collectables.CustomConvo.LoadEventsFromFile(self, fileName, id, saveFile, oneRandomLine, randomSeed);
    }
    /*
    public static bool ConversationFileExists(Conversation.IOwnAConversation owner, string fileName, SlugcatStats.Name saveFile, Oracle.OracleID id) {
        return File.Exists(CustomRegions.Collectables.CustomConvo.SearchConvoFile(owner, fileName, saveFile, out _, id));
    }*/
}