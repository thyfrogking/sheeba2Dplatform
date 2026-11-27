using UnityEngine;
using UnityEngine.UI;
public class display : MonoBehaviour

{

    public Text Healthvalue;
    public Text collectablevalue;
    public GameObject idk;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        playerMovement playerhealth = idk.GetComponent<playerMovement>();
        Healthvalue.text = playerhealth.Health.ToString();
        collectablevalue.text = playerhealth.collectables.ToString();
    }
}
