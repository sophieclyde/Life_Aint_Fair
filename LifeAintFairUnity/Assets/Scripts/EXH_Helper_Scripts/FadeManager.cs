using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FadeManager : MonoBehaviour
{
    [SerializeField]
    List<Fade> fades = new List<Fade>();
    public List<Fade> Fades { get { return fades; } }

    [System.Serializable]
    class FadeManagerPage
    {
        public FadeManager manager;
        public Fade fade;
        public void HandlePageFadedIn()
        {
            Debug.Log(manager);
            Debug.Log(fade);
            manager.HandlePageFadedIn(fade);
        }
    }
    List<FadeManagerPage> pages = new List<FadeManagerPage>();
    List<Fade> pageHistory = new List<Fade>();

    public void ResetAllFadeValues()
    {
        foreach (var fade in fades)
        {
            if (fade.SetActiveOnSceneAwake)
            {
                fade.gameObject.SetActive(fade.GameObjectEnabledOnSceneAwake);
            }

            if (fade.SetAlphaOnSceneAwake)
            {
                // in Awake, canvasgroup may not be assigned yet due to scene update order
                var canvasGroup = fade.GetComponent<CanvasGroup>();
                canvasGroup.alpha = fade.AlphaOnSceneAwake;
                if (fade.AlphaOnSceneAwake == 1f)
                {
                    canvasGroup.interactable = fade.Interactable;
                    canvasGroup.blocksRaycasts = fade.Interactable;
                }
                else if (fade.AlphaOnSceneAwake == 0f)
                {
                    canvasGroup.interactable = false;
                    canvasGroup.blocksRaycasts = false;
                }
            }
        }
    }

    private void Awake()
    {
        foreach ( var fade in fades )
        {
            if (fade.SetActiveOnSceneAwake)
            {
                fade.gameObject.SetActive(fade.GameObjectEnabledOnSceneAwake);
            }

            if ( fade.SetAlphaOnSceneAwake)
            {
                // in Awake, canvasgroup may not be assigned yet due to scene update order
                var canvasGroup = fade.GetComponent<CanvasGroup>();
                canvasGroup.alpha = fade.AlphaOnSceneAwake;
                if ( fade.AlphaOnSceneAwake == 1f )
                {
                    canvasGroup.interactable = fade.Interactable;
                    canvasGroup.blocksRaycasts = fade.Interactable;
                }
                else if ( fade.AlphaOnSceneAwake == 0f )
                {
                    canvasGroup.interactable = false;
                    canvasGroup.blocksRaycasts = false;
                }
            }

            FadeManagerPage page = new FadeManagerPage();
            page.fade = fade;
            page.manager = this;
            fade.OnFadedIn.AddListener(page.HandlePageFadedIn);
        }
    }

    public void HandlePageFadedIn( Fade fade )
    {
        pageHistory.Add(fade);
    }

    public void HandlePageFadedOut( Fade fade )
    {
        pageHistory.Remove(fade);
    }
}
