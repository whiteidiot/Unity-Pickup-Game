using UnityEngine;

public class ItemPickup : MonoBehaviour
{

   private void
OnTriggerEnter(Collider other)
   {
     if(other.CompareTag("Player"))
     {
        GameManager gameManager = FindAnyObjectByType<GameManager>();
        
        gameManager.AddScore();
        Destroy(gameObject);
     }
   }
}
