using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactors;
using UnityEngine.InputSystem;
public class TeleportationActivator : MonoBehaviour
{
    [SerializeField] XRRayInteractor teleportInteractor;
    [SerializeField] InputActionProperty teleportActivatorAction;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        teleportInteractor.gameObject.SetActive(false);
        teleportActivatorAction.action.performed += OnTeleportActivate;
    }

    private void OnTeleportActivate(InputAction.CallbackContext interaction)
    {
        teleportInteractor.gameObject.SetActive(true);
    }

    void Update()
    {
        if (teleportActivatorAction.action.WasReleasedThisFrame())
        {
            teleportInteractor.gameObject.SetActive(false);
        }
    }

}
