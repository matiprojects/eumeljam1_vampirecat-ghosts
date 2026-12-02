using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class EventSystemAccess : MonoBehaviour
{
    private EventSystem _eventSystem; 
    [SerializeField] private Selectable firstItemToSelect;

    private void Start()
    {
        if (_eventSystem == null) 
            return;

        _eventSystem.firstSelectedGameObject = firstItemToSelect.gameObject;
    }
    
    
}
