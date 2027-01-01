using System.Collections.Generic;
using UnityEngine;

[ExecuteAlways]
public class BalloonShape : MonoBehaviour
{
    // altura e raio do perfil, de baixo para cima
    readonly float[] y = { -0.48f, -0.40f, -0.25f, -0.08f, 0.10f, 0.27f, 0.40f, 0.47f, 0.50f };
    readonly float[] r = {  0.17f,  0.23f,  0.35f,  0.46f, 0.50f, 0.47f, 0.37f, 0.22f, 0f };
    readonly string[] cores = { "#D7263D", "#FFC914", "#1B4F9C" };

    void OnEnable()
    {
        var v = new List<Vector3>();
        var t = new[] { new List<int>(), new List<int>(), new List<int>() };

        for (int j = 0; j < 48; j++)
        {
            float a = j * Mathf.PI * 2f / 48f, b = (j + 1) * Mathf.PI * 2f / 48f;
            var tri = t[(j / 4) % 3];

            for (int lado = 0; lado < 2; lado++) // 0 = fora, 1 = dentro
            {
                int s = v.Count;
                for (int i = 0; i < y.Length; i++)
                {
                    v.Add(new Vector3(r[i] * Mathf.Cos(a), y[i], r[i] * Mathf.Sin(a)));
                    v.Add(new Vector3(r[i] * Mathf.Cos(b), y[i], r[i] * Mathf.Sin(b)));
                }
                for (int i = 0; i < y.Length - 1; i++)
                {
                    int k = s + i * 2;
                    if (lado == 0) tri.AddRange(new[] { k, k + 2, k + 3, k, k + 3, k + 1 });
                    else tri.AddRange(new[] { k, k + 3, k + 2, k, k + 1, k + 3 });
                }
            }
        }

        var mesh = new Mesh { hideFlags = HideFlags.DontSave, subMeshCount = 3 };
        mesh.SetVertices(v);
        for (int c = 0; c < 3; c++) mesh.SetTriangles(t[c], c);
        mesh.RecalculateNormals();
        GetComponent<MeshFilter>().sharedMesh = mesh;

        var mats = new Material[3];
        for (int c = 0; c < 3; c++)
        {
            ColorUtility.TryParseHtmlString(cores[c], out Color cor);
            mats[c] = new Material(Shader.Find("Standard")) { color = cor, hideFlags = HideFlags.DontSave };
        }
        GetComponent<MeshRenderer>().sharedMaterials = mats;
    }
}