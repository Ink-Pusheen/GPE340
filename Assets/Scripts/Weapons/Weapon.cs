using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class Weapon : MonoBehaviour
{
    [Header("Inverse Kinematics")]

    public Transform leftHand; //Position for the left hand
    public Transform rightHand; //Position for the right hand

    [Header("Unity Events")]

    public UnityEvent OnEquip;
    public UnityEvent OnUnequip;
    public UnityEvent OnPrimaryFireStart;
    public UnityEvent OnPrimaryFireEnd;
    public UnityEvent OnSecondaryFireStart;
    public UnityEvent OnSecondaryFireEnd;

    [Header("UI")]

    [Tooltip("Reference to the Weapon UI")]
    public GameObject weaponUI;

    [Tooltip("Sprite of the weapon to display")]
    public Sprite weaponSprite;

    [Tooltip("Display image of the weapon")]
    public Image weaponImageDisplay;


    public void Equip() { OnEquip.Invoke(); }

    public void UnEquip() { OnUnequip.Invoke(); }

    public void PrimaryFireStart() { OnPrimaryFireStart.Invoke(); }

    public void PrimaryFireEnd() { OnPrimaryFireEnd.Invoke(); }

    public void SecondaryFireStart() { OnSecondaryFireStart.Invoke(); }

    public void SecondaryFireEnd() { OnSecondaryFireEnd.Invoke(); }


    /// <summary>
    /// Enables the weapons UI child component
    /// </summary>
    public void EnableWeaponUI()
    {
        //Attempt to see if this is on the player
        Pawn owningPawn = GetComponentInParent<Pawn>();

        if (owningPawn != null)
        {
            if (owningPawn.identity == 0)
            {
                //This is the player, allow this to proceed
            }
            else return; //Don't proceed if this is an AI
        }

        weaponUI.SetActive(true);

        //Set the sprite if it hasn't been set already
        if (weaponImageDisplay.sprite == null)
        {
            weaponImageDisplay.sprite = weaponSprite;
        }
    }


    /// <summary>
    /// Disables the weapons UI child component
    /// </summary>
    public void DisableWeaponUI()
    {
        weaponUI.SetActive(false);
    }
}
