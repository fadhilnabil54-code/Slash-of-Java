using UnityEngine;

[CreateAssetMenu(fileName = "PlayerData", menuName = "Scriptable Objects/PlayerData")]
public class PlayerData : ScriptableObject
{
    [Header("Movement")]
    public float moveSpeed = 5f;
    public float jumpForce = 5f;

    [Header("Dash")]
    public float dashPower = 10f;
    public float dashDuration = 0.2f;
    public float dashCooldown = 1f;
    public int dashStamina = 10;

    [Header("Stamina")]
    public int maxStamina = 100;
    public float staminaRegeneration = 2f;
}
