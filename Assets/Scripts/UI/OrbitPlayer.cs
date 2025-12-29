using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OrbitPlayer : MonoBehaviour
{
    [SerializeField] float speed = 3;

    Vector3 rotation;

    void Start()
    {
        rotation.y = 180;
    }

    
    void Update()
    {
        rotation.y -= speed;
                
        Quaternion QT = Quaternion.Euler(rotation.x, rotation.y, rotation.z);

        transform.rotation = Quaternion.Lerp(transform.rotation, QT, Time.deltaTime * 10);
        //transform.Rotate(0, speed * Time.deltaTime, 0);
    }
}
