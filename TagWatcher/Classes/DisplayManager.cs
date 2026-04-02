using Pastel;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;
using TagWatcher.Enums;

namespace TagWatcher.Classes
{
    public static class DisplayManager
    {
        public static LockedList<(string Msg, MsgType Type)> MessageQueue = new();
        private static CancellationTokenSource CTS = new CancellationTokenSource();
        public static void DisplayMessages()
        {
            Task.Run(() =>
            {
                var token = CTS.Token;
                while (!token.IsCancellationRequested)
                {
                    if (MessageQueue.Count > 0)
                    {
                        var item = MessageQueue.FirstOrDefault(x => true);
                        MessageQueue.RemoveAt(0);
                        var prefix = GetMsgTypeString(item.Type);
                        var clr = GetMsgTypeClr(item.Type);
                        Console.WriteLine($"{prefix} {item.Msg}".Pastel(clr));
                    }
                    else
                    {
                        Thread.Sleep(16);
                    }
                }
            });
        }
        public static void StopDisplayingMessages()
        {
            CTS.Cancel();
        }
        private static string GetMsgTypeString(MsgType type)
        {
            return type switch
            {
                MsgType.Addition => "[+]",
                MsgType.Removal => "[-]",
                MsgType.Info => "[#]",
                MsgType.Error => "[!]",
                MsgType.Discord => "[D]",
                MsgType.Post => "[~]",
                _ => "[?]"
            };
        }
        private static Color GetMsgTypeClr(MsgType type)
        {
            return type switch
            {
                MsgType.Addition => Color.Green,
                MsgType.Removal => Color.Yellow,
                MsgType.Info => Color.White,
                MsgType.Error => Color.Red,
                MsgType.Discord => Color.FromArgb(88, 101, 242),
                MsgType.Post => Color.Cyan,
                _ => Color.Gray
            };
        }
    }
}
