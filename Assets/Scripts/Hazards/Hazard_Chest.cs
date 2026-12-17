using UnityEngine;
using UnityEngine.Events;

public class Hazard_Chest : MonoBehaviour
{

    [Header("Timer attributes")]

    [Tooltip("Is the chest opened?")]
    public bool bOpen;

    [Tooltip("Time when the chest was opened")]
    public float lastOpenTime;

    [Tooltip("Chest refill interval")]
    public float refillInterval;


    [Header("Drops")]

    [Tooltip("Array of items that can drop")]
    public GameObject[] loot;

    [Tooltip("Loot odds")]
    public int[] odds;

    [Tooltip("Where loot will spawn")]
    public GameObject spawnPos;

    [Tooltip("Lid of the chest")]
    public GameObject chestLid;


    [Tooltip("Run Binary")]
    public bool bRunBinaryDrop;


    [Header("Events")]

    [Tooltip("Event to trigger when the chest is opened")]
    public UnityEvent onChestOpen;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        // Run the timer if the chest is open
        if (bOpen)
        {
            // Check if enough time has passed for the chest to  reset
            if (Time.time > lastOpenTime + refillInterval)
            {
                bOpen = false; // This chest is no longer open

                chestLid.transform.localRotation = Quaternion.identity; // Reset the lid rotation
            }
        }
    }

    /// <summary>
    /// Open the chest and drop an item
    /// </summary>
    private void OpenChest()
    {
        // Trigger the on open chest event
        onChestOpen.Invoke();

        //Open the lid
        chestLid.transform.localRotation = Quaternion.Euler(-115f, 0f, 0f);

        //Accumulate the odds
        int totalOdds = 0;

        for (int odd = 0; odd < odds.Length; odd++)
        {
            totalOdds += odds[odd];
        }

        // Create a random number between 0 and the total odds
        int randomValue = Random.Range(0, totalOdds);

        // Get the accumulated odds density
        int[] AccumulatiedDensity = new int[odds.Length];

        int oddDensity = 0;

        for (int odd = 0; odd < odds.Length; odd++)
        {
            //Increment the odds Density by the current cell
            oddDensity += odds[odd];

            // Assign the value to the accumulated density array
            AccumulatiedDensity[odd] = oddDensity;
        }

        // Find the object for the chest to drop
        GameObject itemToDrop = null;

        if(!bRunBinaryDrop) itemToDrop = BasicDroppedLoot(AccumulatiedDensity, randomValue);

        else if(bRunBinaryDrop) itemToDrop = BinaryDroppedLoot(AccumulatiedDensity, randomValue);

        Debug.Log(itemToDrop); //Testing line

        // Spawn the item in front of the chest
        Instantiate(itemToDrop, spawnPos.transform.position, Quaternion.identity, spawnPos.transform);
    }

    /// <summary>
    /// Find the item the chest will drop
    /// </summary>
    /// <param name="indexValue"> The created odds chance </param>
    /// <returns></returns>
    private GameObject BasicDroppedLoot(int[] AccumulatedDensity, int indexValue)
    {
        

        // Create a gameobject ref
        GameObject spawnedItem = null;

        for (int item = 0; item < loot.Length; item++)
        {
            if (indexValue < AccumulatedDensity[item])
            {
                spawnedItem = loot[item];

                break;
            }

            else continue;
        }

        return spawnedItem; // Return the assigned item
    }


    /// <summary>
    /// Find and return the item utilizing a binary search
    /// </summary>
    /// <param name="oddArray"> Array of organized odds to compare </param>
    /// <param name="randNumber"> Value of the randomized number before this was called </param>
    /// <returns></returns>
    private GameObject BinaryDroppedLoot(int[] oddArray, int randNumber)
    {
        // The index of the sought out item
        int itemIndex = System.Array.BinarySearch(oddArray, randNumber);

        // Ensure the index isn't less than 0, flip the bits if so
        if (itemIndex < 0)
        {
            // Bitwise flip finds the one index higher [Signified by the hyphen]
            itemIndex = ~itemIndex;
        }

        // Return the appropriate item
        return loot[itemIndex];
    }


    private void OnTriggerEnter(Collider other)
    {
        // Try to grab the pawn component, if null, return
        Pawn hitPawn = other.GetComponent<Pawn>();

        if (hitPawn == null) return;

        // Ensure the chest isn't opened yet
        if (!bOpen)
        {
            lastOpenTime = Time.time; // Set the last open time

            bOpen = true; // Signify this has been opened

            //Call to open the chest and drop an item
            OpenChest();
        }

    }
}
