using TMPro;
using UnityEngine;

public class PlayerInteractor : MonoBehaviour
{
    [Header("Input")]
    [SerializeField] private KeyCode interactKey = KeyCode.E;

    [Header("Raycast")]
    [SerializeField] private Camera playerCamera;
    [SerializeField, Min(0.1f)] private float interactDistance = 3f;
    [SerializeField] private LayerMask interactableLayers = ~0;

    [Header("Optional UI")]
    [SerializeField] private TMP_Text promptText;

    private IInteractable currentInteractable;

    private void Awake()
    {
        if (playerCamera == null)
        {
            playerCamera = Camera.main;
        }
    }

    private void Update()
    {
        FindInteractable();
        UpdatePrompt();

        if (currentInteractable != null && Input.GetKeyDown(interactKey))
        {
            currentInteractable.Interact(gameObject);
        }
    }

    private void FindInteractable()
    {
        currentInteractable = null;

        if (playerCamera == null)
        {
            return;
        }

        Ray ray = new Ray(playerCamera.transform.position, playerCamera.transform.forward);
        if (!Physics.Raycast(ray, out RaycastHit hit, interactDistance, interactableLayers, QueryTriggerInteraction.Collide))
        {
            return;
        }

        currentInteractable = hit.collider.GetComponentInParent<IInteractable>();
    }

    private void UpdatePrompt()
    {
        if (promptText == null)
        {
            return;
        }

        if (currentInteractable == null)
        {
            promptText.text = string.Empty;
            promptText.gameObject.SetActive(false);
            return;
        }

        promptText.gameObject.SetActive(true);
        promptText.text = $"E - {currentInteractable.InteractionPrompt}";
    }
}
