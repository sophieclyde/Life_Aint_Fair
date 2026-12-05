using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using System;
using System.Linq;
using UnityEngine.Events;

[RequireComponent(typeof(TextMeshProUGUI))]
public class TypeOutText : MonoBehaviour
{
    TextMeshProUGUI textMesh;

    [SerializeField]
    float typingTime;

    Coroutine updateTyping = null;

    public UnityEvent onTypingFinished = new UnityEvent();

    [SerializeField]
    string textToType;

    // Start is called before the first frame update
    void Start()
    {
        textMesh = GetComponent<TextMeshProUGUI>();
    }

    public void Begin()
    {
        if (updateTyping == null)
        {
            updateTyping = StartCoroutine(UpdateTyping());
        }
    }

    IEnumerator UpdateTyping()
    {
        textMesh.text = "";
        int lastCharIndex = -1;
        float startTime = Time.time;

        bool done = false;
        while ( !done )
        {
            yield return new WaitForEndOfFrame();

            float alpha = Mathf.Clamp((Time.time - startTime) / typingTime, 0.0f, 1.0f);

            int nthCharIndex = (int)Mathf.Floor(alpha * textToType.Length);

            if ( nthCharIndex > lastCharIndex )
            {
                //int numPassedLetters = nthCharIndex - lastCharIndex;
                lastCharIndex = nthCharIndex;
                int ex = 0;
                if ( textToType.Substring(0, nthCharIndex).EndsWith("\\") && nthCharIndex + ex < textToType.Length - 1 )
                {
                    ex = 1;
                }
                textMesh.text = textToType.Substring(0, nthCharIndex + ex);

                if (nthCharIndex >= textToType.Length - 1)
                {
                    textMesh.text = textToType;
                    onTypingFinished.Invoke();
                    done = true;
                }
            }
        }

        updateTyping = null;

    }
}
