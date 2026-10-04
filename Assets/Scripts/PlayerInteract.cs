using UnityEngine;

public class PlayerInteract : MonoBehaviour
{
    private void Update()
    {
        float footDetectionRadius = .2f;
        bool isHit = Physics.SphereCast(transform.position, footDetectionRadius, transform.forward, out RaycastHit sphereCastHit);
        if (isHit)
        {
            return;
        }
    }
}
