using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class aim: MonoBehaviour
{
    Camera maincamera;

    public LayerMask aimPlane;

    private void Start()
    {
        maincamera = Camera.main;
    }
    void LateUpdate()
    {
        //transform.position = maincamera.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y, 5));
        Ray ray = maincamera.ScreenPointToRay(Input.mousePosition);

        if (Physics.Raycast(ray, out RaycastHit hitinfo, maxDistance: 300f, aimPlane))
        {
            var target = hitinfo.point;
            target.y = 1.5f;

           // transform.position = Vector3.MoveTowards(transform.position, target, Time.deltaTime * 5000);
            if(Time.timeScale != 0)            
                transform.position = target;
        }

    }
   
}
