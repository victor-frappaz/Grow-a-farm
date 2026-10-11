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
        Vector3 moveDirection = Vector3.zero;
        if (Input.GetKey(KeyCode.Mouse0))
        { 
            Ray cameraToMouseRay = Camera.main.ScreenPointToRay(Input.mousePosition);

            if(Physics.Raycast(cameraToMouseRay, out RaycastHit raycastHit))
            {
                navMeshAgent.destination = raycastHit.point;
            }
        }

        if (Input.GetKey(KeyCode.W))
        {
            moveDirection += Vector3.forward;
        }
        if (Input.GetKey(KeyCode.S))
        {
            moveDirection += Vector3.back;
        }
        if (Input.GetKey(KeyCode.A))
        {
            moveDirection += Vector3.left;
        }
        if (Input.GetKey(KeyCode.D))
        {
            moveDirection += Vector3.right;
        }

        if (moveDirection != Vector3.zero)
        {
            navMeshAgent.destination = transform.position + moveDirection.normalized;
        }

    }
}
