using System;
using UnityEngine;

public class HighlightOutlines : MonoBehaviour
{
    private SpriteRenderer _spriteRenderer;

    private void Awake()
    {
        _spriteRenderer = GetComponentInChildren<SpriteRenderer>(); 
    }

    public void ActivateHighlight()
    {
        if (GetComponent<InteractableObject>()._canBeInteractedWith)
            _spriteRenderer.material.SetFloat("_OutlineHighlightThickness", GameManager.Instance.outlineThickness);
    }
    
    
    public void DectivateHighlight()
    {
        _spriteRenderer.material.SetFloat("_OutlineHighlightThickness", 0);
    }
}
