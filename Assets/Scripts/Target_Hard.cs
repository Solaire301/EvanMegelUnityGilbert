using UnityEngine;

public class Target_Hard : MonoBehaviour
{
    public GameObject cubePrefab; 
    public int cubesToSpawn = 3;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    [SerializeField] private int _targetValue = 1;
    private void OnCollisionEnter(Collision collision)
    {
        //if (collision.gameObject.name == "===Player===")
        if (collision.gameObject.GetComponent<Player_Collect>() != null)
        {

            //Destroy(collision.gameObject); //juste gameobject pour quil se pete lui
            collision.gameObject.GetComponent<Player_Collect>().UpdateScore(_targetValue);
            Destroy(gameObject);
        }
    }
}