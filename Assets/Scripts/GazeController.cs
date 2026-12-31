using UnityEngine;
using UnityEngine.UI;

public class GazeController : MonoBehaviour
{
    public Image loader;
    public float gazeTime = 5f;
    GazeTarget current;
    float timer;
    bool done;

    void Update()
    {
        GazeTarget target = null;
        if (Physics.Raycast(transform.position, transform.forward, out RaycastHit hit, 30f))
        {
            target = hit.collider.GetComponentInParent<GazeTarget>();
            if (target != null && !target.CanUse()) target = null;
        }

        if (target != current) { current = target; timer = 0f; done = false; }

        if (current != null && !done)
        {
            timer += Time.deltaTime;
            loader.enabled = true;
            loader.fillAmount = timer / gazeTime;
            if (timer >= gazeTime)
            {
                current.onGazeComplete.Invoke();
                done = true;
            }
        }
        else loader.enabled = false;
    }
}