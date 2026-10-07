using System;
using UnityEngine;

public class PlayerInteract : MonoBehaviour
{
    public static PlayerInteract Instance { get; private set; }

    public EventHandler<OnSelectedGameObjectChangedEventArgs> OnSelectedGameObjectChanged;
    public class OnSelectedGameObjectChangedEventArgs : EventArgs
    {
        public GameObject selectedGameObject;
    }

    private GameObject selectedGameObject;
    private GameObject clickedGameObject;

    private void Awake()
    {
        Instance = this;
    }

    private void Update()
    {
        HandleSelection();
        HandleInteraction();
    }

    private void HandleSelection()
    {
        if (Physics.Raycast(Camera.main.ScreenPointToRay(Input.mousePosition), out RaycastHit raycastHit))
        {
            if (raycastHit.transform.gameObject.TryGetComponent(out IInteractable interactable))
            {
                if (Input.GetKeyDown(KeyCode.Mouse0))
                {
                    ChangeClickedGameObject(selectedGameObject);
                }

                GameObject hitGameObject = raycastHit.transform.gameObject;
                if (hitGameObject != selectedGameObject)
                {
                    ChangeSelectedGameObject(hitGameObject);
                }
            }
            else
            {
                ChangeSelectedGameObject(null);
                if (Input.GetKeyDown(KeyCode.Mouse0))
                {
                    ChangeClickedGameObject(null);
                }
            }
        }
        else
        {
            ChangeSelectedGameObject(null);
        }        
    }
    
    private void HandleInteraction()
    {
        if(clickedGameObject == null)
        {
            return;
        }
        float sphereCastRadius = .7f;
        float distance = .2f;
        if (Physics.SphereCast(transform.position, sphereCastRadius, transform.forward, out RaycastHit sphereCastHit, distance))
        {
            if (sphereCastHit.transform.gameObject.TryGetComponent(out IInteractable interactable))
            {
                if(sphereCastHit.transform.gameObject == clickedGameObject)
                {
                    ChangeSelectedGameObject(null);
                    ChangeClickedGameObject(null);
                    interactable.Interact();
                }
            }
        }
    }

    private void ChangeSelectedGameObject(GameObject gameObject)
    {
        selectedGameObject = gameObject;
        OnSelectedGameObjectChanged?.Invoke(this, new OnSelectedGameObjectChangedEventArgs
        {
            selectedGameObject = selectedGameObject
        });
    }

    private void ChangeClickedGameObject(GameObject gameObject)
    {
        clickedGameObject = gameObject;
    }
}
