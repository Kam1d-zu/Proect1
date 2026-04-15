using UnityEngine;

public class CapsuleInteractio : MonoBehaviour
{
    public int damageCount = 10;
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Sword"))
        {
            PlayerManager.TakeDamage(damageCount);
        }
    }
}