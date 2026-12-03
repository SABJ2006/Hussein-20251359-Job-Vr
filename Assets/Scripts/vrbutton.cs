using System;
using UnityEngine;
using UnityEngine.Events;

public class vrbutton : MonoBehaviour
{

    public GameObject top;
    public UnityEvent onpress;
    public UnityEvent onrlease;
    public GameObject prefab;
    public bool isactive;
    public Material active;
    public Material notactive;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        onpress .Invoke();
        top.transform.localPosition = Vector3.zero;
        isactive =   !isactive;
        if (isactive) 
        {
            top.GetComponent<Renderer>().material = active;
        }
        else
            {
            top.GetComponent<Renderer>().material = notactive;
            }
    }
    
    private void OnTriggerExit(Collider other)
    {
        onrlease .Invoke();
        top.transform.localPosition = new Vector3(0,0.00f,0);
    }
}
