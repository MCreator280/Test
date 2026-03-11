using UnityEngine;

public class SpawnerScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public Transform T;
    public BulletScript BulletPrefab;
    public GhostScript Ghost;
    
    public float Timer = 0.0f;
    public float TimerLimit = 2.0f;
    
    public int Generator = 0;

    void Start()
    {
                
    }

    // Update is called once per frame
    void Update()
    {

        int ranGen = Random.Range(0,10);

        AttackGen();

        float ranY = Random.Range (-4,4);

        Timer += Time.deltaTime; 

        if (Timer >= TimerLimit)
        {
           Instantiate(BulletPrefab,T.position + new Vector3 (0.7f,0,0),Quaternion.identity);
           Timer = 0.0f;
           T.position = new Vector3 (-4.51f, Ghost.transform.position.y ,0);
           BulletPrefab.speedX = 5;
           BulletPrefab.speedY = 5;
        }
    }

    public void AttackGen()
    {
        int ranGen = Random.Range(0,4);
        Generator = ranGen;
    }

    //public void Attack1()
    //{
        //float ranY = Random.Range (-4,4);

        //Timer += Time.deltaTime; 

        //if (Timer >= TimerLimit)
        //{
           //Instantiate(BulletPrefab,T.position + new Vector3 (0.7f,0,0),Quaternion.identity);
           //Timer = 0.0f;
           //T.position = new Vector3 (-4.51f, Ghost.transform.position.y ,0);
        //}
    //}
    
}
