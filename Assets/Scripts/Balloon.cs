using UnityEngine;

public class Balloon : MonoBehaviour
{
    public GameObject flame;
    public Transform player, cam, seatPoint, exitPoint;
    public float riseSpeed = 1.5f, maxHeight = 40f, driftSpeed = 1f;
    public bool inBalloon;
    public bool Landed { get; private set; }
    bool burnerOn, touching;
    Rigidbody rb;

    void Start() { rb = GetComponent<Rigidbody>(); flame.SetActive(false); }

    [ContextMenu("Toggle Burner")]
    public void ToggleBurner()
    {
        burnerOn = !burnerOn;
        flame.SetActive(burnerOn);
    }

    public void EnterBalloon()
    {
        player.SetParent(seatPoint);
        player.localPosition = Vector3.zero;
        inBalloon = true;
    }

    public void ExitBalloon()
    {
        player.SetParent(null);
        player.position = exitPoint.position;
        inBalloon = false;
    }

    void FixedUpdate()
    {
        Landed = touching && !burnerOn;
        touching = false;

        float vy = burnerOn ? (transform.position.y < maxHeight ? riseSpeed : 0f) : -riseSpeed;
        Vector3 drift = Vector3.zero;
        if (inBalloon && !Landed)
        {
            Vector3 f = cam.forward; f.y = 0f;
            drift = f.normalized * driftSpeed;
        }
        rb.linearVelocity = new Vector3(drift.x, vy, drift.z);
    }

    void OnCollisionStay(Collision c)
    {
        foreach (var p in c.contacts)
            if (p.normal.y > 0.7f) touching = true;
    }
}