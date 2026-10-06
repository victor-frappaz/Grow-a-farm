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

    private void Awake()
    {
        Instance = this;
    }

    private void Update()
    {
        HandleInteractions();
    }

    private void HandleInteractions()
    {
        if (Physics.Raycast(Camera.main.ScreenPointToRay(Input.mousePosition), out RaycastHit raycastHit))
        {
            GameObject hitGameObject = raycastHit.transform.gameObject;

            if (hitGameObject.TryGetComponent(out IInteractable interactable))
            {
                if (hitGameObject != selectedGameObject)
                {
                    if (interactable is Tree)
                    {
                        ChangeSelectedGameObject(hitGameObject);
                    }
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

    private void ChangeSelectedGameObject(GameObject gameObject)
    {
        selectedGameObject = gameObject;
        OnSelectedGameObjectChanged?.Invoke(this, new OnSelectedGameObjectChangedEventArgs
        {
            selectedGameObject = selectedGameObject
        });
    }
}
