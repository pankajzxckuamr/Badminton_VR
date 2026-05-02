using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.Interaction.Toolkit;

public class LeftStickLocomotion : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 3.0f;
    [SerializeField] private float deadzone = 0.6f;

    private Transform headTransform;
    private InputAction moveAction;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Install()
    {
        if (FindObjectOfType<LeftStickLocomotion>() != null)
        {
            return;
        }

        XRRig xrRig = FindObjectOfType<XRRig>();
        if (xrRig != null)
        {
            xrRig.gameObject.AddComponent<LeftStickLocomotion>();
        }
    }

    private void Awake()
    {
        XRRig xrRig = GetComponent<XRRig>();
        if (xrRig != null && xrRig.cameraGameObject != null)
        {
            headTransform = xrRig.cameraGameObject.transform;
        }
        else if (Camera.main != null)
        {
            headTransform = Camera.main.transform;
        }

        moveAction = new InputAction(
            name: "LeftStickMove",
            type: InputActionType.Value,
            binding: "<XRController>{LeftHand}/primary2DAxis");
    }

    private void OnEnable()
    {
        moveAction?.Enable();
    }

    private void OnDisable()
    {
        moveAction?.Disable();
    }

    private void OnDestroy()
    {
        moveAction?.Dispose();
    }

    private void Update()
    {
        Vector2 input = moveAction.ReadValue<Vector2>();
        if (input.sqrMagnitude < deadzone * deadzone)
        {
            return;
        }

        Vector3 forward = headTransform != null ? headTransform.forward : Vector3.forward;
        Vector3 right = headTransform != null ? headTransform.right : Vector3.right;

        forward.y = 0f;
        right.y = 0f;

        forward.Normalize();
        right.Normalize();

        Vector3 moveDirection = (forward * input.y) + (right * input.x);
        transform.position += moveDirection * (moveSpeed * Time.deltaTime);
    }
}
