using System;
using UnityEngine;

public class Tree : MonoBehaviour, IInteractable
{

    [SerializeField] private GameObject treeSelectedVisual;


    private void Start()
    {
        HideInteractable();

        PlayerInteract.Instance.OnSelectedGameObjectChanged += PlayerInteract_OnSelectedObjectChanged;
    }

    public void ShowInteractable()
    {
        treeSelectedVisual.SetActive(true);
    }

    public void HideInteractable()
    {
        treeSelectedVisual.SetActive(false);
    }

    public void Interact()
    {
        DestroyInstance();
    }


    private void DestroyInstance()
    {
        if (PlayerInteract.Instance != null)
        {
            PlayerInteract.Instance.OnSelectedGameObjectChanged -= PlayerInteract_OnSelectedObjectChanged;
        }
        Destroy(gameObject);
    }



    private void PlayerInteract_OnSelectedObjectChanged(object sender, PlayerInteract.OnSelectedGameObjectChangedEventArgs e)
    {
        if(e.selectedGameObject == gameObject)
        {
            ShowInteractable();
        }
        else
        {
            HideInteractable();
        }
    }


}
