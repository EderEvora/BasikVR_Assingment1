using UnityEngine;

// Passaro em circuito fechado com yaw, pitch e roll em quaternioes.
public class Bird : MonoBehaviour
{
    public Vector3 center = new Vector3(12f, 18f, 12f);
    public float radius = 15f, height = 3f, lapTime = 20f, roll = 25f;
    public Material material;
    float t;

    void Awake()
    {
        Part("Corpo", PrimitiveType.Sphere, Vector3.zero, new Vector3(0.5f, 0.4f, 1.2f));
        Part("Cabeca", PrimitiveType.Sphere, new Vector3(0f, 0.15f, 0.65f), Vector3.one * 0.35f);
        Part("Asas", PrimitiveType.Cube, Vector3.zero, new Vector3(2.4f, 0.05f, 0.4f));
        Part("Cauda", PrimitiveType.Cube, new Vector3(0f, 0f, -0.7f), new Vector3(0.6f, 0.05f, 0.35f));
    }

    void Part(string n, PrimitiveType type, Vector3 pos, Vector3 scale)
    {
        GameObject p = GameObject.CreatePrimitive(type);
        p.name = n;
        Destroy(p.GetComponent<Collider>());
        p.transform.SetParent(transform, false);
        p.transform.localPosition = pos;
        p.transform.localScale = scale;
        if (material != null) p.GetComponent<Renderer>().material = material;
    }

    void Update()
    {
        t = Mathf.Repeat(t + Time.deltaTime / lapTime, 1f); // recomeca no fim
        float a = t * Mathf.PI * 2f;
        transform.position = center + new Vector3(Mathf.Sin(a) * radius, Mathf.Sin(2f * a) * height, Mathf.Cos(a) * radius);

        float climb = 2f * height * Mathf.Cos(2f * a);
        Quaternion yawQ = Quaternion.AngleAxis(t * 360f + 90f, Vector3.up);
        Quaternion pitchQ = Quaternion.AngleAxis(-Mathf.Atan2(climb, radius) * Mathf.Rad2Deg, Vector3.right);
        Quaternion rollQ = Quaternion.AngleAxis(-roll * (1f + 0.5f * Mathf.Sin(a * 2f)), Vector3.forward);
        transform.rotation = yawQ * pitchQ * rollQ;
    }
}
