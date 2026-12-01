using System;
using System.Collections;
using UnityEngine;

public class UIElementAnimation : MonoBehaviour
{
    private RectTransform _rectTransform;

    private Coroutine _zoomRoutine; 
    
    private float normalSize = 1; 
    private bool isWiggling = false;
    
    private void Awake()
    {
        _rectTransform = GetComponent<RectTransform>();
    }

    public void ZoomButtonElement(float targetScale)
    {
        if(_zoomRoutine != null)
            StopCoroutine(_zoomRoutine);
        
        _zoomRoutine = StartCoroutine(ChangeSize(targetScale)); 
    }

        
    public void StartWiggle()
    {
        if (isWiggling)
            return; 
        StartCoroutine(Wiggle()); 
    }

    
    private IEnumerator ChangeSize(float targetScale)
    {
        float time = 0;
        float duration = 0.2f;

        Vector3 targetVector = new Vector3(targetScale, targetScale, 1); 
        RectTransform buttonRect = _rectTransform;
        
        while (time <= duration)
        {
            time += Time.deltaTime;
            float t = time / duration; 
            buttonRect.localScale = Vector3.Lerp(buttonRect.localScale, targetVector, t); 
            yield return null; 
        }

        buttonRect.localScale = targetVector; 
    }

    private IEnumerator Wiggle()
    {
        isWiggling = true; 
        float time = 0;
        float duration = 0.5f;
        float speed = 30f;
        float distance = 1.5f;
        Vector3 startPosition = _rectTransform.position; 
        
        while (time <= duration)
        {
            float pos = Mathf.Lerp(Mathf.Sin(time * speed) * distance, 0, time / duration);
            _rectTransform.position += new Vector3(pos, 0, 0); 
            
            time += Time.deltaTime; 
            yield return null; 
        }

        time = 0; 
        float t = 0;
        while (time <= duration)
        {
            t = time / duration; 
            _rectTransform.position = Vector3.Lerp(_rectTransform.position, startPosition, t); 
            time += Time.deltaTime; 
            yield return null; 
        }

        isWiggling = false; 
    }
}
