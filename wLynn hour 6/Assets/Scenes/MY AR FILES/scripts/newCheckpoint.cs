using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class newCheckpoint : MonoBehaviour
{
    // Start is called before the first frame update

    public GameManager manager;
    public GameObject checkpointObj;
    public string playerTag = "Player";
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == playerTag)
        {

            manager.spawnPoint = checkpointObj.transform;

        }
    }
}
