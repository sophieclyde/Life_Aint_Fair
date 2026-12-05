using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class DetectIdle : MonoBehaviour
{
    float timestamp;
    [SerializeField]
    float idleTime = 15f;
    bool firstUpdate = true;
    // Start is called before the first frame update
    void OnEnable()
    {
        timestamp = Time.time + idleTime;
    }

    // Update is called once per frame
    void Update()
    {
        if ( Input.anyKey || firstUpdate)
        {
            timestamp = Time.time + idleTime;
            firstUpdate = false;
        }
        else if (Time.time > timestamp) 
        {
            UnityEngine.SceneManagement.SceneManager.LoadScene(0);
        }
    }
}
