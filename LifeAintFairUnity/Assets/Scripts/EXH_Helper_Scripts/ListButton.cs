using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

public class ListButton : MonoBehaviour
{
    [System.Serializable]
    public class ListButtonEvent : UnityEvent<string> { }

    public ListButtonEvent clickEvent = new ListButtonEvent();

    public void OnClick()
    {
        TextMeshProUGUI textMesh = GetComponentInChildren<TextMeshProUGUI>();
        clickEvent.Invoke(textMesh.text);
    }
}
