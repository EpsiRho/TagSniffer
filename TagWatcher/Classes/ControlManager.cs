using System;
using System.Collections.Generic;
using System.Text;

namespace TagWatcher.Classes
{
    public static class ControlManager
    {
        private static CancellationTokenSource CTS = new CancellationTokenSource();
        public static void StartControlLoop()
        {
            var token = CTS.Token;
            while (!token.IsCancellationRequested)
            {
                var key = Console.ReadKey(true);
                if (key.Key == ConsoleKey.Escape)
                {
                    BotManager.StopBotAsync();
                    DisplayManager.StopDisplayingMessages();
                    CTS.Cancel();
                    Environment.Exit(0);
                }
            }
        }
        public static void StopControlLoop()
        {
            CTS.Cancel();
        }
    }
}
