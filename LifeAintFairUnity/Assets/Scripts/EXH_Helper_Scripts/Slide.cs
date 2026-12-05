using UnityEngine;
using System.Collections;
using UnityEngine.UI;
using UnityEngine.Events;
using System.Collections.Generic;

//[RequireComponent(typeof(CanvasGroup))]
public class Slide : MonoBehaviour
{
    [System.Serializable]
    public class SlideEvent : UnityEvent { }
    //public delegate void SlideEvent();
    public SlideEvent OnSlidedIn;
    public SlideEvent OnSlidedOut;
    public SlideEvent OnSlided;

    //CanvasGroup canvasGroup = null;	
    [SerializeField]
    float slideTime = 0.25f;
    float goalAlpha = 0.5f;

    //[SerializeField]
    //bool interactable = true;

    Coroutine updateSlide = null;

    [SerializeField]
    bool alwaysOnTop = false;

    //void Awake()
    //{
    //	canvasGroup = GetComponent<CanvasGroup>();
    //}

    [SerializeField]
    float slideAlpha = 0f;

    [SerializeField]
    Transform inPos;

    [SerializeField]
    Transform outPos;

    [SerializeField]
    bool smoothdamp = false;

    [SerializeField]
    Vector3 openingVelocity = Vector3.zero;

    [SerializeField]
    bool squareStep = false;

    [SerializeField]
    bool keepChildrenStill = false;

    [SerializeField]
    bool localSlide = false;

    [SerializeField]
    bool slideOnAwake = false;

    [SerializeField]
    bool slideOnEnable = false;

    private void OnEnable()
    {
        if (slideOnEnable)
        {
            In();
        }
    }
    public void Start()
    {
        if (keepChildrenStill && localSlide)
        {
            Debug.LogError("Slide component at " + name + " cannot have both keepChildrenStill and localSlide set to true!");
        }
        if (slideAlpha == 0f)
        {
            if (localSlide)
            {
                transform.localPosition = outPos.localPosition;
            }
            else
            {
                transform.position = outPos.position;
            }
        }
        else
        {
            if (localSlide)
            {
                transform.localPosition = inPos.localPosition;
            }
            else
            {
                transform.position = inPos.position;
            }
        }

        if (slideOnAwake && !slideOnEnable)
        {
            In();
        }
    }

    public bool IsIn()
    {
        UpdateSlideAlpha();
        return slideAlpha == 1.0f;
    }

    public void In()
    {
        UpdateSlideAlpha();
        if (slideAlpha == 1.0f)
            return;

        StopSlide();
        //if ( interactable )
        //{
        //	OnSlidedIn.AddListener( MakeInteractable );
        //}

        if (alwaysOnTop)
        {
            for (int c = 0; c < transform.parent.childCount; c++)
            {
                Transform child = transform.parent.GetChild(c);
                if (child != transform)
                {
                    child.GetComponent<Slide>().Out();
                }
            }
            transform.SetAsLastSibling();
        }

        updateSlide = StartCoroutine(UpdateSlide(1.0f));
    }

    public void InstantOut()
    {
        if (localSlide)
        {
            transform.localPosition = outPos.position;
            slideAlpha = 0f;
        }
        else
        {
            transform.position = outPos.position;
            slideAlpha = 0f;
        }
    }
    public void Out()
    {
        UpdateSlideAlpha();
        if (slideAlpha == 0.0f)
        {
            Debug.Log("blocked a slide out @" + name);
            return;
        }

        StopSlide();
        //if ( interactable )
        //{
        //canvasGroup.interactable = false;
        //canvasGroup.blocksRaycasts = false;
        //}
        updateSlide = StartCoroutine(UpdateSlide(0.0f));
    }

