using System.Collections;
using System.Collections.Generic;
using UnityEditor.UI;
using UnityEngine;

public class orbiting : MonoBehaviour
{

    public float rotateSpeed = 5f;
    public GameObject centerPoint;
    public bool rotateX = false;
    public bool rotateY = false;
    public bool rotateZ = false;
    public float startPosX = 5f;
    // Start is called before the first frame update
    void Start()
    {
        this.transform.localPosition = new Vector3 (startPosX, 0, 0);
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        //rotate this object around that center object on the y axis at that speed
        if(rotateY)
            transform.RotateAround(centerPoint.transform.position, new Vector3(0, 1, 0), rotateSpeed * Time.deltaTime);
    
        if(rotateX)
            transform.RotateAround(centerPoint.transform.position, new Vector3(1, 0, 0), rotateSpeed * Time.deltaTime);

        if(rotateZ)
            transform.RotateAround(centerPoint.transform.position, new Vector3(0, 0, 1), rotateSpeed * Time.deltaTime);

        //make sure the objects rotation does not change but it will orbit a point still
        transform.localRotation = Quaternion.identity;
    }
}
