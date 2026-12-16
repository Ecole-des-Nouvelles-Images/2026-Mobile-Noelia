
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
    [SerializeField] private int _poolSizePerPrefab = 2;

    [Header("Generation Settings")]
    [SerializeField] private float _generationDistance = 25f;
    [SerializeField] private float _cleanupDistance = 50f;

    private List<GameObject> _generatedPlatforms = new List<GameObject>();
    private List<GameObject> _validPlatformPrefabs = new List<GameObject>();

    private Dictionary<GameObject, Queue<GameObject>> _platformPool = new Dictionary<GameObject, Queue<GameObject>>();

    private Dictionary<GameObject, GameObject> _platformPrefabByInstance = new Dictionary<GameObject, GameObject>();

    private bool _isReady;

    private void Start()
    {
        if (!IsReady())
            return;

        InitializePool();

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

        GeneratePlatformsAhead();
        RemoveOldPlatforms();
    }
    
    private bool IsReady()
    {
        if (_player == null || _nextSpawnPoint == null)
            return false;

        if (_platformPrefabs == null || _platformPrefabs.Count == 0)
            return false;

        return true;
    }
    
    private void InitializePool()
    {
        foreach (GameObject prefab in _platformPrefabs)
        {
            if (prefab == null)
            {
                continue;
            }

            if (prefab.transform.Find("EndPoint") == null)
            {
                continue;
            }

            if (_platformPool.ContainsKey(prefab))
                continue;

            _validPlatformPrefabs.Add(prefab);
            _platformPool.Add(prefab, new Queue<GameObject>());

            for (int i = 0; i < _poolSizePerPrefab; i++)
            {
                GameObject platform = Instantiate(prefab);

                platform.SetActive(false);

                _platformPrefabByInstance.Add(platform, prefab);
                _platformPool[prefab].Enqueue(platform);
            }
        }

        if (_validPlatformPrefabs.Count == 0)
            Debug.LogError("Generator : aucun prefab valide !");
    }
    
    private void GeneratePlatformsAhead()
    {
        float distanceToSpawn = Vector3.Dot(_nextSpawnPoint.position - _player.position, _nextSpawnPoint.forward);

        while (distanceToSpawn <= _generationDistance)
        {
            if (!GeneratePlatform())
                break;

            distanceToSpawn = Vector3.Dot(_nextSpawnPoint.position - _player.position, _nextSpawnPoint.forward);
        }
    }
    
    private bool GeneratePlatform()
    {
        if (_validPlatformPrefabs.Count == 0)
            return false;

        GameObject randomPrefab = _validPlatformPrefabs[Random.Range(0, _validPlatformPrefabs.Count)];
        GameObject newPlatform = GetPlatformFromPool(randomPrefab);

        if (newPlatform == null)
            return false;

        newPlatform.transform.position = _nextSpawnPoint.position;
        newPlatform.transform.rotation = _nextSpawnPoint.rotation;

        newPlatform.SetActive(true);

        Transform endPoint = newPlatform.transform.Find("EndPoint");

        _generatedPlatforms.Add(newPlatform);
        _nextSpawnPoint = endPoint;

        return true;
    }
    
    private GameObject GetPlatformFromPool(GameObject prefab)
    {
        Queue<GameObject> pool = _platformPool[prefab];

        if (pool.Count > 0)
            return pool.Dequeue();

        GameObject platform = Instantiate(prefab);

        _platformPrefabByInstance.Add(platform, prefab);

        return platform;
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
                ReturnPlatformToPool(oldestPlatform);
                continue;
            }

            float distanceBehind = Vector3.Dot(_player.position - endPoint.position, endPoint.forward);

            if (distanceBehind <= _cleanupDistance)
                break;

            ReturnPlatformToPool(oldestPlatform);
            _generatedPlatforms.RemoveAt(0);
        }
    }
    
    private void ReturnPlatformToPool(GameObject platform)
    {
        platform.SetActive(false);

        GameObject prefab = _platformPrefabByInstance[platform];

        _platformPool[prefab].Enqueue(platform);
    }
}