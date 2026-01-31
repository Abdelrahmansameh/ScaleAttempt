using UnityEngine;
using System.Collections;

public class PlatformMover : MonoBehaviour
{
    [Header("Movement Settings")]
    [Tooltip("Distance to move from the original position")]
    public float moveDistance = 5f;
    
    [Tooltip("Speed of the platform movement")]
    public float moveSpeed = 2f;
    
    [Tooltip("Direction to move (will be normalized)")]
    public Vector3 moveDirection = Vector3.forward;
    
    [Header("Timing Settings")]
    [Tooltip("Cooldown time to wait at each end before moving again")]
    public float cooldownTime = 1f;
    
    private Vector3 originalPosition;
    private Vector3 targetPosition;
    private bool movingToTarget = true;
    private bool isWaiting = false;
    private Rigidbody rb;
    
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        if (rb == null)
        {
            rb = gameObject.AddComponent<Rigidbody>();
        }
        
        rb.isKinematic = true;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        
        originalPosition = transform.position;
        
        moveDirection = moveDirection.normalized;
        targetPosition = originalPosition + (moveDirection * moveDistance);
        
        StartCoroutine(MovePlatform());
    }
    
    IEnumerator MovePlatform()
    {
        while (true)
        {
            if (!isWaiting)
            {
                Vector3 destination = movingToTarget ? targetPosition : originalPosition;
                
                Vector3 newPosition = Vector3.MoveTowards(rb.position, destination, moveSpeed * Time.fixedDeltaTime);
                
                rb.MovePosition(newPosition);
                
                if (Vector3.Distance(rb.position, destination) < 0.01f)
                {
                    rb.MovePosition(destination); 
                    isWaiting = true;
                    yield return new WaitForSeconds(cooldownTime);
                    isWaiting = false;
                    movingToTarget = !movingToTarget; 
                }
            }
            
            yield return new WaitForFixedUpdate();
        }
    }
    
    void OnDrawGizmos()
    {
        Vector3 start = Application.isPlaying ? originalPosition : transform.position;
        Vector3 end = start + (moveDirection.normalized * moveDistance);
        
        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(start, end);
        Gizmos.DrawWireSphere(start, 0.2f);
        Gizmos.DrawWireSphere(end, 0.2f);
    }
}
