using Discord;
using Discord.WebSocket;
using e6API;
using OpenTK.Compute.OpenCL;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using System.Threading.Channels;
using TagWatcher.Enums;
using TagWatcher.Models;
using static System.Net.WebRequestMethods;

namespace TagWatcher.Classes
{
    // Bot Token: 
    public static class BotManager
    {
        public static BotConfig cfg;
        private static DiscordSocketClient _client;
        private static Task Log(LogMessage msg)
        {
            DisplayManager.MessageQueue.Add((msg.ToString(), Enums.MsgType.Discord));
            return Task.CompletedTask;
        }
        public static async void PostMessage(ulong sId, ulong cId, Post post, string WatcherName)
        {
            var channel = _client.GetChannel(cId) as IMessageChannel;

            string imgUrl = post.file.ext == "webm" ? post.preview.url : post.file.url;
            string type = post.file.ext == "webm" ? "video" : "img";

            var embed = new EmbedBuilder()
            {
                Title = $"{WatcherName}: {post.id}",
                Description = post.description.Count() > 4000 ? post.description.Substring(0,4000) : post.description,
                Author = new EmbedAuthorBuilder()
                {
                    Name = string.Join(", ", post.tags.artist)
                },
                Url = $"https://e621.net/posts/{post.id}",
                Color = Color.Blue,
                Footer = new EmbedFooterBuilder()
                {
                    Text = type
                }
            }
            .WithImageUrl(imgUrl)
            .Build();

            var msgComponents = new ComponentBuilder()
            .WithButton(" ", $"{post.id}-VoteUp", emote: new Emote(1450771839877120040, "chevronUp"), style: ButtonStyle.Secondary)
            .WithButton(" ", $"{post.id}-VoteDown", emote: new Emote(1450771860689260657, "chevronDown"), style: ButtonStyle.Secondary)
            .Build();

            await channel.SendMessageAsync(embed: embed, components: msgComponents);
        }

        public static async Task ButtonHandler(SocketMessageComponent arg)
        {
            var watch = Stopwatch.StartNew();
            // We can now check for our custom id
            string[] split = arg.Data.CustomId.Split("-");
            int id = int.Parse(split[0]);
            string command = split[1];
            switch (command)
            {
                // Since we set our buttons custom id as 'custom-id', we can check for it like this:
                case "VoteUp":

                    var msgComponents = new ComponentBuilder()
                    .WithButton(" ", $"{id}-RemoveVoteUp", emote: new Emote(1450771839877120040, "chevronUp"), style: ButtonStyle.Success)
                    .WithButton(" ", $"{id}-VoteDown", emote: new Emote(1450771860689260657, "chevronDown"), style: ButtonStyle.Secondary)
                    .Build();

                    try
                    {
                        await arg.UpdateAsync(x =>
                        {
                            x.Components = msgComponents;
                        });

                    }
                    catch (Exception)
                    {
                        Console.WriteLine($"Fucking stupid bullshit suck my fucking cock {watch.Elapsed.TotalSeconds}");
                    }
                    Sniffer.VotePost(id, 1);
                    break;
                case "RemoveVoteUp":
                    

                    var msgComponent = new ComponentBuilder()
                    .WithButton(" ", $"{id}-VoteUp", emote: new Emote(1450771839877120040, "chevronUp"), style: ButtonStyle.Secondary)
                    .WithButton(" ", $"{id}-VoteDown", emote: new Emote(1450771860689260657, "chevronDown"), style: ButtonStyle.Secondary)
                    .Build();

                    try
                    {
                        await arg.UpdateAsync(x =>
                        {
                            x.Components = msgComponent;
                        });

                    }
                    catch (Exception)
                    {
                        Console.WriteLine("Fucking stupid bullshit suck my fucking cock.");
                    }
                    Sniffer.VotePost(id, 1);
                    break;
                case "VoteDown":

                    var msgComponen = new ComponentBuilder()
                    .WithButton(" ", $"{id}-VoteUp", emote: new Emote(1450771839877120040, "chevronUp"), style: ButtonStyle.Secondary)
                    .WithButton(" ", $"{id}-RemoveVoteDown", emote: new Emote(1450771860689260657, "chevronDown"), style: ButtonStyle.Danger)
                    .Build();

                    try
                    {
                        await arg.UpdateAsync(x =>
                        {
                            x.Components = msgComponen;
                        });

                    }
                    catch (Exception)
                    {
                        Console.WriteLine("Fucking stupid bullshit suck my fucking cock.");
                    }
                    Sniffer.VotePost(id, -1);
                    break;
                case "RemoveVoteDown":

                    var msgCompone = new ComponentBuilder()
                    .WithButton(" ", $"{id}-VoteUp", emote: new Emote(1450771839877120040, "chevronUp"), style: ButtonStyle.Secondary)
                    .WithButton(" ", $"{id}-VoteDown", emote: new Emote(1450771860689260657, "chevronDown"), style: ButtonStyle.Secondary)
                    .Build();

                    try
                    {
                        await arg.UpdateAsync(x =>
                        {
                            x.Components = msgCompone;
                        });

                    }
                    catch (Exception)
                    {
                        Console.WriteLine("Fucking stupid bullshit suck my fucking cock.");
                    }
                    Sniffer.VotePost(id, -1);
                    break;
            }
        }


