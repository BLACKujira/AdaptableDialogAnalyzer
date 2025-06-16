using AdaptableDialogAnalyzer.DataStructures;
using AdaptableDialogAnalyzer.Games.BanGDream;
using AdaptableDialogAnalyzer.Unity;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace AdaptableDialogAnalyzer.View.BanGDream
{
    public class View_BanGDream_OMCMostChapter_Item : MonoBehaviour
    {
        [Header("Components")]
        public CanvasGroup canvasGroup;
        public UIFollower uIFollower;
        public Text txtRank;
        public Text txtTitle;
        public Image imgAreaShadow;
        public IndividualColorElement iceBGColor;
        public IndividualColorElement iceTextColor;
        public Text txtCount;
        public Text txtDetail;
        [Header("Settings")]
        public IndexedColorList bgColorList;
        public IndexedColorList textColorList;
        public float areaShadowAlpha = 0.5f;
        public float fadeDuration = 0.5f;
        public Language language = Language.zhs;
        [Header("Effect")]
        public View_BanGDream_ItemEffect fadeInEffect;
        public IndexedHDRColorList hdrColorList;

        ChapterTitleGetter chapterTitleGetter;

        View_BanGDream_ItemEffect itemEffect;
        protected View_BanGDream_ItemEffect ItemEffect => itemEffect;

        public void SetData(ObjectMentionedCountMutiMatrix countMatrix, int characterId, int rank)
        {
            CharacterDefinition characterDefinition = GlobalConfig.CharacterDefinition;

            txtRank.text = rank.ToString();

            if (chapterTitleGetter == null)
            {
                txtTitle.text = $"{countMatrix.chapterInfo.chapterType}: {countMatrix.chapterInfo.chapterTitle}";
            }
            else
            {
                string chapterType = chapterTitleGetter.GetChapterType(countMatrix.chapterInfo.chapterType, language);
                string chapterTitle = chapterTitleGetter.GetChapterTitle(countMatrix.chapterInfo.chapterType, countMatrix.chapterInfo.chapterID, language);
                txtTitle.text = $"{chapterType}: {chapterTitle}";
            }

            iceBGColor.SetIndividualColor(bgColorList[characterId]);
            iceTextColor.SetIndividualColor(textColorList[characterId]);

            Color shadowColor = characterDefinition[characterId].color;
            shadowColor.a = areaShadowAlpha;
            imgAreaShadow.color = shadowColor;

            txtCount.text = GetCountText(countMatrix, characterId);
            txtDetail.text = GetDetailText(countMatrix, characterId);

            ItemEffect.materialController.HDRColor = hdrColorList[characterId];
            canvasGroup.alpha = 0;
        }

        public void Initialize(Transform effectTransform, ChapterTitleGetter chapterTitleGetter = null)
        {
            itemEffect = Instantiate(fadeInEffect, effectTransform);
            this.chapterTitleGetter = chapterTitleGetter;
            uIFollower.TargetTransform = itemEffect.transform;
        }

        public void FadeIn()
        {
            itemEffect.particle.Play();
            canvasGroup.DOFade(1, fadeDuration);
        }

        public void FadeOut()
        {
            canvasGroup.DOFade(0, fadeDuration);
        }

        string GetCountText(ObjectMentionedCountMutiMatrix countMatrix, int characterId)
        {
            switch (language)
            {
                case Language.jp: return $"{countMatrix[characterId].Count}  省略記号";
                case Language.en: return $"{countMatrix[characterId].Count}  Ellipses";
                default: return $"{countMatrix[characterId].Count}  省略号";
            }
        }

        string GetDetailText(ObjectMentionedCountMutiMatrix countMatrix, int characterId)
        {
            switch (language)
            {
                case Language.jp: return $"{countMatrix[characterId].Count} 省略記号 / {countMatrix[characterId].serifCount} 台詞   1文あたり平均 {(float)countMatrix[characterId].Count / countMatrix[characterId].serifCount:0.00} 個の省略記号";
                case Language.en: return $"{countMatrix[characterId].Count} Ellipses / {countMatrix[characterId].serifCount} Lines   Avg. {(float)countMatrix[characterId].Count / countMatrix[characterId].serifCount:0.00} Ellipses per Line";
                default: return $"{countMatrix[characterId].Count} 省略号 / {countMatrix[characterId].serifCount} 台词   平均每句台词 {(float)countMatrix[characterId].Count / countMatrix[characterId].serifCount:0.00} 个省略号";
            }
        }
    }
}
