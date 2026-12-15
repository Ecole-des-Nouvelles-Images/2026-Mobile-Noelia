using System.Collections.Generic;
using UnityEngine;

public class Generator : MonoBehaviour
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
    
    private List<GameObject> _generatedPlatforms = new List<GameObject>();
    
    private bool _isReady;


    private void Start()
    {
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
        GameObject randomPlatform = _platformPrefabs[Random.Range(0, _platformPrefabs.Count)];

        if (randomPlatform == null)
        {
            Debug.LogError("CityGenerator : un prefab est manquant !");
            return false;
        }
        
        GameObject newPlatform = Instantiate(randomPlatform, _nextSpawnPoint.position, _nextSpawnPoint.rotation);
        
        Transform endPoint = newPlatform.transform.Find("EndPoint");

        if (endPoint == null)
        {
            Debug.LogError("CityGenerator : le prefab doit posséder un enfant nommé EndPoint !");

            Destroy(newPlatform);
            return false;
        }
        
        _generatedPlatforms.Add(newPlatform);
        
        _nextSpawnPoint = endPoint;

        return true;
    }


    private void RemoveOldPlatforms()
    {
        while (_generatedPlatforms.Count > 0)
        {
            GameObject oldestPlatform = _generatedPlatforms[0];

            Transform endPoint = oldestPlatform.transform.Find("EndPoint");

            if (endPoint == null)
            {
                _generatedPlatforms.RemoveAt(0);
                continue;
            }
            
            float distanceBehind = Vector3.Dot(_player.position - endPoint.position, endPoint.forward);

            if (distanceBehind <= _cleanupDistance)
                break;
            
            Destroy(oldestPlatform);
            _generatedPlatforms.RemoveAt(0);
        }
    }
}