using UnityEngine;
using System.Collections.Generic;

public class GeneratorTest : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform _player;
    [SerializeField] private Transform _nextSpawnPoint;

    [Header("Platform Settings")]
    [SerializeField] private List<GameObject> _platformPrefabs;
    [SerializeField] private int _initialPlatforms = 2;

    [Header("Generation Settings")]
    [SerializeField] private float _generationDistance = 25f;
    [SerializeField] private float _cleanupDistance = 50f;
    
    [Header("Lightmap Settings")]
    [SerializeField] private GameObject _bakedTemplate;

    // Liste des portions générées
    private List<GameObject> _generatedPlatforms = new List<GameObject>();

    // Indique si le générateur est correctement configuré
    private bool _isReady;


    private void Start()
    {
        // Vérifie les références nécessaires
        if (_player == null || _nextSpawnPoint == null)
        {
            Debug.LogError("CityGenerator : référence manquante !");
            return;
        }

        if (_platformPrefabs == null || _platformPrefabs.Count == 0)
        {
            Debug.LogError("CityGenerator : aucun prefab de terrain assigné !");
            return;
        }
        _isReady = true;

        // Génère les premières portions de terrain
        for (int i = 0; i < _initialPlatforms; i++)
        {
            if (!GeneratePlatform())
                break;
        }
    }


    private void Update()
    {
        if (!_isReady)
            return;

        // Calcule la distance entre le joueur et le prochain point de génération
        float distanceToSpawn = Vector3.Dot(_nextSpawnPoint.position - _player.position, _nextSpawnPoint.forward);

        // Génère du terrain lorsque le joueur approche du prochain point
        while (distanceToSpawn <= _generationDistance)
        {
            if (!GeneratePlatform())
                break;
            
            distanceToSpawn = Vector3.Dot(_nextSpawnPoint.position - _player.position, _nextSpawnPoint.forward);
        }

        RemoveOldPlatforms();
    }


    private bool GeneratePlatform()
    {
        // Choisit un prefab aléatoire
        GameObject randomPlatform = _platformPrefabs[Random.Range(0, _platformPrefabs.Count)];

        if (randomPlatform == null)
        {
            Debug.LogError("CityGenerator : un prefab est manquant !");
            return false;
        }

        // Instancie la nouvelle portion au prochain point de génération
        GameObject newPlatform = Instantiate(randomPlatform, _nextSpawnPoint.position, _nextSpawnPoint.rotation);
        ApplyLightmaps(newPlatform);
        Renderer[] renderers = newPlatform.GetComponentsInChildren<Renderer>(true);

        foreach (Renderer r in renderers)
        {
            Debug.Log(
                $"{r.name} | Lightmap Index: {r.lightmapIndex} | " +
                $"Scale Offset: {r.lightmapScaleOffset}"
            );
        }

        // Récupère le point de sortie de la nouvelle portion
        Transform endPoint = newPlatform.transform.Find("EndPoint");

        if (endPoint == null)
        {
            Debug.LogError("CityGenerator : le prefab doit posséder un enfant nommé EndPoint !");

            Destroy(newPlatform);
            return false;
        }

        // Enregistre la portion générée
        _generatedPlatforms.Add(newPlatform);

        // Le prochain terrain sera généré à partir de cette sortie
        _nextSpawnPoint = endPoint;

        return true;
    }


    private void RemoveOldPlatforms()
    {
        // Vérifie les portions générées les plus anciennes
        while (_generatedPlatforms.Count > 0)
        {
            GameObject oldestPlatform = _generatedPlatforms[0];

            Transform endPoint = oldestPlatform.transform.Find("EndPoint");

            if (endPoint == null)
            {
                _generatedPlatforms.RemoveAt(0);
                continue;
            }

            // Vérifie si le joueur a suffisamment dépassé cette portion
            float distanceBehind = Vector3.Dot(_player.position - endPoint.position, endPoint.forward);

            if (distanceBehind <= _cleanupDistance)
                break;

            // Supprime la portion devenue inutile
            Destroy(oldestPlatform);
            _generatedPlatforms.RemoveAt(0);
        }
    }
    
    private void ApplyLightmaps(GameObject instance)
    {
        Renderer[] sourceRenderers =
            _bakedTemplate.GetComponentsInChildren<Renderer>(true);

        Renderer[] targetRenderers =
            instance.GetComponentsInChildren<Renderer>(true);

        if (sourceRenderers.Length != targetRenderers.Length)
        {
            Debug.LogError("Les Renderers des chunks ne correspondent pas !");
            return;
        }

        for (int i = 0; i < sourceRenderers.Length; i++)
        {
            targetRenderers[i].lightmapIndex =
                sourceRenderers[i].lightmapIndex;

            targetRenderers[i].lightmapScaleOffset =
                sourceRenderers[i].lightmapScaleOffset;
        }
    }
}
