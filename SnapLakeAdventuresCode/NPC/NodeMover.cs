using UnityEngine;

public class NodeMover : MonoBehaviour
{
    public Transform[] nodes;               // Array of waypoints to move through
    public float moveSpeed = 3f;            // Speed of movement
    public string finalNodeTrigger = "EndPoint"; // Animator trigger for final node
    public GameObject photoBoxEnd;

    private int currentNodeIndex = 0;
    private Animator animator;
    private bool hasTriggeredAnimation = false;
    private bool canMove = false;           // Movement control flag

    void Start()
    {
        if (nodes.Length == 0)
        {
            Debug.LogWarning("No nodes assigned.");
            enabled = false;
            return;
        }

        animator = GetComponent<Animator>();

        if (animator == null)
        {
            Debug.LogWarning("Animator not found on GameObject.");
        }

        animator.SetTrigger(finalNodeTrigger);
    }

    void Update()
    {
        /* Walking Rio is too scary so only getting him to dance and say ending line. Also photo submission in the end is unecessary with the current storyline.

        if (!canMove || currentNodeIndex >= nodes.Length || hasTriggeredAnimation)
            return;

        Transform targetNode = nodes[currentNodeIndex];
        Vector3 direction = (targetNode.position - transform.position).normalized;
        float distance = Vector3.Distance(transform.position, targetNode.position);

        if (distance > 0.1f)
        {
            transform.position += direction * moveSpeed * Time.deltaTime;
        }
        else
        {
            currentNodeIndex++;

            if (currentNodeIndex >= nodes.Length && animator != null)
            {
                animator.SetTrigger(finalNodeTrigger);
                photoBoxEnd?.SetActive(true);
                hasTriggeredAnimation = true;
            }
        }
        */
    }

    // Call this method to start movement
    public void StartMovement()
    {
        canMove = true;
    }
}
