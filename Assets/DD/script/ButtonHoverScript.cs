using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class ButtonHoverScript : MonoBehaviour, IPointerEnterHandler, IPointerClickHandler {
    
    public void OnPointerEnter(PointerEventData eventData)
    {
        AudioScript.inst.adsSFX.clip = AudioScript.inst.buttonHoverClip;
        AudioScript.inst.adsSFX.Play();
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        AudioScript.inst.adsSFX.clip = AudioScript.inst.buttonClickClip;
        AudioScript.inst.adsSFX.Play();
    }
}
