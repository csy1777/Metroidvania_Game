using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    public GameObject player;
    private void FixedUpdate()
    {
        Vector3 cameraPos = Vector2.Lerp(transform.position,
            player.transform.position,
            (1.0f - Mathf.Exp(-Time.deltaTime * 5)));
        cameraPos.z = -1;
        transform.position = cameraPos;
    }
}
