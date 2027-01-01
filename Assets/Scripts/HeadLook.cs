using UnityEngine;
using UnityEngine.InputSystem;
using XR = UnityEngine.XR;

public class HeadLook : MonoBehaviour
{
    float yaw, pitch;

    void Start()
    {
        Screen.sleepTimeout = SleepTimeout.NeverSleep;
    }

    void Update()
    {
        // 1) rotacao dada pelo Cardboard
        var hmd = XR.InputDevices.GetDeviceAtXRNode(XR.XRNode.CenterEye);
        if (hmd.isValid && hmd.TryGetFeatureValue(XR.CommonUsages.centerEyeRotation, out Quaternion r)
            && r != Quaternion.identity)
        {
            transform.localRotation = r;
            return;
        }

        // 2) sensor do telemovel
        var s = AttitudeSensor.current;
        if (s != null)
        {
            if (!s.enabled) InputSystem.EnableDevice(s);
            Quaternion q = s.attitude.ReadValue();
            transform.localRotation = Quaternion.Euler(90f, 0f, 0f) * new Quaternion(q.x, q.y, -q.z, -q.w);
            return;
        }

        // 3) editor: botao direito + rato
        if (Mouse.current != null && Mouse.current.rightButton.isPressed)
        {
            Vector2 d = Mouse.current.delta.ReadValue() * 0.15f;
            yaw += d.x;
            pitch = Mathf.Clamp(pitch - d.y, -89f, 89f);
            transform.localRotation = Quaternion.Euler(pitch, yaw, 0f);
        }
    }
}