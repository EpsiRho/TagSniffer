using System;
using System.Collections.Generic;
using System.Text;

namespace TagWatcher.Models
{
    public class BotConfig
    {
        public BotConfig() { }
        public int WaitDuration;
        public string discordBotToken;
        public string e621Username;
        public string e621ApiKey;
        public List<Watcher> WatchedTags;
    }
    public class Watcher
    {
        public string WatcherName;
        public string TagStr;
        public ulong ServerId;
        public ulong ChannelId;
        public int LastPostId;
    }
}
