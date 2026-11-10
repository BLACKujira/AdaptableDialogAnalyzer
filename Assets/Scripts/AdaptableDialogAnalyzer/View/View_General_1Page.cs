using AdaptableDialogAnalyzer.View.BanGDream;
using System.Collections;
using UnityEngine;

namespace AdaptableDialogAnalyzer.View
{
    public class View_General_1Page : MonoBehaviour
    {
        [Header("Components")]
        public MonoBehaviour page;
        public MonoBehaviour transitionIn;
        public MonoBehaviour transitionOut;
        [Header("Time")]
        public float delayBeforeFadeIn = 1f;
        public float delayAfterFadeIn = 0.5f;
        public float page1Duration = 13;

        protected virtual void Start()
        {
            (page as IInitializable)?.Initialize();
            (transitionIn as IInitializable)?.Initialize();
            (transitionOut as IInitializable)?.Initialize();
        }

        private void Update()
        {
            if (Input.GetKeyUp(KeyCode.Space))
            {
                Play();
            }
        }

        public void Play()
        {
            StartCoroutine(CoPlay());
        }

        public void StartPage()
        {
            if (page is IStartPage startPage)
            {
                startPage?.StartPage();
            }
            else
            {
                page.gameObject.SetActive(true);
            }
        }

        IEnumerator CoPlay()
        {
            yield return new WaitForSeconds(delayBeforeFadeIn);
            if (transitionIn != null)
            {
                // 根据类型判断调用不同的转场方法
                if (transitionIn is IFadeIn fadeIn)
                {
                    StartPage();
                    fadeIn.FadeIn();
                }
                else if (transitionIn is ITransition transition)
                {
                    transition.OnTransitionMiddle += StartPage;
                    transition.StartTransition();
                }
                else
                {
                    Debug.LogError("TransitionIn is not IFadeIn or ITransition");
                }
            }

            yield return new WaitForSeconds(delayAfterFadeIn);
            yield return 1;

            yield return new WaitForSeconds(page1Duration);
            if (transitionOut != null)
            {
                // 根据类型判断调用不同的转场方法
                if (transitionOut is IFadeOut fadeOut)
                {
                    fadeOut.FadeOut();
                }
                else if (transitionOut is ITransition transition)
                {
                    transition.StartTransition();
                }
                else
                {
                    Debug.LogError("TransitionOut is not IFadeOut or ITransition");
                }
            }
        }
    }
}
