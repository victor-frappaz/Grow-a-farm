using System;
using System.Runtime.CompilerServices;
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
                GameObject hitGameObject = raycastHit.transform.gameObject;
                if (hitGameObject != selectedGameObject)
                {
                    ChangeSelectedGameObject(hitGameObject);
                    return;
                }
            }
            else
            {
                ChangeSelectedGameObject(null);
            }
        }
        else
        {
            ChangeSelectedGameObject(null);
        }
    }
    
    private void HandleInteraction()
    {
        float sphereCastRadius = .7f;
        float distance = .2f;
        if (Physics.SphereCast(transform.position, sphereCastRadius, transform.forward, out RaycastHit sphereCastHit, distance))
        {
            if (sphereCastHit.transform.gameObject.TryGetComponent(out IInteractable interactable))
            {
                ChangeSelectedGameObject(null);
                interactable.Interact();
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
}