    IEnumerator UpdateSlide(float _goalAlpha)
    {
        goalAlpha = _goalAlpha;
        float startAlpha = slideAlpha;
        float startTime = Time.time;
        Vector3 fromPos;
        Vector3 toPos;

        if (startAlpha == 1f)
        {
            if (localSlide)
            {
                fromPos = inPos.localPosition;
                toPos = outPos.localPosition;
            }
            else
            {
                fromPos = inPos.position;
                toPos = outPos.position;
            }
        }
        else
        {
            if (localSlide)
            {
                fromPos = outPos.localPosition;
                toPos = inPos.localPosition;
            }
            else
            {
                fromPos = outPos.position;
                toPos = inPos.position;
            }
        }

        List<Vector3> childPos = new List<Vector3>();
        while (true)
        {
            yield return new WaitForEndOfFrame();

            if (keepChildrenStill)
            {
                childPos.Clear();
                for (int c = 0; c < transform.childCount; c++)
                {
                    childPos.Add(transform.GetChild(c).position);
                }
            }

            float alpha = Mathf.Clamp((Time.time - startTime) / slideTime, 0f, 1f);
            slideAlpha = Mathf.Lerp(startAlpha, goalAlpha, alpha);
            if (squareStep)
            {
                if (localSlide)
                {
                    transform.localPosition = expStep(fromPos, toPos, alpha);
                }
                else
                {
                    transform.position = expStep(fromPos, toPos, alpha);
                }
            }
            else if (!smoothdamp)
            {
                if (localSlide)
                {
                    transform.localPosition = new Vector3(Mathf.SmoothStep(fromPos.x, toPos.x, alpha), Mathf.SmoothStep(fromPos.y, toPos.y, alpha), Mathf.SmoothStep(fromPos.z, toPos.z, alpha));
                }
                else
                {

                    transform.position = Vector3.Lerp(fromPos, toPos, alpha);// Old version with smoothing: transform.position = new Vector3(Mathf.SmoothStep(fromPos.x, toPos.x, alpha), Mathf.SmoothStep(fromPos.y, toPos.y, alpha), Mathf.SmoothStep(fromPos.z, toPos.z, alpha));
                }
            }
            else
            {
                if (localSlide)
                {
                    transform.localPosition = Vector3.SmoothDamp(transform.position, toPos, ref openingVelocity, slideTime);
                }
                else
                {
                    transform.position = Vector3.SmoothDamp(transform.position, toPos, ref openingVelocity, slideTime);
                }
                if (alpha == 1f)
                {
                    if (localSlide)
                    {
                        transform.localPosition = toPos;
                    }
                    else
                    {
                        transform.position = toPos;
                    }
                }
            }

            if (keepChildrenStill)
            {
                for (int c = 0; c < transform.childCount; c++)
                {
                    transform.GetChild(c).position = childPos[c];
                }
            }

            if (alpha == 1f)
            {
                StopSlide();
            }
        }
    }

    public void StopSlide()
    {
        if (updateSlide != null)
        {
            StopCoroutine(updateSlide);
            updateSlide = null;
            if (goalAlpha == 1f)
            {
                OnSlidedIn.Invoke();
            }
            else if (goalAlpha == 0f)
            {
                OnSlidedOut.Invoke();
            }
            OnSlided.Invoke();
        }
    }

    void MakeInteractable()
    {
        OnSlidedIn.RemoveListener(MakeInteractable);

        //canvasGroup.interactable = true;
        //canvasGroup.blocksRaycasts = true;
    }

    Vector3 expStep(Vector3 from, Vector3 to, float alpha)
    {
        float square = Mathf.Pow(10 * (1f - alpha), 2f);
        float max = Mathf.Pow(10f, 2f);
        return Vector3.Lerp(from, to, max - (max / square));
    }

    void UpdateSlideAlpha()
    {
        if (localSlide)
        {
            if (transform.localPosition == outPos.position)
            {
                slideAlpha = 0f;
            }
            else if (transform.localPosition == inPos.position)
            {
                slideAlpha = 1f;
            }
        }
        else
        {
            if (transform.position == outPos.position)
            {
                slideAlpha = 0f;
            }
            else if (transform.position == inPos.position)
            {
                slideAlpha = 1f;
            }
        }
    }
}