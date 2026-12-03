using System;
using System.Collections;
using UnityEngine;

public class CatToilet : MonoBehaviour, IInteractable
{
    private bool _canBeInteractedWith = true;
    
    public Vector3 InteractionPosition { get { return GetComponent<InteractableObject>().InteractionPosition; } }
    public Vector3 ResetPosition { get { return GetComponent<InteractableObject>().ResetPosition; } }
    public int Priority { get { return GetComponent<InteractableObject>().Priority; } }
    public float InteractionDuration { get { return GetComponent<InteractableObject>().InteractionDuration; } }
    
    public bool CanBeInteractedWith { get { return _canBeInteractedWith; } }

    private void Start()
    {
        _canBeInteractedWith = GetComponent<InteractableObject>().CanBeInteractedWith(true); 
    }

    public void Interact(PlayerController playerController)
    {
        _canBeInteractedWith = false;
        StartCoroutine(UseToilet(playerController));
    }
    
    public IEnumerator UseToilet(PlayerController playerController)
    {
        PlayerNeeds playerNeeds = playerController._playerNeeds; 
        
        StartCoroutine(playerController.MoveToPosition(ResetPosition, InteractionPosition, InteractionDuration, PlayerController.AnimationBool.peeing)); 
        
        playerNeeds.ChangeBladderValue(-1000);
        yield return new WaitForSeconds(InteractionDuration);
        _canBeInteractedWith = true;
    }
    
}
