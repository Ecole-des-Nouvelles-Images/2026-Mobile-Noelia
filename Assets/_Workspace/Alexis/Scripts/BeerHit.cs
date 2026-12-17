using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class BeerHit : MonoBehaviour
{
    [Header("Player Physics")]
    [SerializeField] private Rigidbody playerRb;
    
    [Header("Beer Prefab")]
    [SerializeField] private GameObject beerPrefab;
    [SerializeField] private Transform poolRoot;

    [Header("Beer Slots")]
    [SerializeField] private Transform[] outerSlots = new Transform[4];
    [SerializeField] private Transform[] innerSlots = new Transform[4];

    [Header("Ejection Physics")]
    [SerializeField] private float ejectionForce = 4f;
    [SerializeField] private float upwardForce = 2f;
    [SerializeField] private float torqueForce = 3f;
    [SerializeField] private float recycleDelay = 5f;

    // Beers currently occupying the slots
    private GameObject[] outerBeers = new GameObject[4];
    private GameObject[] innerBeers = new GameObject[4];

    // Object pooling
    private Stack<GameObject> beerPool = new Stack<GameObject>();

    // Alternating ejection positions
    private int outerEjectionIndex = 0;
    private int innerEjectionIndex = 0;

    private void Awake()
    {
        if (poolRoot == null)
            poolRoot = transform;
    }

    // =========================================
    // SPAWN BEER
    // =========================================

    public bool SpawnBeer()
    {
        // Find an available outer slot first
        int slotIndex = FindEmptySlot(outerBeers);

        if (slotIndex != -1)
        {
            PlaceBeer(slotIndex, outerSlots, outerBeers);
            return true;
        }

        // If outer slots are full, use inner slots
        slotIndex = FindEmptySlot(innerBeers);

        if (slotIndex != -1)
        {
            PlaceBeer(slotIndex, innerSlots, innerBeers);
            return true;
        }

        // No available slots
        return false;
    }

    private int FindEmptySlot(GameObject[] beers)
    {
        for (int i = 0; i < beers.Length; i++)
        {
            if (beers[i] == null)
                return i;
        }

        return -1;
    }

    private void PlaceBeer(
        int index,
        Transform[] slots,
        GameObject[] beers)
    {
        GameObject beer = GetPooledBeer();
        
        beer.transform.SetParent(slots[index]);
        beer.transform.localPosition = Vector3.zero;
        beer.transform.localRotation = Quaternion.identity;
        
        Rigidbody rb = beer.GetComponent<Rigidbody>();
        if (!rb.isKinematic)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.isKinematic = true;
        }

        beer.SetActive(true);

        beers[index] = beer;
    }

    // =========================================
    // OBJECT POOLING
    // =========================================

    private GameObject GetPooledBeer()
    {
        if (beerPool.Count > 0)
            return beerPool.Pop();

        GameObject beer = Instantiate(beerPrefab, poolRoot);
        beer.SetActive(false);

        return beer;
    }

    private void ReturnToPool(GameObject beer)
    {
        Rigidbody rb = beer.GetComponent<Rigidbody>();

        if (!rb.isKinematic)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.isKinematic = true;
        }

        beer.transform.SetParent(poolRoot);
        beer.transform.localPosition = Vector3.zero;
        beer.transform.localRotation = Quaternion.identity;

        beer.SetActive(false);

        beerPool.Push(beer);
    }

    // =========================================
    // EJECT BEER
    // =========================================

    public bool EjectBeer(Vector3 hitDirection)
    {
        GameObject beer = null;

        // Outer beers have priority
        beer = GetNextBeer(outerBeers, ref outerEjectionIndex);

        // If no outer beer remains, use inner beers
        if (beer == null)
            beer = GetNextBeer(innerBeers, ref innerEjectionIndex);

        if (beer == null)
            return false;

        // Detach beer from its slot
        beer.transform.SetParent(null);

        Rigidbody rb = beer.GetComponent<Rigidbody>();

        // Enable physics first
        rb.isKinematic = false;

        // Reset velocities
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        // Apply impulse
        Vector3 force =
            hitDirection.normalized * ejectionForce
            + Vector3.up * upwardForce;

        rb.AddForce(force, ForceMode.Impulse);
        if (playerRb != null)
        {
            rb.linearVelocity += playerRb.linearVelocity;
        }

        // Apply random rotation
        rb.AddTorque(
            Random.insideUnitSphere * torqueForce,
            ForceMode.Impulse
        );
        ParticleSystem liquidParticles = beer.GetComponentInChildren<ParticleSystem>();

        if (liquidParticles != null)
            liquidParticles.Play();

        // Return beer to pool after some time
        StartCoroutine(RecycleBeer(beer));

        return true;
    }

    private GameObject GetNextBeer(
        GameObject[] beers,
        ref int ejectionIndex)
    {
        for (int i = 0; i < beers.Length; i++)
        {
            int index = (ejectionIndex + i) % beers.Length;

            if (beers[index] != null)
            {
                GameObject beer = beers[index];

                // Free the slot immediately
                beers[index] = null;

                // Next ejection starts at the next position
                ejectionIndex = (index + 1) % beers.Length;

                return beer;
            }
        }

        return null;
    }

    private IEnumerator RecycleBeer(GameObject beer)
    {
        yield return new WaitForSeconds(recycleDelay);

        ReturnToPool(beer);
    }

    // =========================================
    // USEFUL INFORMATION
    // =========================================

    public int GetBeerCount()
    {
        int count = 0;

        foreach (GameObject beer in outerBeers)
            if (beer != null) count++;

        foreach (GameObject beer in innerBeers)
            if (beer != null) count++;

        return count;
    }

    public bool IsTrayFull()
    {
        return GetBeerCount() == 8;
    }
}

