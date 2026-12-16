using UnityEngine;

public class Hazard_Spikes : MonoBehaviour
{
    [Header("Booleans")]

    [Tooltip("Are the spikes currently active?")]
    public bool bSpikesActive;

    [Tooltip("Should the spikes timer be running?")]
    public bool bRunSpikeTimer;


    [Header("Attributes")]

    [Tooltip("Activation time of the spikes")]
    public float spikeActivationTime;

    [Tooltip("Spike lingering time")]
    public float spikeLingerTime;

    [Tooltip("Time when the spikes timer was started")]
    public float lastTriggerStartTime;


    [Header("References")]

    [Tooltip("Reference to the spikes Gameobject")]
    public GameObject spikes;



    // Update is called once per frame
    void Update()
    {
        // Is the timer running yet?
        if (bRunSpikeTimer)
        {
            // Check if it's time for the spikes to initiate
            if (Time.time > lastTriggerStartTime + spikeActivationTime)
            {
                if (!bSpikesActive)
                {
                    bSpikesActive = true; // Make the spikes active

                    //Enhance the spikes
                    spikes.transform.localScale = new Vector3(1, 4, 1);
                }
                else
                {
                    if (Time.time > lastTriggerStartTime + spikeLingerTime)
                    {
                        bSpikesActive = false; // Make the spikes no longer active

                        bRunSpikeTimer = false; // Stop the spike timer

                        //Reset the spikes to their original state
                        spikes.transform.localScale = Vector3.one;
                    }
                }
            }
        }
    }


    private void OnTriggerEnter(Collider other)
    {
        // Grab the pawn component to see if it is a player or enemy
        Pawn hitPawn = other.GetComponent<Pawn>();

        // Null check
        if (hitPawn is not null && !bRunSpikeTimer)
        {
            // Set the last time interval
            lastTriggerStartTime = Time.time;

            // Initiate the spike start
            bRunSpikeTimer = true;
        }
    }
}
