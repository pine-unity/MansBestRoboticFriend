using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class AutonomousMovementScript : MonoBehaviour
{

    public Transform dest;
    NavMeshAgent agent;

    GameObject[] objectsInScene;

    int length = 0;

    bool delayed;

    ActionController actionControllerScript;

    string action;
    
    int currentIndex;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();

        // AIBO won't try to move immediately
        agent.isStopped = true;

        // chaseable objects
        objectsInScene = GameObject.FindGameObjectsWithTag("object_to_chase");
        length = objectsInScene.Length;
        currentIndex = length;

        delayed = true;

        actionControllerScript = GetComponent<ActionController>();

    }

    void Update()
    {

        action = actionControllerScript.currentAction.name;

        if (delayed && action == "walking")
        {
            agent.isStopped = false;
            
            StartCoroutine(followPath());
            
            
        }

        if (action != "walking")
        {
            // stop trying to walk!!!!!
            StopAllCoroutines();
            agent.ResetPath();
            agent.isStopped = true;

            // delayed = true so that the coroutine can start again when the dog decides to walk next
            delayed = true;
        }

    }

    IEnumerator followPath()
    {
        float timeStart = Time.time;
        delayed = false;
        // follow a random object in the scene for a random few seconds
        int index = Random.Range(0,length);

        while (index == currentIndex && length > 1)
        {
            index = Random.Range(0,length);
        }

        currentIndex = index;
        
        GameObject objectToFollow = objectsInScene[index];

        dest = objectToFollow.transform;
        agent.destination = dest.position;

        // agent.remainingDistance can be 0 while agent.pathPending is true so that
        // is a safety net
        while (agent.remainingDistance > 0.5f || agent.pathPending)
        {
            yield return null;

            // timeout if stuck
            if(Time.time > (timeStart + 10))
            {
                break;
            }
        }

        agent.ResetPath();
        agent.isStopped = true;
        // the coroutine has finished, so delayed = true means it can run again
        delayed = true;
        
    }

}
