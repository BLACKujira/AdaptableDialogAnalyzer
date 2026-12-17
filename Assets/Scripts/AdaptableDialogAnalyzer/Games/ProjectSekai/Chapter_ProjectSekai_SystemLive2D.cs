using System.Collections.Generic;
using System.Linq;

namespace AdaptableDialogAnalyzer.Games.ProjectSekai
{
    public class Chapter_ProjectSekai_SystemLive2D : Chapter
    {
        long publishedAt;
        public long PublishedAt => publishedAt;

        List<MasterSystemLive2D> includingSystemLive2Ds;
        public List<MasterSystemLive2D> IncludingSystemLive2Ds => includingSystemLive2Ds;

        public override BasicTalkSnippet[] GetTalkSnippets()
        {
            List<BasicTalkSnippet> snippets = new();
            for (int i = 0; i < includingSystemLive2Ds.Capacity; i++)
            {
                MasterSystemLive2D masterSystemLive2D = includingSystemLive2Ds[i];
                BasicTalkSnippet snippet = new(masterSystemLive2D.id, masterSystemLive2D.characterId, masterSystemLive2D.serif);
                snippets.Add(snippet);
            }
            return snippets.ToArray();
        }

        public static List<Chapter> Load(ProjectSekai_MasterLoader masterLoader)
        {
            // 同一角色、同一句台词会在不同季度或年度重复投放。
            // 先全局去重，并保留最早发布的一条。
            var distinctSystemLive2Ds = masterLoader.MasterSystemLive2Ds
                .GroupBy(x => new { x.characterId, x.serif })
                .Select(group => group
                    .OrderBy(x => x.publishedAt)
                    .ThenBy(x => x.id)
                    .First());

            List<Chapter> results = new();
            var groups = distinctSystemLive2Ds
                .GroupBy(x => x.publishedAt)
                .OrderBy(group => group.Key);

            foreach (var group in groups)
            {
                Chapter_ProjectSekai_SystemLive2D chapter = new();
                chapter.publishedAt = group.Key;
                chapter.includingSystemLive2Ds = group.ToList();
                results.Add(chapter);
            }

            return results;
        }
    }
}