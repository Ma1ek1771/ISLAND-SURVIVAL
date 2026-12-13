
using UnityEngine;

public class AnimalMovement : MonoBehaviour
{
    public float moveSpeed = 2f;
    public float rotationSpeed = 5f;
    public float wanderRadius = 10f;
    public float waitTime = 3f;

    private Vector3 targetPosition;
    private float waitTimer;

    private void Start()
    {
        ChooseNewPosition();
    }

    private void Update()
    {
        if (waitTimer > 0)
        {
            waitTimer -= Time.deltaTime;
            return;
        }

        MoveAnimal();
    }

    private void MoveAnimal()
    {
        Vector3 direction = targetPosition - transform.position;
        direction.y = 0;

        if (direction.magnitude < 0.5f)
        {
            waitTimer = waitTime;
            ChooseNewPosition();
            return;
        }

        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            Quaternion.LookRotation(direction),
            rotationSpeed * Time.deltaTime
        );

        transform.position += transform.forward * moveSpeed * Time.deltaTime;
    }

    private void ChooseNewPosition()
    {
        Vector2 random = Random.insideUnitCircle * wanderRadius;

        targetPosition = transform.position +
            new Vector3(random.x, 0, random.y);
    }
}
