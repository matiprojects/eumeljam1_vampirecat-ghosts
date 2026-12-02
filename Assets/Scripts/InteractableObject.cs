using System;
using UnityEngine;

public class InteractableObject : MonoBehaviour
{
    [SerializeField] private Transform _interactPosition; 
    [SerializeField] private Transform _resetPosition;
    public bool _canBeInteractedWith; 
    
    public Vector3 InteractionPosition
    {
        get
        {
            return _interactPosition.position; 
        }
    }
    
    public Vector3 ResetPosition
    {
        get
        {
            return _resetPosition.position; 
        }
    }

    public bool CanBeInteractedWith(bool canBeInteractedWith)
    {
        _canBeInteractedWith = canBeInteractedWith; 
        return _canBeInteractedWith; 
    }

    public int Priority
    {
        get
        {
            int priority = 0; 
            if (tag != "Enemy")
                priority = 1;
            return priority; 
        }
    }
    
    public float InteractionDuration
    {
        get
        {
            float interactionDuration = 0; 
            if (tag == "Enemy")
                interactionDuration = GlobalVariableSettings.Instance.enemyStrokingDuration; 
            else if (tag == "Human")
                interactionDuration = GlobalVariableSettings.Instance.eatingDuration; 
            else
                interactionDuration = GlobalVariableSettings.Instance.peeDuration; 
               
            return interactionDuration; 
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // change Color
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // change Color
        }
    }
}
