using System.Collections;
using System.Collections.Generic;
using UnityEditor.Timeline;
using UnityEngine;

public class faller : MonoBehaviour
{

    public GameObject platform;
    public GameObject originPoint;
    public string playerTag = "Player";
    public bool moveDown = false;
    public float moveSpeed = 20f;

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if(moveDown == true)
        {
            transform.Translate(Vector3.down * moveSpeed * Time.deltaTime);
        }
        else
        {

            platform.transform.position = originPoint.transform.position;

        }
    }

    public void OnTriggerEnter(Collider other)
    {
        if (other.tag == playerTag)
        {

            moveDown = true;
        }
    }

    public void OnTriggerExit(Collider other)
    {
        if (other.tag == playerTag)
        {

            moveDown = false;
        }
    }

}
