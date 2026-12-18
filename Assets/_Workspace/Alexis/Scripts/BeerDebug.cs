using UnityEngine;

public class BeerDebug : MonoBehaviour
{
    [SerializeField] private BeerHit trayManager;

    [Header("Debug Settings")]
    [SerializeField] private bool showDebug = true;

    private void OnGUI()
    {
        if (!showDebug || trayManager == null)
            return;

        GUILayout.BeginArea(new Rect(20, 20, 220, 180));

        GUILayout.BeginVertical("box");

        GUILayout.Label("BEER TRAY DEBUG");

        GUILayout.Label("Bières restantes : " + trayManager.GetBeerCount());

        if (GUILayout.Button("Spawn Beer", GUILayout.Height(40)))
        {
            trayManager.SpawnBeer();
        }

        if (GUILayout.Button("Eject Beer", GUILayout.Height(40)))
        {
            trayManager.EjectBeer(Vector3.right);
        }

        GUILayout.EndVertical();

        GUILayout.EndArea();
    }
}
