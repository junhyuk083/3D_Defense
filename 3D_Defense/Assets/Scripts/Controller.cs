using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Controlor : MonoBehaviour
{

    public int Speed;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        // 오브젝트 움직임 WASD
        Vector3 Movement = Vector3.zero;

        if (Input.GetKey(KeyCode.W)) 
            Movement += Vector3.forward;
        if (Input.GetKey(KeyCode.A))
            Movement += Vector3.left;
        if (Input.GetKey(KeyCode.S))
            Movement += Vector3.back;
        if (Input.GetKey(KeyCode.D))
            Movement += Vector3.right;

        transform.position += Movement * Speed * Time.deltaTime; 
    }
}
