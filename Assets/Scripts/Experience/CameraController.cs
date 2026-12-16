using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class CameraController : MonoBehaviour
{
    public float sensitivity = 1f;

    private float xRotate = 0f;
    private float yRotate = 0f;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //Cursor.lockState = CursorLockMode.Locked;
        //Cursor.visible = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (!Mouse.current.rightButton.isPressed) return;
        Vector2 mouseAxis = Mouse.current.delta.ReadValue() * sensitivity;

        xRotate += mouseAxis.y;
        xRotate = math.clamp(xRotate, -90f, 90f);
        yRotate += mouseAxis.x;

        transform.localRotation = Quaternion.Euler(xRotate, yRotate, 0f);
    }
}
