using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class bulletControl : MonoBehaviour
{
    public float bulletSpeed = 10f;
    public float bulletMaxDis = 30f;
    public float bulletDisCur = 0f;
    public GameObject parentObj;
    // Start is called before the first frame update
    void Start()
    {
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        transform.Translate(Vector3.forward * bulletSpeed * Time.deltaTime);
        bulletDisCur = Vector3.Distance(transform.position, parentObj.transform.position);
        if(bulletDisCur >= bulletMaxDis)
        {

            this.transform.localPosition = new Vector3(0, 0, 0);

        }
    }
}
