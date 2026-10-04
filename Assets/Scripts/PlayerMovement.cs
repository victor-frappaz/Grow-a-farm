using UnityEngine;
using UnityEngine.AI;

public class PlayerMovement : MonoBehaviour
{
    private NavMeshAgent navMeshAgent;

    private void Awake()
    {
        navMeshAgent = GetComponent<NavMeshAgent>();
    }
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Mouse0))
        { 
            Ray cameraToMouseRay = Camera.main.ScreenPointToRay(Input.mousePosition);

            if(Physics.Raycast(cameraToMouseRay, out RaycastHit raycastHit))
            {
                navMeshAgent.destination = raycastHit.point;
            }
        }
    }
}
