using UnityEngine;
using UnityEngine.InputSystem;

// Roda a camara com o sensor do telemovel. No editor: botao direito + rato.
public class HeadLook : MonoBehaviour
{
    float yaw, pitch;

    void Start()
    {
        // se usares o Tracked Pose Driver (Cardboard XR), este script desliga-se
        if (GetComponent("TrackedPoseDriver") != null) { enabled = false; return; }
        Screen.sleepTimeout = SleepTimeout.NeverSleep;
        if (AttitudeSensor.current != null) InputSystem.EnableDevice(AttitudeSensor.current);
    }

    void Update()
    {
        if (AttitudeSensor.current != null && Application.isMobilePlatform)
        {
            Quaternion q = AttitudeSensor.current.attitude.ReadValue();
            transform.localRotation = Quaternion.Euler(90f, 0f, 0f) * new Quaternion(q.x, q.y, -q.z, -q.w);
        }
        else if (Mouse.current != null && Mouse.current.rightButton.isPressed)
        {
            Vector2 d = Mouse.current.delta.ReadValue() * 0.15f;
            yaw += d.x;
            pitch = Mathf.Clamp(pitch - d.y, -89f, 89f);
            transform.localRotation = Quaternion.Euler(pitch, yaw, 0f);
        }
    }
}
