using System;
using UnityEngine;
using UnityEngine.UI;

public class Tree : MonoBehaviour, IInteractable
{

    //public static EventHandler OnAnyTreeCut;

    [SerializeField] private GameObject treeSelectedVisual;
    [SerializeField] private Image healthBarVisual;

    private float currentHealth;
    private const float totalHealth = 100;

    private float damage = 34;


    private void Start()
    {
        HideSelected();

        PlayerInteract.Instance.OnSelectedGameObjectChanged += PlayerInteract_OnSelectedObjectChanged;

        currentHealth = totalHealth;
        UpdateHealthBarVisual();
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
        currentHealth -= damage;
        UpdateHealthBarVisual();

        PlayerRessources.Instance.AddLogsAmount(1);

        if (currentHealth <= 0)
        {
            DestroyInstance();
        }

    }


    private void DestroyInstance()
    {
        //OnAnyTreeCut?.Invoke(this, EventArgs.Empty);

        if (PlayerInteract.Instance != null)
        {
            PlayerInteract.Instance.OnSelectedGameObjectChanged -= PlayerInteract_OnSelectedObjectChanged;
        }
        
        Destroy(gameObject);
        
    }

    private void UpdateHealthBarVisual()
    {
        healthBarVisual.fillAmount = currentHealth / totalHealth;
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
