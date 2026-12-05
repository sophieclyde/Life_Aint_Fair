using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;

public class UBHover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
{

    public Outline outline;
    public Color glowColor = Color.black;

    private bool isSelected = false;
    private Color originalGlowColor;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (outline != null)
        {
            originalGlowColor = outline.effectColor;
        }
    }

    void onDisable()
    {
        deSelect();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (!isSelected)
        {
            outline.effectColor = glowColor;
        }
        //Debug.Log("Hovering");
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (!isSelected)
        {
            outline.effectColor = originalGlowColor;
        }
        //Debug.Log("Stopped Hovering");
    }

    public void OnPointerClick(PointerEventData pointerEventData)
    {
        isSelected = true;
        outline.effectColor = Color.black;
    }

    public void deSelect()
    {
        isSelected = false;
        outline.effectColor = originalGlowColor;
        Debug.Log("Deselected");
    }

    public void setGreen()
    {
        outline.effectColor = Color.green;
    }

    public void setGlowColor(Color newColor)
    {
        outline.effectColor = newColor;
    }
}
