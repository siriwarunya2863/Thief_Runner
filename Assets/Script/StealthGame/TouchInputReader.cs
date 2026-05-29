using UnityEngine;
using UnityEngine.InputSystem;

public class TouchInputReader : MonoBehaviour
{
    [SerializeField] private OOPPlayer player;
    [SerializeField] private Camera mainCamera;
    [SerializeField] private float minSwipeDistance = 20f; // ปรับลงมาให้ปัดติดง่ายขึ้น

    [Header("Trail Setup")]
    [SerializeField] private Transform swipeTrailObject;
    [SerializeField] private TrailRenderer swipeTrail;

    private PlayerControls inputActions;
    private Vector2 startTouchPosition;

    private void Awake()
    {
        inputActions = new PlayerControls();
        if (mainCamera == null) mainCamera = Camera.main;
    }



    private void OnEnable()
    {
        inputActions.Enable();
        inputActions.Touch.PrimaryContact.started += StartTouch;
        inputActions.Touch.PrimaryContact.canceled += EndTouch;
    }

    private void OnDisable()
    {
        inputActions.Disable();
        inputActions.Touch.PrimaryContact.started -= StartTouch;
        inputActions.Touch.PrimaryContact.canceled -= EndTouch;
    }

    private void StartTouch(InputAction.CallbackContext context)
    {
        startTouchPosition = inputActions.Touch.PrimaryPosition.ReadValue<Vector2>();
        if (swipeTrailObject != null)
        {
            swipeTrailObject.position = mainCamera.ScreenToWorldPoint(new Vector3(startTouchPosition.x, startTouchPosition.y, 10f));
            swipeTrailObject.gameObject.SetActive(true);
        }
    }

    private void EndTouch(InputAction.CallbackContext context)
    {
        Vector2 endTouchPosition = inputActions.Touch.PrimaryPosition.ReadValue<Vector2>();
        if (swipeTrailObject != null) swipeTrailObject.gameObject.SetActive(false);
        DetectSwipe(startTouchPosition, endTouchPosition);
    }

    private void DetectSwipe(Vector2 start, Vector2 end)
    {
        Vector2 delta = end - start;
        if (delta.magnitude < minSwipeDistance) return;

        if (Mathf.Abs(delta.x) > Mathf.Abs(delta.y))
        {
            if (delta.x > 0) player.MoveRight();
            else player.MoveLeft();
        }
        else
        {
            if (delta.y > 0) player.MoveUp();
            else player.MoveDown();
        }
    }
}