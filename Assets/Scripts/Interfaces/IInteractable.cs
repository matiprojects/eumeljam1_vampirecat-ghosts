using UnityEngine;

public interface IInteractable
{
    Vector3 InteractionPosition { get; }
    Vector3 ResetPosition { get; }
    bool CanBeInteractedWith { get; }
    int Priority { get; }
    
    void Interact(PlayerController playerController);
}
