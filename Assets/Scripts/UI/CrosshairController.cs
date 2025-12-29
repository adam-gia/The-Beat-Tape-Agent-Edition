using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CrosshairController : MonoBehaviour
{
    public Transform target;
    public Transform circle;
    Camera maincamera;

    private void Start()
    {
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Confined;
        maincamera = Camera.main;
    }

    // Update is called once per frame
    void Update()
    {
        transform.position = maincamera.WorldToScreenPoint(target.position);
        circle.position = Vector3.MoveTowards(circle.position, transform.position, Time.deltaTime * 10000);
    }
}
