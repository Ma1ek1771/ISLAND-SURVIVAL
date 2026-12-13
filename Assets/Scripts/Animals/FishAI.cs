using UnityEngine;

public class FishAI : MonoBehaviour
{
    [Header("Movement")]
    public float swimSpeed = 2f;
    public float turnSpeed = 3f;
    public float swimRadius = 10f;

    [Header("Water")]
    public float minDepth = -3f;
    public float maxDepth = -1f;

    private Vector3 centerPosition;
    private Vector3 targetPosition;

    private void Start()
    {
        centerPosition = transform.position;
        ChooseNewTarget();
    }

    private void Update()
    {
        transform.position = Vector3.MoveTowards(
            transform.position,
            targetPosition,
            swimSpeed * Time.deltaTime
        );

        Vector3 direction = targetPosition - transform.position;

        if (direction.sqrMagnitude > 0.01f)
        {
            Quaternion rotation = Quaternion.LookRotation(direction);

            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                rotation,
                turnSpeed * Time.deltaTime
            );
        }

        if (Vector3.Distance(transform.position, targetPosition) < 0.5f)
        {
            ChooseNewTarget();
        }
    }

    private void ChooseNewTarget()
    {
        Vector2 randomCircle =
            Random.insideUnitCircle * swimRadius;

        float depth = Random.Range(minDepth, maxDepth);

        targetPosition = centerPosition +
            new Vector3(randomCircle.x, depth, randomCircle.y);
    }
}