        private static async Task MsgRecv(SocketMessage message)
        {
            if (message.Content == "!ping")
            {
                await message.Channel.SendMessageAsync("Pong!");
            }
            else if (message.Content.ToLower().StartsWith("!help")) // !AddTag WatcherName TagString
            {
                string help = "Commands:\n" +
                              "- !AddTag\n" +
                              "  - `!AddTag WatcherName TagString`\n" +
                              "- !RemoveTag\n" +
                              "  - `!RemoveTag WatcherName`\n" +
                              "- !ListTags\n" +
                              "- !ListAllTags\n" +
                              "- !EditTag\n" +
                              "  - `!EditTag WatcherName NewTagString`\n" +
                              "- !EditPos\n" +
                              "  - `!EditPos WatcherName PostID`\n";

                await message.Channel.SendMessageAsync(help);
            }
            else if (message.Content.ToLower().StartsWith("!addtag")) // !AddTag WatcherName TagString
            {
                string[] split = message.Content.Split(" ");
                if(split.Length < 3)
                {
                    await message.Channel.SendMessageAsync("Usage: !AddTag WatcherName TagString");
                    return;
                }
                string watcherName = split[1];
                string tagString = string.Join(" ",split.Skip(2));

                if (message.Channel is SocketGuildChannel guildChannel)
                {
                    ulong guildId = guildChannel.Guild.Id;
                    Watcher w = new Watcher()
                    {
                        TagStr = tagString,
                        WatcherName = watcherName,
                        ChannelId = message.Channel.Id,
                        ServerId = guildId
                    };
                    cfg.WatchedTags.Add(w);
                    Storage.SaveConfigFile("BotConfig", cfg);
                    await message.Channel.SendMessageAsync($"Now Watching for {watcherName} tags");
                    DisplayManager.MessageQueue.Add(($"Added watcher: {watcherName}", Enums.MsgType.Addition));
                }
                else
                {
                    DisplayManager.MessageQueue.Add(("Channel is not in a guild!", Enums.MsgType.Error));
                }
            }
            else if (message.Content.ToLower().StartsWith("!removetag")) // !RemoveTag WatcherName
            {
                string[] split = message.Content.Split(" ");
                if (split.Length != 2)
                {
                    await message.Channel.SendMessageAsync("Usage: !RemoveTag WatcherName");
                    return;
                }
                string watcherName = split[1];

                var w = cfg.WatchedTags.FirstOrDefault(x=>x.WatcherName == watcherName);
                if(w == null)
                {
                    await message.Channel.SendMessageAsync($"Not found");
                    return;
                }
                cfg.WatchedTags.Remove(w);
                Storage.SaveConfigFile("BotConfig", cfg);
                await message.Channel.SendMessageAsync($"No longer watching {w.WatcherName}");
                DisplayManager.MessageQueue.Add(($"Removed watcher: {watcherName}", Enums.MsgType.Removal));
            }
            else if (message.Content.ToLower().StartsWith("!listtags"))
            {
                string tagList = "Watched Tags:\n";
                foreach (var watcher in cfg.WatchedTags.Where(x=>x.ChannelId == message.Channel.Id))
                {
                    tagList += $"- {watcher.WatcherName}: `{watcher.TagStr}` (Last Post ID: [{watcher.LastPostId}](https://e621.net/posts/{watcher.LastPostId}))\n";
                }
                await message.Channel.SendMessageAsync(tagList, flags: MessageFlags.SuppressEmbeds);
            }
            else if (message.Content.ToLower().StartsWith("!listalltags"))
            {
                string tagList = "Watched Tags:\n";
                foreach (var watcher in cfg.WatchedTags)
                {
                    tagList += $"- {watcher.WatcherName}: `{watcher.TagStr}` (Channel: https://discord.com/channels/{watcher.ServerId}/{watcher.ChannelId}, Last Post ID: [{watcher.LastPostId}](https://e621.net/posts/{watcher.LastPostId}))\n";
                }

                while (true)
                {
                    string chunk = tagList.Length > 1900 ? tagList.Substring(0, 1900) : tagList;
                    await message.Channel.SendMessageAsync(chunk, flags: MessageFlags.SuppressEmbeds);
                    if (tagList.Length <= 1900) break;
                    tagList = tagList.Substring(1900);

                }
            }
            else if (message.Content.ToLower().StartsWith("!edittag")) // !EditTag WatcherName NewTagString
            {
                string[] split = message.Content.Split(" ");
                if (split.Length < 3)
                {
                    await message.Channel.SendMessageAsync("Usage: !EditTag WatcherName NewTagString");
                    return;
                }
                string watcherName = split[1];
                string tagString = string.Join(" ", split.Skip(2));

                var w = cfg.WatchedTags.FirstOrDefault(x => x.WatcherName == watcherName);
                if (w == null)
                {
                    await message.Channel.SendMessageAsync($"Not found");
                    return;
                }
                var idx = cfg.WatchedTags.IndexOf(w);
                cfg.WatchedTags[idx].TagStr = tagString;
                Storage.SaveConfigFile("BotConfig", cfg);
                await message.Channel.SendMessageAsync($"Tags updated for {w.WatcherName}");
                DisplayManager.MessageQueue.Add(($"Edited watcher: {watcherName}", Enums.MsgType.Info));
            }
            else if (message.Content.ToLower().StartsWith("!editpos")) // !EditPos WatcherName PostID
            {
                string[] split = message.Content.Split(" ");
                if (split.Length < 3)
                {
                    await message.Channel.SendMessageAsync("Usage: !EditPos WatcherName PostID");
                    return;
                }
                string watcherName = split[1];
                int postId = int.Parse(split[2]);

                var w = cfg.WatchedTags.FirstOrDefault(x => x.WatcherName == watcherName);
                if (w == null)
                {
                    await message.Channel.SendMessageAsync($"Not found");
                    return;
                }
                var idx = cfg.WatchedTags.IndexOf(w);
                cfg.WatchedTags[idx].LastPostId = postId;
                Storage.SaveConfigFile("BotConfig", cfg);
                await message.Channel.SendMessageAsync($"Last Post ID updated for {w.WatcherName}");
                DisplayManager.MessageQueue.Add(($"Edited watcher: {watcherName}", Enums.MsgType.Info));
            }
            else if (message.Content.ToLower().StartsWith("!sniff"))
            {
                Sniffer.Sniff();
                DisplayManager.MessageQueue.Add(($"Sniffing!", Enums.MsgType.Info));
            }
            else if (message.Content.ToLower().StartsWith("!repos"))
            {
                foreach(var tag in cfg.WatchedTags)
                {
                    tag.LastPostId--;
                }
                DisplayManager.MessageQueue.Add(($"Fixing Positions", Enums.MsgType.Info));
            }
        }

        public static async Task StartBotAsync()
        {
            DiscordSocketConfig config = new DiscordSocketConfig()
            {
                GatewayIntents = GatewayIntents.AllUnprivileged | GatewayIntents.MessageContent | GatewayIntents.Guilds | GatewayIntents.GuildMessages
            };
            _client = new DiscordSocketClient(config);

            _client.Log += Log;

            _client.Ready += client_Ready;

            var token = cfg.discordBotToken;


            _client.MessageReceived += MsgRecv;
            _client.ButtonExecuted += ButtonHandler;

            await _client.LoginAsync(TokenType.Bot, token);
            await _client.StartAsync();
        }

        private static Task client_Ready()
        {
            DisplayManager.MessageQueue.Add(("Starting Sniffer", MsgType.Info));
            Sniffer.WatchTags();
            return Task.CompletedTask;
        }

        public static async Task StopBotAsync()
        {
            await _client.LogoutAsync();
            await _client.StopAsync();
        }
    }
}
