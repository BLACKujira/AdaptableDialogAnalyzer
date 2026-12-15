using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;

namespace AdaptableDialogAnalyzer.Games.ProjectSekai
{
    public class Chapter_ProjectSekai_MySekaiTalk : Chapter
    {
        private static readonly Regex LabelRegex = new(@"label\(""((?:\\.|[^""\\])*)""\)");
        private static readonly Regex VoiceRegex = new(@"voice\([^)]*Characters\.(\w+)\)");
        private static readonly Regex TextRegex = new(@"text\(""((?:\\.|[^""\\])*)""\)");
        private static readonly Dictionary<string, Character> CharacterAliases = new() { { "Toya", Character.touya } };
        private static readonly string[] VirtualSingerPrefixes = { "Lon", "Mmj", "Vbs", "Wns", "Nig" };

        string[] luaLines;

        public override BasicTalkSnippet[] GetTalkSnippets()
        {
            List<BasicTalkSnippet> snippets = new();

            string currentLabel = null;
            int currentSpeakerId = 0;

            for (int i = 0; i < luaLines.Length; i++)
            {
                string line = luaLines[i];

                Match labelMatch = LabelRegex.Match(line);
                if (labelMatch.Success)
                {
                    currentLabel = labelMatch.Groups[1].Value;
                    currentSpeakerId = ConstData.NamaeToId(currentLabel);
                    continue;
                }

                Match voiceMatch = VoiceRegex.Match(line);
                if (voiceMatch.Success)
                {
                    currentSpeakerId = GetCharacterIdFromEnumName(voiceMatch.Groups[1].Value);
                    continue;
                }

                Match textMatch = TextRegex.Match(line);
                if (textMatch.Success)
                {
                    int speakerId = currentSpeakerId > 0 ? currentSpeakerId : ConstData.NamaeToId(currentLabel ?? "");
                    snippets.Add(new BasicTalkSnippet(i, speakerId, textMatch.Groups[1].Value, currentLabel));
                }
            }

            return snippets.ToArray();
        }

        public static Chapter LoadText(string filePath)
        {
            Chapter_ProjectSekai_MySekaiTalk chapter = new();
            chapter.luaLines = File.ReadAllLines(filePath);
            return chapter;
        }

        private static Character ParseCharacter(string name)
        {
            if (CharacterAliases.TryGetValue(name, out Character character))
                return character;

            // Remove Virtual Singer group prefix
            foreach (string prefix in VirtualSingerPrefixes)
            {
                if (name.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                {
                    name = name.Substring(prefix.Length);
                    break;
                }
            }

            // Parse character name
            if (Enum.TryParse(name, true, out character) && Enum.IsDefined(typeof(Character), character) && character != Character.none)
            {
                return character;
            }

            return Character.none;
        }

        public static int GetCharacterIdFromEnumName(string enumName)
        {
            Character character = ParseCharacter(enumName);
            return character == Character.none ? -1 : (int)character;
        }
    }
}