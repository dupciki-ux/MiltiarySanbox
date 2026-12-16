
using UnityEngine;

public class FreeCameraController : MonoBehaviour
{
    [Header("Camera Movement")]
    public float moveSpeed = 15f;
    public float fastSpeed = 35f;
    public float lookSpeed = 0.15f;
    public float zoomSpeed = 10f;

    [Header("Camera Limits")]
    public float minHeight = 3f;
    public float maxHeight = 150f;
    public float cameraBounds = 250f;

    private float rotationX;
    private float rotationY;
    private Vector2 lastTouch;
    private bool rotating;

    void Start()
    {
        rotationX = transform.eulerAngles.y;
        rotationY = transform.eulerAngles.x;
    }

    void Update()
    {
        float speed = Input.GetKey(KeyCode.LeftShift)
            ? fastSpeed : moveSpeed;

        Vector3 movement = new Vector3(
            Input.GetAxis("Horizontal"),
            0,
            Input.GetAxis("Vertical")
        );

        transform.Translate(
            movement * speed * Time.deltaTime
        );

        float zoom = Input.GetAxis("Mouse ScrollWheel");

        transform.position += transform.forward *
            zoom * zoomSpeed;

        if (Input.touchCount == 1)
        {
            Touch touch = Input.GetTouch(0);

            if (touch.phase == TouchPhase.Began)
            {
                lastTouch = touch.position;
                rotating = touch.position.x >
                    Screen.width * 0.45f;
            }

            if (touch.phase == TouchPhase.Moved && rotating)
            {
                Vector2 delta = touch.position - lastTouch;

                rotationX += delta.x * lookSpeed;
                rotationY -= delta.y * lookSpeed;

                rotationY = Mathf.Clamp(
                    rotationY, -85f, 85f
                );

                transform.rotation = Quaternion.Euler(
                    rotationY, rotationX, 0
                );

                lastTouch = touch.position;
            }
        }

        Vector3 position = transform.position;

        position.y = Mathf.Clamp(
            position.y, minHeight, maxHeight
        );

        position.x = Mathf.Clamp(
            position.x, -cameraBounds, cameraBounds
        );

        position.z = Mathf.Clamp(
            position.z, -cameraBounds, cameraBounds
        );

        transform.position = position;
    }
}
