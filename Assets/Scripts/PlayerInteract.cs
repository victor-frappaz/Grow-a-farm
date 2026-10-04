using Unity.VisualScripting.Antlr3.Runtime.Tree;
using UnityEngine;

public class PlayerInteract : MonoBehaviour
{
    private Tree tree;
    private bool isTreeShowed = false;
    
    private void Update()
    {
        /*
        float footDetectionRadius = .6f;
        float maxDistance = 3f;
        if (Physics.SphereCast(transform.position, footDetectionRadius, transform.forward, out RaycastHit sphereCastHit, maxDistance))
        {
            Debug.Log("Hitting obstacle");
        }*/

        if(Physics.Raycast(Camera.main.ScreenPointToRay(Input.mousePosition), out RaycastHit raycastHit))
        {
            if(raycastHit.transform.gameObject.TryGetComponent(out IInteractable interactable))
            {
                if(interactable is Tree)
                {
                    if (!isTreeShowed)
                    {
                        tree = interactable as Tree;
                        tree.ShowSelectedMaterial();
                        isTreeShowed = true;
                    }
                }
            }
            else if (isTreeShowed)
            {
                Debug.Log("Should hide soon...");
                tree.HideSelectedMaterial();
                isTreeShowed = false;
            }
        }
        
    }
}
