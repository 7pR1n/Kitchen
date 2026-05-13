using UnityEngine;
using UnityEngine.InputSystem;

public class DragNew : MonoBehaviour
{
    private const string TagDrag = "Draggable";
    private const string TagAtSurface = "AtSurface";
    private const string TagMeat = "Meat";

    [SerializeField] private InputActionAsset InputActions;
    [SerializeField] private CharacterController CharacterController;
    [SerializeField] private Transform _playerCamera;
    [SerializeField] private Transform _pickUpSocket;
    [SerializeField] private float maxDistance = 3f;

    [SerializeField] private LayerMask _defaultLayerMask;
    [SerializeField] private LayerMask _sliceLayerMask;
    [SerializeField] private LayerMask _placementSlotMask;
    [SerializeField] private LayerMask _onPan;
    [SerializeField] private LayerMask _meat;

    private ObjectGrabbable _currentObject;
    private InputAction m_interactAction;

    private void OnEnable()
    {
        m_interactAction.Enable();
        m_interactAction.performed += OnInteractPerformed;
    }

    private void OnDisable()
    {
        m_interactAction.performed -= OnInteractPerformed;
        m_interactAction.Disable(); 
    }

    private void Awake()
    {
        var playerMap = InputActions.FindActionMap("Player", true);
        m_interactAction = playerMap.FindAction("Interact", true);
    }

    private void OnInteractPerformed(InputAction.CallbackContext _)
    {
        
        if (_currentObject == null)
        {
            TryPickup();
        } else
        {
            TryPut();
        }
    }

    private void TryPut()
    {
        if (Physics.Raycast(
                _playerCamera.position,
                _playerCamera.forward,
                out RaycastHit slotHit,
                maxDistance,
                _placementSlotMask,
                QueryTriggerInteraction.Collide))
        {
            if (slotHit.collider.TryGetComponent<PlacementSlot>(out var slot) && slot.TryOccupy(_currentObject))
            {
                UnignoreCharacterCollision(_currentObject);
                _currentObject.Grab(slot.Anchor, false, true, slot);
                _currentObject.tag = TagAtSurface;

                _currentObject = null;
                return;
            }
        }

        if (Physics.Raycast(_playerCamera.position, _playerCamera.forward, out RaycastHit hit, maxDistance, _defaultLayerMask))
        {
            if (hit.transform.CompareTag(TagMeat))
            {
                if (hit.transform.TryGetComponent(out ObjectGrabbable grabbable))
                {
                    IgnoreCharacterCollision(grabbable);
                    Physics.IgnoreCollision(grabbable.GetComponent<BoxCollider>(), _currentObject.GetComponent<BoxCollider>());
                    _currentObject.Put(grabbable);
                }
            }
        }
        else
        {
            Physics.IgnoreCollision(CharacterController, _currentObject.GetComponent<BoxCollider>(), false);
            _currentObject.Drop();
            _currentObject = null;
        }
    }

    private void TryPickup()
    {
        if (Physics.Raycast(_playerCamera.position, _playerCamera.forward, out RaycastHit hit, maxDistance, _defaultLayerMask))
        {
            if (hit.transform.CompareTag(TagDrag) || hit.transform.CompareTag(TagAtSurface) || hit.transform.CompareTag(TagMeat))
            {

                if (hit.transform.TryGetComponent(out ObjectGrabbable grabbable))
                {
                    _currentObject = grabbable;
                    Physics.IgnoreCollision(CharacterController, grabbable.GetComponent<BoxCollider>(), true);
                    
                    _currentObject.Grab(_pickUpSocket);
                }
            }
        }
        
    }

    private void IgnoreCharacterCollision(ObjectGrabbable grabbable)
    {
        var box = grabbable.GetComponent<BoxCollider>();
        if (box != null && CharacterController != null)
            Physics.IgnoreCollision(CharacterController, box, true);
    }
    private void UnignoreCharacterCollision(ObjectGrabbable grabbable)
    {
        if (grabbable == null) return;
        var box = grabbable.GetComponent<BoxCollider>();
        if (box != null && CharacterController != null)
            Physics.IgnoreCollision(CharacterController, box, false);
    }
}
