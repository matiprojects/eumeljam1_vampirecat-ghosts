using System.Collections;
using Unity.Cinemachine;
using UnityEngine;

public class HumanLogic : MonoBehaviour, IInteractable
{
    public int _humanHealth = 500;
    public bool isBeingGhosted = false;
    
    private bool justDrank = false;
    
    public Vector3 InteractionPosition { get { return GetComponent<InteractableObject>().InteractionPosition; } }
    public Vector3 ResetPosition { get { return GetComponent<InteractableObject>().ResetPosition; } }
    public int Priority { get { return GetComponent<InteractableObject>().Priority; } }
    public float InteractionDuration { get { return GetComponent<InteractableObject>().InteractionDuration; } }
    
    public void Dying()
    {
        Debug.Log("Game Over");
    }

    public void ChangeHealthValue(int value)
    {
        _humanHealth += value;
        if (_humanHealth <= 0)
        {
            _humanHealth = 0; 
            Dying();
        }
    }

    public void Interact(PlayerController playerController)
    {
        if(!isBeingGhosted)
            StartCoroutine(DrinkBlood(playerController));
    }
    
    public IEnumerator DrinkBlood(PlayerController playerController)
    {
        PlayerNeeds playerNeeds = playerController._playerNeeds; 
        
        StartCoroutine(playerController.MoveToPosition(ResetPosition, InteractionPosition, InteractionDuration, PlayerController.AnimationBool.drinking)); 
 
        ChangeHealthValue(playerNeeds.EatingDamage);
        playerNeeds.ChangeSatietyValue(playerNeeds.EatingDamage);
        playerNeeds.ChangeBladderValue(playerNeeds.BladderDamage);
        yield return new WaitForSeconds(InteractionDuration);

        yield return null; 
    }
}
