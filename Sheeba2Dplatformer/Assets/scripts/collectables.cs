using Unity.VisualScripting;
using UnityEngine;
using static UnityEngine.RuleTile.TilingRuleOutput;

public class collectables : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

    }


    private void OnTriggerEnter2D(Collider2D collision)
    {
      
        if (collision.CompareTag("Player"))
        {
            playerMovement playerhealth = collision.gameObject.GetComponent<playerMovement>();
            playerhealth.collectables += 1;
            Debug.Log("coins");

            Destroy(gameObject);
            
        }
    }
    
}
