using UnityEngine;
using System.Collections;
using UnityEngine.UI;
using UnityEngine.Events;

[RequireComponent(typeof(CanvasGroup))]
public class Fade : MonoBehaviour 
{
	[System.Serializable]
	public class FadeEvent : UnityEvent { }
	//public delegate void FadeEvent();
	public FadeEvent OnFadedIn;
	public FadeEvent OnFadedOut;
	public FadeEvent OnFaded;

	CanvasGroup canvasGroup = null;	
	public CanvasGroup CanvasGroup {  get { return canvasGroup; } }

	[SerializeField]
	float fadeTime = 0.25f;
	public float FadeTime { get { return fadeTime; } }

	float goalAlpha = 0.5f;

	[SerializeField]
	bool interactable = true;
	public bool Interactable {  get { return interactable; } }

	Coroutine updateFade = null;

    [SerializeField]
    bool alwaysOnTop = false;

	[SerializeField]
	bool fadeInOnEnable = false;

    #region fade manager settings
    [Header("FadeManager settings")]
	[SerializeField]
	bool setActiveOnSceneAwake = true;
	public bool SetActiveOnSceneAwake {  get {  return setActiveOnSceneAwake; } }
	[SerializeField]
	bool gameObjectEnabledOnSceneAwake = true;
	public bool GameObjectEnabledOnSceneAwake { get { return gameObjectEnabledOnSceneAwake; } }

	[SerializeField]
	bool setAlphaOnSceneAwake = true;
	public bool SetAlphaOnSceneAwake {  get { return setAlphaOnSceneAwake; } }

    [SerializeField]
    float alphaOnSceneAwake = 0;
    public float AlphaOnSceneAwake { get { return alphaOnSceneAwake; } }
	#endregion

	public bool IsFading {  get { return updateFade != null; } }

	void Awake()
	{
		canvasGroup = GetComponent<CanvasGroup>();
	}

    private void OnEnable()
    {
        if (fadeInOnEnable)
		{
			In();
		}
    }

    public void Toggle( bool ifin )
    {
        if ( ifin )
        {
            In();
        }
        else
        {
            Out();
        }
    }

	public void In()
	{
		StopFade();
		if ( interactable )
		{
			OnFadedIn.AddListener( MakeInteractable );
		}

        if (alwaysOnTop)
        {
            for ( int c = 0; c < transform.parent.childCount; c++ )
            {
                Transform child = transform.parent.GetChild(c);
                if ( child != transform )
                {
                    child.GetComponent<Fade>().Out();
                }
            }
            transform.SetAsLastSibling();
        }

        updateFade = StartCoroutine( UpdateFade( 1.0f ) );
	}

	public void Out()
	{
		StopFade();
		if ( interactable )
		{
			canvasGroup.interactable = false;
			canvasGroup.blocksRaycasts = false;
		}
		updateFade = StartCoroutine( UpdateFade( 0.0f ) );
	}

	IEnumerator UpdateFade( float _goalAlpha )
	{
		goalAlpha = _goalAlpha;
		float startAlpha = canvasGroup.alpha;
		float startTime = Time.time;
		while ( true )
		{
			yield return new WaitForEndOfFrame();

			float alpha = Mathf.Clamp( (Time.time - startTime) / fadeTime, 0f, 1f );
			canvasGroup.alpha = Mathf.Lerp( startAlpha, goalAlpha, alpha );
			if ( alpha == 1f )
			{
				StopFade();
			}
		}
	}

	public void StopFade()
	{
		if ( updateFade != null )
		{
			StopCoroutine( updateFade );
			updateFade = null;
			if ( goalAlpha == 1f )
			{
				OnFadedIn.Invoke();
			}
			else if ( goalAlpha == 0f )
			{
				OnFadedOut.Invoke();
			}
			OnFaded.Invoke();
		}
	}

	void MakeInteractable()
	{
		OnFadedIn.RemoveListener( MakeInteractable );

		canvasGroup.interactable = true;
		canvasGroup.blocksRaycasts = true;
	}


}
