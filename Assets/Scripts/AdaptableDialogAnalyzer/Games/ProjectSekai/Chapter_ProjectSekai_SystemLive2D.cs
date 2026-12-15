using System.Collections.Generic;

namespace AdaptableDialogAnalyzer.Games.ProjectSekai
{
    public class Chapter_ProjectSekai_SystemLive2D : Chapter
    {
        MasterSystemLive2D[] masterSystemLive2Ds;
        public MasterSystemLive2D[] MasterSystemLive2Ds => masterSystemLive2Ds;

        public override BasicTalkSnippet[] GetTalkSnippets()
        {
            List<BasicTalkSnippet> snippets = new();
            for (int i = 0; i < masterSystemLive2Ds.Length; i++)
            {
                MasterSystemLive2D masterSystemLive2D = masterSystemLive2Ds[i];
                BasicTalkSnippet snippet = new(i, masterSystemLive2D.characterId, masterSystemLive2D.serif);
                snippets.Add(snippet);
            }
            return snippets.ToArray();
        }

        public static Chapter Load(ProjectSekai_MasterLoader masterLoader)
        {
            Chapter_ProjectSekai_SystemLive2D chapter = new();
            chapter.masterSystemLive2Ds = masterLoader.MasterSystemLive2Ds;
            return chapter;
        }
    }
}