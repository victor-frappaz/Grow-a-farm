using UnityEngine;

public class Chest : MonoBehaviour, IInteractable
{
    [SerializeField] private GameObject chestSelectedVisual;

    private void Start()
    {
        HideSelected();

        PlayerInteract.Instance.OnSelectedGameObjectChanged += PlayerInteract_OnSelectedObjectChanged;
    }

    public void ShowSelected()
    {
        chestSelectedVisual.SetActive(true);
    }

    public void HideSelected()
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
            ShowSelected();
        }
        else
        {
            HideSelected();
        }
    }
}
