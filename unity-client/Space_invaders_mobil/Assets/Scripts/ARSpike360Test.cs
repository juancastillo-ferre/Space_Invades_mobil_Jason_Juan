using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class ARSpike360Test : MonoBehaviour
{
    [Header("Configuració de la Prova 360°")]
    [Tooltip("Distància en metres des de l'origen fins als cubs de referència")]
    public float distance = 2.0f;

    [Tooltip("Mida dels cubs de referència en metres")]
    public float cubeScale = 0.25f;

    private float deltaTime = 0.0f;
    private GUIStyle hudStyle;

    // Start is called before the first frame update
    void Start()
    {
        Spawn360References();
        SetupHUDStyle();
    }

    // Update is called once per frame
    void Update()
    {
        // Càlcul suavitzat del temps entre fotogrames per als FPS
        deltaTime += (Time.unscaledDeltaTime - deltaTime) * 0.1f;
    }

    private void Spawn360References()
    {
        // Definim els 4 punts cardinals relatius a l'origen (0,0,0)
        Vector3[] directions = {
            Vector3.forward, // 0° (Nord - Davant)
            Vector3.right,   // 90° (Est - Dreta)
            Vector3.back,    // 180° (Sud - Darrere)
            Vector3.left     // 270° (Oest - Esquerra)
        };

        Color[] colors = {
            Color.red,       // Nord = Vermell
            Color.green,     // Est = Verd
            Color.blue,      // Sud = Blau
            Color.yellow     // Oest = Groc
        };

        string[] labels = { "NORD (0°)", "EST (90°)", "SUD (180°)", "OEST (270°)" };

        GameObject container = new GameObject("360_Reference_Markers");

        for (int i = 0; i < directions.Length; i++)
        {
            GameObject marker = GameObject.CreatePrimitive(PrimitiveType.Cube);
            marker.name = labels[i];
            marker.transform.SetParent(container.transform);
            marker.transform.position = directions[i] * distance;
            marker.transform.localScale = Vector3.one * cubeScale;

            // Assignem color (compatible tant amb Built-in com amb URP)
            Renderer rend = marker.GetComponent<Renderer>();
            if (rend != null)
            {
                rend.material.color = colors[i];
            }
        }
    }

    private void SetupHUDStyle()
    {
        hudStyle = new GUIStyle();
        hudStyle.fontSize = 36;
        hudStyle.fontStyle = FontStyle.Bold;
        hudStyle.normal.textColor = Color.white;
    }

    void OnGUI()
    {
        // Càlcul de FPS
        float fps = 1.0f / deltaTime;

        // Obtenció de l'estat d'ARSession
        ARSessionState sessionState = ARSession.state;
        NotTrackingReason notTrackingReason = ARSession.notTrackingReason;

        // Dibuixem un fons semitransparent per llegir bé les dades
        GUI.Box(new Rect(20, 40, 680, 210), "");

        // Mostrem les mètriques a pantalla
        GUI.Label(new Rect(40, 55, 640, 50), $"FPS: {fps:0.} ({deltaTime * 1000.0f:0.0} ms)", hudStyle);
        GUI.Label(new Rect(40, 115, 640, 50), $"AR State: {sessionState}", hudStyle);

        if (sessionState != ARSessionState.SessionTracking)
        {
            hudStyle.normal.textColor = Color.yellow;
            GUI.Label(new Rect(40, 175, 640, 50), $"Motiu: {notTrackingReason}", hudStyle);
            hudStyle.normal.textColor = Color.white;
        }
        else
        {
            hudStyle.normal.textColor = Color.green;
            GUI.Label(new Rect(40, 175, 640, 50), "Tracking 360° ACTIU", hudStyle);
            hudStyle.normal.textColor = Color.white;
        }
    }
}
