using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class Delay : MonoBehaviour
{
    [SerializeField]
    float time = 1.0f;

    public UnityEvent OnDelay = new UnityEvent();

    Coroutine delayCoroutine = null;

    [SerializeField]
    bool triggerOnEnable = false;

    private void OnEnable()
    {
        if ( triggerOnEnable )
        {
            Trigger();
        }
    }

    public void InstantTrigger()
    {
        OnDelay.Invoke();
    }

    public void Trigger()
    {
        delayCoroutine = StartCoroutine(DelayCoroutine());
    }

    public void Cancel()
    {
        if ( delayCoroutine != null )
        {
            StopCoroutine(delayCoroutine);
        }
    }

    IEnumerator DelayCoroutine()
    {
        yield return new WaitForSeconds(time);

        OnDelay.Invoke();

        delayCoroutine = null;
    }

}
