using System;
using UnityEngine;

public class Tree : MonoBehaviour, IInteractable
{

    [SerializeField] private GameObject treeSelectedVisual;


    private void Start()
    {
        HideSelected();

        PlayerInteract.Instance.OnSelectedGameObjectChanged += PlayerInteract_OnSelectedObjectChanged;
    }

    public void ShowSelected()
    {
        treeSelectedVisual.SetActive(true);
    }

    public void HideSelected()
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
            ShowSelected();
        }
        else
        {
            HideSelected();
        }
    }


}
