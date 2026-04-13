using UnityEngine;
using UnityEngine.InputSystem;

public class DragNew : MonoBehaviour
{
    private const string Tag = "Draggable";

    //[SerializeField] private int _speedOfDrag = 5;
    [SerializeField] private InputActionAsset InputActions;

    private InputAction m_interactAction;
    [SerializeField] private Transform _playerCamera;
    [SerializeField] private Transform _pickUpSocket;
    [SerializeField] private float maxDistance = 2f;

    [SerializeField] private LayerMask _defaultLayerMask;

    private ObjectGrabbable objectGrabbable;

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
        m_interactAction = InputSystem.actions.FindAction("Interact");
    }
    
    void Update()
    {
        if (m_interactAction.phase == InputActionPhase.Started)
        {
            if (objectGrabbable == null)
            {
                if (Physics.Raycast(_playerCamera.position, _playerCamera.forward, out RaycastHit hit, maxDistance))
                {
                    if (hit.transform.CompareTag(Tag))
                    {
                        if(hit.transform.TryGetComponent(out ObjectGrabbable objectGrabbable))
                        {
                        objectGrabbable.Grab(_pickUpSocket);
                        }
                    }
                
                }
            }
            else
            {
                objectGrabbable.Drop();
                objectGrabbable = null;
            }
            
        }
    }
}
