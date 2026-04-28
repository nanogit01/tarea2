using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform player;
    public Vector3 offset = new Vector3(0, 0, -10f);
    public Vector2 minBounds;
    public Vector2 maxBounds;
    void LateUpdate()
    {
        if (player != null)
        {

            Vector3 targetPosition = player.position + offset;

            
            float clampedX = Mathf.Clamp(targetPosition.x,minBounds.x, maxBounds.x);
            float clampedY = Mathf.Clamp(targetPosition.y,minBounds.y,maxBounds.y);
            transform.position = new Vector3(clampedX,clampedY,targetPosition.z);
        }
    }
}
