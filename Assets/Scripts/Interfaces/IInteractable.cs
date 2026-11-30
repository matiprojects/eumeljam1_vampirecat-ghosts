using UnityEngine;

public interface IInteractable
{
    Vector3 InteractionPosition { get; }
    Vector3 ResetPosition { get; }
    
    int Priority { get; }
    
    void Interact(PlayerController playerController);
}
