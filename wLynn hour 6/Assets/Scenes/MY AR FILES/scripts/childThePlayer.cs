using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class childThePlayer : MonoBehaviour
{
    public string playerTag = "Player";
    public faller fallCheck;
    public GameObject parent;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    private void OnTriggerEnter(Collider other)
    {
        //if the object it touches is tagged player, make it a child object of self
        if(other.tag == playerTag)
        {

            other.transform.SetParent(parent.transform);
            if (fallCheck != null)
            {

                fallCheck.moveDown = true;

            }

        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.tag == playerTag)
        {
            //if that object is a plyar and leaves, remove it from child zone
            other.transform.SetParent(null);

            if (fallCheck != null)
            {

                fallCheck.moveDown = false ;

            }


        }
    }
}
