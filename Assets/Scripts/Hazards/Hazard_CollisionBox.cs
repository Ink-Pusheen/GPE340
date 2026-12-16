using UnityEngine;

public class Hazard_CollisionBox : MonoBehaviour
{
    [Header("Damage to deal")]
    public float damage;


    private void OnCollisionEnter(Collision collision)
    {
        // Grab the pawn component to see if its a player or enemy
        Pawn hitPawn = collision.gameObject.GetComponent<Pawn>();

        // Null check
        if (hitPawn is not null)
        {
            // Attempt to grab the health component of the player
            Health hp = hitPawn.gameObject.GetComponent<Health>();

            // Null check
            if (hp is not null)
            {
                hp.TakeDamage(damage); // Deal the damage assigned
            }
        }
    }
}
