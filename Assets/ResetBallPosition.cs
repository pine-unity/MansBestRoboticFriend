using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ResetBallPosition : MonoBehaviour
{

    void Start()
    {
        transform.position = new Vector3(-21.4f, 3.1f, -6);
    }
    public void resetBall()
    {
        transform.position = new Vector3(-21.4f, 20.1f, -6);

    }

}
