using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class VignetteDamageEffect : MonoBehaviour
{
    public static VignetteDamageEffect Instance;
    private Volume _volume; 
    private Vignette _vignette;

    private float maxVignette = 0.6f;
    private float minVignette = 0;
    private float nightVignette = 0.2f;

    private void Awake()
    {
        if (!Instance)
            Instance = this;
        else
            Destroy(gameObject);
        
        _volume = GetComponent<Volume>();
        if (!_volume.profile.TryGet(out _vignette))
        {
            Debug.Log("Vignette Effect not found."); 
        }

        if (_vignette != null)
            _vignette.intensity.value = minVignette;
    }

    public void DayTimeVignetteIntensity()
    {
        StopAllCoroutines();
        if(GameManager.Instance._gameState == GameState.Daypause)
            StartCoroutine(LerpVignetteIntensity(minVignette));
        if(GameManager.Instance._gameState == GameState.AttackGameplay)
            StartCoroutine(LerpVignetteIntensity(nightVignette));
    }
    
    public void ChangeVignetteIntensityByHumanHealth()
    {
        if (_vignette == null || GameManager.Instance._gameState != GameState.AttackGameplay)
            return; 
        
        StopAllCoroutines();
        float currentVignetteValue = Mathf.Clamp(_vignette.intensity.value + 0.1f, 0, maxVignette);
        StartCoroutine(LerpVignetteIntensity(currentVignetteValue));

    }

    private IEnumerator LerpVignetteIntensity(float targetIntensity)
    {
        if (_vignette == null)
            yield break;

        float startIntensity = _vignette.intensity.value; 
        float elapsedTime = 0;
        float duration = 0.4f;
        
        while (elapsedTime <= duration)
        {
            elapsedTime += Time.deltaTime;

            _vignette.intensity.value = Mathf.Lerp(startIntensity, targetIntensity, elapsedTime / duration); 
            yield return null; 
        }

        _vignette.intensity.value = targetIntensity;
    }
}
