using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NewBehaviourScript : MonoBehaviour
{
    public int somo = 1;
    string uiui = "mumimumi";
    public  float speed = 9;
    public Rigidbody rb ;
    public Vector2 inputcon;
    // Start is called before the first frame update
    void Start()
    {
        Debug.Log(somo);
        
        Debug.Log (uiui);
    }

    // Update is called once per frame
    void Update()
    {
        if (somo == 1)
        {
            Debug.Log(uiui);
        }
        else if (somo == 2)
        {
            Debug.Log("osom");

        }
        else if (somo == 3)
        {
            Debug . Log (speed);
        }
        inputcon = Input.GetAxis("Horizontal");


    }
}
