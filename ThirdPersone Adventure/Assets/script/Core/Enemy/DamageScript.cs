using UnityEngine;

public class DamageScript : MonoBehaviour
{
  public int damageCount = 10;

  private void OnCollisionEnter(Collision collision)
  {
    PlayerManager.TakeDamage(damageCount);
  }
}
