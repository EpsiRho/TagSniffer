using Pastel;
using TagWatcher.Classes;
using TagWatcher.Enums;
using TagWatcher.Models;

Console.WriteLine("Loading config".Pastel("#ffffff"));

BotManager.cfg = Storage.LoadConfigFile<BotConfig>("BotConfig", out _);
if(BotManager.cfg == null)
{
    Console.WriteLine("No config file found, creating new one.\nPlease set api keys in BotConfig.json".Pastel("#ab332e"));
    BotManager.cfg = new BotConfig()
    {
        WaitDuration = 600,
        WatchedTags = new List<Watcher>(),
        discordBotToken = "",
        e621ApiKey = "",
        e621Username = ""
    };
    Storage.SaveConfigFile("BotConfig", BotManager.cfg);
    Environment.Exit(0);
}
if(BotManager.cfg.WaitDuration == 0)
{
    BotManager.cfg.WaitDuration = 600;
}

if(string.IsNullOrEmpty(BotManager.cfg.discordBotToken) || string.IsNullOrEmpty(BotManager.cfg.e621ApiKey) || string.IsNullOrEmpty(BotManager.cfg.e621Username))
{
    Console.WriteLine("Please set api keys in BotConfig.json".Pastel("#ab332e"));
    Environment.Exit(0);
}

DisplayManager.DisplayMessages();
DisplayManager.MessageQueue.Add(("Initializing Discord.Net", MsgType.Info));
BotManager.StartBotAsync();

ControlManager.StartControlLoop();