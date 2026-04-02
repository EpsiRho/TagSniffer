using e6API;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using TagWatcher.Models;

namespace TagWatcher.Classes
{
    public static class Sniffer
    {
        private static CancellationTokenSource CTS = new CancellationTokenSource();
        private static RequestHost host;
        public static async void WatchTags()
        {
            host = new RequestHost("TagSniffer/v1.0(by EpsilonRho)", BotManager.cfg.e621Username, BotManager.cfg.e621ApiKey);
            var ch = await host.TryAuthenticate(BotManager.cfg.e621Username, BotManager.cfg.e621ApiKey);
            if (!ch)
            {
                DisplayManager.MessageQueue.Add(("Failed to authenticate with e621 API. Please check your credentials.", Enums.MsgType.Error));
                Environment.Exit(1);
                return;
            }
            Task.Run(async () =>
            {
                var token = CTS.Token;
                while (!token.IsCancellationRequested)
                {
                    await Sniff();
                    DisplayManager.MessageQueue.Add(($"Waiting {BotManager.cfg.WaitDuration} seconds", Enums.MsgType.Info));
                    Thread.Sleep(BotManager.cfg.WaitDuration * 1000);
                }
            });
        }
        public static async void VotePost(int pId, int vote)
        {
            host.VotePost(pId, vote);
        }
        public static async void GetVoteState(int pId, int vote)
        {
            var res = await host.VotePost(pId, vote);
            res.our_score = vote;
        }
        public static async Task Sniff()
        {
            foreach (var watcher in BotManager.cfg.WatchedTags)
            {
                DisplayManager.MessageQueue.Add(($"Sniffing {watcher.WatcherName}", Enums.MsgType.Info));
                if (watcher.LastPostId == 0)
                {
                    var latest = await GetLatestPost(watcher.TagStr);

                    int newLast = latest.id;
                    watcher.LastPostId = newLast;
                    Storage.SaveConfigFile("BotConfig", BotManager.cfg);

                    BotManager.PostMessage(watcher.ServerId, watcher.ChannelId, latest, watcher.WatcherName);
                    DisplayManager.MessageQueue.Add(($"Sending first post for {watcher.WatcherName}", Enums.MsgType.Post));
                }
                else
                {
                    var posts = await GetNewPosts(watcher.TagStr, watcher.LastPostId);
                    if (posts.Count == 0)
                    {
                        DisplayManager.MessageQueue.Add(($"No new posts for {watcher.WatcherName}", Enums.MsgType.Info));
                        Thread.Sleep(500);
                        continue;
                    }
                    int newLast = posts[0].id;
                    watcher.LastPostId = newLast;
                    Storage.SaveConfigFile("BotConfig", BotManager.cfg);

                    posts.Reverse();
                    foreach (var post in posts)
                    {
                        BotManager.PostMessage(watcher.ServerId, watcher.ChannelId, post, watcher.WatcherName);
                        DisplayManager.MessageQueue.Add(($"Sending new post for {watcher.WatcherName}", Enums.MsgType.Post));
                        Thread.Sleep(1000);
                    }
                }

                Thread.Sleep(500);
            }
        }
        private static async Task<Post> GetLatestPost(string tagStr)
        {
            var posts = await host.GetPosts(tagStr, 1, 1);
            if (posts.Count == 0) 
            {
                return null;
            }
            return posts[0];
        }

        private static async Task<List<Post>> GetNewPosts(string tagStr, int lastId)
        {
            List<Post> newPosts = new List<Post>();
            int page = 1;
            while (true)
            {
                var posts = await host.GetPosts(tagStr, 75, page);

                if(posts == null || posts.Count == 0)
                {
                    return newPosts;
                }

                foreach (var post in posts)
                {
                    if(post.id > lastId)
                    {
                        newPosts.Add(post);
                    }
                    else
                    {
                        return newPosts;
                    }
                }
                page++;
                Thread.Sleep(500);
            }
        }
    }

}
