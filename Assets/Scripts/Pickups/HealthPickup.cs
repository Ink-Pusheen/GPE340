using UnityEngine;

public class HealthPickup : MonoBehaviour
{
    [Header("Heal Amount")]
    public float healAmount;

    private void OnCollisionEnter(Collision collision)
    {
        // Try and grab the pawn component
        Pawn hitPawn = collision.gameObject.GetComponent<Pawn>();

        // Null check
        if (hitPawn is not null)
        {
            // Grab the health component
            Health pawnHp = hitPawn.gameObject.GetComponent<Health>();

            // Null check
            if (pawnHp is not null)
            {
                //Return if the hp is already maxed
                if (pawnHp.currentHealth >= pawnHp.maxHealth) return;

                // Heal the allocated amount of health
                pawnHp.Heal(healAmount);

                // Destroy the heal orb
                Destroy(gameObject);
            }
        }
    }
}
