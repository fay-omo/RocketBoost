using UnityEngine;

public class landingScript : MonoBehaviour
{
    void Start()
    {
        
    }

    void Update()
    {
        
    }

     private void OnCollisionEnter(Collision other)
    {
        switch (other.gameObject.tag)
        {
            case "Player":
                GetComponent<Oscillator>().enabled = false;
                break;
            default:
                break;
        }        
    }
}
