using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Portal : MonoBehaviour
{
    public Transform target;
    public float offset = 0.5f;

    public void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") || collision.CompareTag("ghost"))
        {   float direction = target.position.x > transform.position.x ? -1f :1f;
            Vector3 newpos = target.position + new Vector3(offset * direction, 0f, 0f);
            collision.transform.position = newpos;

        }
    }


}
 
