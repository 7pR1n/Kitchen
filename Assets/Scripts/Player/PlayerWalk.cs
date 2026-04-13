using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerWalk : MonoBehaviour
{
    [SerializeField] private InputActionAsset InputActions;
    [SerializeField] private GameObject InteractionUI;

    private InputAction m_moveAction;


    private Vector2 m_moveAmt;

    [SerializeField] private CinemachineCamera m_camera;
    [SerializeField] private CharacterController m_characterController;

    public float WalkSpeed = 1.5f;

    private void OnEnable()
    {
        InputActions.FindActionMap("Player").Enable();
    }

    private void OnDisable()
    {
        InputActions.FindActionMap("Player").Disable();
    }

    private void Awake()
    {
        m_moveAction = InputSystem.actions.FindAction("Move");
    }

    private void Update()
    {
        m_moveAmt = m_moveAction.ReadValue<Vector2>();
    }

    private void FixedUpdate()
    {
        Walking();
    }

    private void Walking()
    {
        m_characterController.Move((GetForward() * m_moveAmt.y + GetRight() * m_moveAmt.x) * Time.deltaTime * WalkSpeed);
    }
    
    private Vector3 GetForward()
    {
        Vector3 forward = m_camera.transform.forward;
        forward.y = 0;

        return forward.normalized;
    }

    private Vector3 GetRight()
    {
        Vector3 right = m_camera.transform.right;
        right.y = 0;

        return right.normalized;
    }
}
