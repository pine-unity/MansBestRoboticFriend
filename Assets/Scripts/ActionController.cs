using System.Collections;
using UnityEngine;
using UnityEngine.Animations;

public class ActionController : MonoBehaviour
{
    Animator controller;
    PersonalityCalculation personalityScript;
    [SerializeField] int evolutionStage;
    [SerializeField] bool isIdle;

    void Awake()
    {
        controller = GetComponent<Animator>();
        personalityScript = GetComponent<PersonalityCalculation>();

    }

    void Start()
    {
        isIdle = true;
    }

    void FixedUpdate()
    {
        // i would make a getter for this but i am a little bit lazy right now
        // set the current evolution stage based on quality time calculation
        evolutionStage = personalityScript.evolutionStage;
        controller.SetInteger("Evolution Stage", evolutionStage);

        if (isIdle)
        {
            if (evolutionStage > 1 && evolutionStage < 4)
            {
                // if evolution stage is a child or adolescent, sit as idle
                Debug.Log("sit");
                controller.SetTrigger("sittingFromLay");

            } else if (evolutionStage > 3)
            {
                // if evolution stage is adult, stand as idle
                Debug.Log("stand");
                controller.SetTrigger("standingFromLay");
                controller.SetTrigger("isStanding");
            }
        }
        
        /*
        controller.SetTrigger("isWalking");
        controller.SetTrigger("isStanding");
        controller.SetTrigger("standingFromLay");
        controller.SetTrigger("sittingFromLay");
        controller.SetTrigger("sittingDown");
        controller.SetTrigger("isHappy");
        controller.SetTrigger("isKicking");
        */
    }
}
