using UnityEngine;
using TMPro;

public class BossScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    
    public int Health = 3;
    
    public TextMeshPro Text;

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
         Text.text = "Boss: " + Health;

    

    }
}
