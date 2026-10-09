using System;
using UnityEngine;

public class PlayerInteract : MonoBehaviour
{
    public static PlayerInteract Instance { get; private set; }

    public EventHandler OnInteract;
    public EventHandler<OnSelectedGameObjectChangedEventArgs> OnSelectedGameObjectChanged;
    public class OnSelectedGameObjectChangedEventArgs : EventArgs
    {
        public GameObject selectedGameObject;
    }

    private GameObject selectedGameObject;
    private GameObject targetGameObject;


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
                if (Input.GetKeyUp(KeyCode.Mouse0))
                {
                    ChangeTargetGameObject(selectedGameObject);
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
                if (Input.GetKeyUp(KeyCode.Mouse0))
                {
                    ChangeTargetGameObject(null);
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
        if (targetGameObject == null)
        {
            return;
        }
        

        float detectionRadius = 1f;
        Collider[] colliders = Physics.OverlapSphere(transform.position, detectionRadius);

        foreach(Collider collider in colliders)
        {
            Vector3 directionToObject = (collider.transform.position - transform.position).normalized;
            if (collider.transform.gameObject.TryGetComponent(out IInteractable interactable))
            {
                if (collider.gameObject == targetGameObject)
                {
                    ChangeSelectedGameObject(null);
                    ChangeTargetGameObject(null);
                    interactable.Interact();
                    OnInteract?.Invoke(this, EventArgs.Empty);
                    break;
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

    private void ChangeTargetGameObject(GameObject gameObject)
    {
        targetGameObject = gameObject;
    }

}
