
using UnityEngine;

public class PlayerInteraction : MonoBehaviour
{
    [Header("Interaction Settings")]
    public float interactionDistance = 3f;
    public KeyCode interactionKey = KeyCode.E;

    [Header("Camera")]
    public Camera playerCamera;

    private IInteractable currentInteractable;

    private void Start()
    {
        if (playerCamera == null)
            playerCamera = Camera.main;
    }

    private void Update()
    {
        CheckInteraction();

        if (Input.GetKeyDown(interactionKey))
        {
            Interact();
        }
    }

    private void CheckInteraction()
    {
        currentInteractable = null;

        if (playerCamera == null)
            return;

        Ray ray = new Ray(
            playerCamera.transform.position,
            playerCamera.transform.forward
        );

        if (Physics.Raycast(
            ray,
            out RaycastHit hit,
            interactionDistance
        ))
        {
            currentInteractable =
                hit.collider.GetComponent<IInteractable>();
        }
    }

    private void Interact()
    {
        if (currentInteractable == null)
            return;

        currentInteractable.Interact(gameObject);
    }
}

public interface IInteractable
{
    void Interact(GameObject interactor);
}
