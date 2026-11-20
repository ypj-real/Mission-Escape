using UnityEngine;

// Damages the player while they touch the trigger (with a cooldown between hits).
[RequireComponent(typeof(Collider))]
public class Hazard : MonoBehaviour
{
    public int damage = 10;
    public float damageInterval = 1f;

    float nextDamageTime;

    void Reset()
    {
        GetComponent<Collider>().isTrigger = true;
    }

    void OnTriggerStay(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        if (Time.time < nextDamageTime) return;
        nextDamageTime = Time.time + damageInterval;
        if (GameManager.Instance != null) GameManager.Instance.TakeDamage(damage);
    }
}
