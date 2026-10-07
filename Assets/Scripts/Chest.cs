using UnityEngine;

public class Chest : MonoBehaviour, IInteractable
{
    [SerializeField] private GameObject chestSelectedVisual;

    private void Start()
    {
        HideInteractable();

        PlayerInteract.Instance.OnSelectedGameObjectChanged += PlayerInteract_OnSelectedObjectChanged;
    }

    public void ShowInteractable()
    {
        chestSelectedVisual.SetActive(true);
    }

    public void HideInteractable()
    {
        chestSelectedVisual.SetActive(false);
    }

    public void Interact()
    {
        Debug.Log("Chest opened ! ");
    }


    private void PlayerInteract_OnSelectedObjectChanged(object sender, PlayerInteract.OnSelectedGameObjectChangedEventArgs e)
    {
        if (e.selectedGameObject == gameObject)
        {
            ShowInteractable();
        }
        else
        {
            HideInteractable();
        }
    }
}
