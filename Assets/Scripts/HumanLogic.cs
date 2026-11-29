using UnityEngine;

public class HumanLogic : MonoBehaviour
{
    public int _humanHealth = 500;
    public Transform _bloodSuckPosition; 
    public Transform _resetPosition; 
    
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
}
