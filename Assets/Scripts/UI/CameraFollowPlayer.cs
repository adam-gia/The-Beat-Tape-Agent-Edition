using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FollowPlayer : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private float smoothTime;
    public Vector3 offset;
    private Vector3 cameraOffset;
    private Vector3 backCameraOffset;
    private Vector3 currentVelocity = Vector3.zero;
    private Vector3 playerPosition;

    private void Awake()
    {
        //QualitySettings.vSyncCount = 1;
        transform.position = player.position + offset;
        cameraOffset = transform.position - player.position;
        backCameraOffset = new Vector3(offset.x, offset.y, -offset.z);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.C))
        {
            transform.Rotate(0, 180f, 0, Space.World);
            cameraOffset = backCameraOffset;
        }
        if (Input.GetKeyUp(KeyCode.C))
        {
            transform.Rotate(0, 180f, 0, Space.World);
            cameraOffset = offset;
        }
    }

    private void LateUpdate()
    {
        //Debug.Log(Input.mousePosition);
        playerPosition = player.position + cameraOffset;
        transform.position = Vector3.SmoothDamp(transform.position, playerPosition, ref currentVelocity, smoothTime);
        //Physics.SyncTransforms();
        //edgeScrolling();
       
    }

    private void edgeScrolling()
    {
        int edgeScrollSize = 40;

        Vector3 inputDir = new Vector3(0, 0, 0);
        if (Input.mousePosition.x < edgeScrollSize)
            inputDir.x = -1f;
        if (Input.mousePosition.y < edgeScrollSize)
            inputDir.z = -1f;
        if (Input.mousePosition.x > Screen.width - edgeScrollSize)
            inputDir.x = 1f;
        if (Input.mousePosition.y > Screen.height - edgeScrollSize)
            inputDir.z = 1f;

        Vector3 moveDir = (transform.forward * inputDir.z + transform.up * inputDir.z).normalized + transform.right * inputDir.x;

        transform.position += moveDir * 6f * Time.deltaTime;
    }
}
