using UnityEngine;

public class deflectbullet : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public GhostScript Ghost;
    public BossScript Boss;


    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
         if (other.gameObject.name == "Ghost" && other.transform.localScale.x > 0.45f)
        {
            Destroy(gameObject); 
            Boss.Health --;
        }

    }
        

            

}
