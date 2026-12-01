using System;
using System.IO;
using JeanKenChan.Core.Battle;
using JeanKenChan.Core.Data;
using JeanKenChan.Core.Janken;
using JeanKenChan.Core.Progress;

namespace JeanKenChan.Prototype
{
    /// <summary>ターミナル表示の共通部分。</summary>
    public static class Ui
    {
        /// <summary>入力が尽きた（パイプ実行の終わりなど）。</summary>
        public sealed class QuitException : Exception
        {
        }

        public static string HandLabel(Hand hand)
        {
            switch (hand)
            {
                case Hand.Gu:
                    return "グー";
                case Hand.Choki:
                    return "チョキ";
                default:
                    return "パー";
            }
        }

        public static string SlotLabel(WeaponSlot slot)
        {
            switch (slot)
            {
                case WeaponSlot.Main:
                    return "メイン";
                case WeaponSlot.Sub:
                    return "サブ";
                default:
                    return "スペシャル";
            }
        }

        public static string SlotLabel(TimeSlot slot)
        {
            return slot == TimeSlot.Day ? "昼" : "夜";
        }

        /// <summary>Enter 待ち。</summary>
        public static void Pause()
        {
            Console.Write("  [Enter]");
            if (Console.ReadLine() == null)
            {
                throw new QuitException();
            }
        }

        /// <summary>1〜<paramref name="count"/> の番号を読む。q で中断。</summary>
        public static int ReadChoice(int count)
        {
            while (true)
            {
                Console.Write("> ");
                var input = Console.ReadLine();
                if (input == null)
                {
                    throw new QuitException();
                }

                input = input.Trim();
                if (input == "q" || input == "x")
                {
                    throw new QuitException();
                }

                if (int.TryParse(input, out var number) && number >= 1 && number <= count)
                {
                    return number;
                }

                Console.WriteLine("1〜" + count + " の番号を入れてください（q でやめる）。");
            }
        }

        public static void Rule(string title)
        {
            Console.WriteLine();
            Console.WriteLine("=== " + title + " ===");
        }

        public static string FindDataDirectory()
        {
            foreach (var start in new[] { Directory.GetCurrentDirectory(), AppContext.BaseDirectory })
            {
                var directory = new DirectoryInfo(start);
                while (directory != null)
                {
                    var data = Path.Combine(directory.FullName, "Assets", "StreamingAssets", "Data");
                    if (Directory.Exists(data))
                    {
                        return data;
                    }

                    directory = directory.Parent;
                }
            }

            throw new DataLoadException("Assets/StreamingAssets/Data が見つかりません。");
        }
    }
}
