using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Animations;

public class ActionController : MonoBehaviour
{
    Animator controller;
    PersonalityCalculation personalityScript;
    [SerializeField] int evolutionStage;
    [SerializeField] string personalityType;
    [SerializeField] bool isIdle;
    [SerializeField] bool idled;
    [SerializeField] bool laidDown;

    [SerializeField] bool ballVisible;

    // fixed action options
    string[] actionTriggers = {"walk", "standIdle", "standFromLay", "sitUp", "sitDown", "happy", "kick", "layIdle", "layDown"};

    public Action currentAction;

    bool delayFinished;

    Action kicking;
    Action laying;
    Action standing;
    Action sitting;
    Action walking;

    public Action[] actionList;

    Dictionary<string, Dictionary<string, float>> personalities;
    Dictionary<string, Action> actionObjects;
    void Awake()
    {
        controller = GetComponent<Animator>();
        personalityScript = GetComponent<PersonalityCalculation>();


        kicking = new Action("kicking");
        laying = new Action("laying");
        standing = new Action("standing");
        sitting = new Action("sitting");
        walking = new Action("walking");

        actionList = new Action[] { kicking, laying, standing, sitting, walking };
    }

    void Start()
    {
        isIdle = true;
        idled = false;
        laidDown = true;

        
        setBaselineProbabilityWeights();

        currentAction = laying;

        // i would make a getter for this but i am a little bit lazy right now
        // set the current evolution stage based on quality time calculation
        evolutionStage = personalityScript.evolutionStage;
        personalityType = personalityScript.personalityType;
        controller.SetInteger("Evolution Stage", evolutionStage);

        // start idle
        if (isIdle && !idled)
        {
            if (evolutionStage > 1 && evolutionStage < 4)
            {
                // if evolution stage is a child or adolescent, sit as idle
                sitFromLay();

            } else if (evolutionStage > 3)
            {
                // if evolution stage is adult, stand as idle
                standFromLay();
            }
            
            idled = true;
        }

        StartCoroutine(delay());
        
    }

    void FixedUpdate()
    {
        if (delayFinished)
        {
            StartCoroutine(runActionPicker());
        }

        evolutionStage = personalityScript.evolutionStage;
        controller.SetInteger("Evolution Stage", evolutionStage);
        personalityType = personalityScript.personalityType;
        
    }

    IEnumerator runActionPicker()
    {
        foreach (var action in actionTriggers)
        {
            controller.ResetTrigger("action_" + action);
        }
        

        delayFinished = false;
        Dictionary<string, float> actionOptions = personalities[personalityType];
        float delayTime = actionOptions["delay between action"];


        float sum = 0;
        string actionToTake = ""; 

        float total = 0;

        foreach (var action in actionOptions)
        {
            if (action.Key != "delay between action")
            {
                Action act = actionObjects[action.Key];
                float bayesianProbability = action.Value * personalityScript.calculateProbability(act);
                total += bayesianProbability;
            }
        }

        float number = Random.Range(0f, total);

        foreach (var action in actionOptions)
        {
            if (action.Key != "delay between action")
            {
                Action act = actionObjects[action.Key];
    
                float bayesianProbability = action.Value * personalityScript.calculateProbability(act);
                sum += bayesianProbability;
                
                if (sum >= number)
                {
                    Debug.Log("Action-specific praises/scolds P(B | A): " + personalityScript.pBGivenA(act.praises, act.scolds));
                    Debug.Log("Baseline change of action P(A): " + action.Value);
                    Debug.Log("Global praises/scolds P(B): " + personalityScript.pB());
                    Debug.Log("Probability P(A | B): " + bayesianProbability / total);

                    actionToTake = action.Key;
                    break;
                }
            }
            
        }

        Debug.Log("Action chosen: " + actionToTake);

        if (actionToTake == "lay")
        {
            if (currentAction.name == "sitting")
            {
                layFromSit();
            } else if(currentAction.name == "standing" || currentAction.name == "walking" || currentAction.name == "kicking")
            {
                layFromStand();
            }

        } else if (actionToTake == "sit")
        {
            if (currentAction.name == "laying")
            {
                sitFromLay();
            } else if(currentAction.name == "standing" || currentAction.name == "walking" || currentAction.name == "kicking")
            {
                sitDown(); 
            }

        } else if (actionToTake == "adolescent walk" || actionToTake == "adult walk")
        {
            walk();
            currentAction = walking;
            

        } else if (actionToTake == "kick")
        {
            if (ballVisible)
            {
                if (currentAction.name == "sitting")
                {
                    standFromSit();
                } else if(currentAction.name == "laying")
                {
                    standFromLay();
                }
                kick();
            }

        }


        yield return new WaitForSeconds(delayTime);
        delayFinished = true;
    }

    // to delay picking an action at the start only
    IEnumerator delay()
    {
        delayFinished = false;
        Dictionary<string, float> actionOptions = personalities[personalityType];
        float delayTime = actionOptions["delay between action"];
        yield return new WaitForSeconds(delayTime);
        delayFinished = true;
    }

    void sitFromLay()
    {
        // sit up from lay
        takeAction(3);
        currentAction = sitting;
        laidDown = false;
    }
    void standFromLay()
    {
        // stand up from lay
        takeAction(2);
        currentAction = standing;
        laidDown = false;
    }

    void standFromSit()
    {
        // stand idle
        takeAction(1);
        currentAction = standing;
    }

    void sitDown()
    {
        // stand idle (if walking/kicking)
        if((currentAction.name != "standing" && evolutionStage > 3) && !controller.GetCurrentAnimatorStateInfo(0).IsName("adolescent_walk"))
        {
            takeAction(1);
        }
        
        // actually sit
        takeAction(4);
        Debug.Log("sat");
        currentAction = sitting;
    }

    void layFromSit()
    {
        // lay down from sitting up
        takeAction(7);
        laidDown = true;
        currentAction = laying;
    }

    void layFromStand()
    {
        if (evolutionStage > 3 && !controller.GetCurrentAnimatorStateInfo(0).IsName("adolescent_walk"))
        {
            if (currentAction.name == "walking")
            {
                takeAction(1);
            }

            // lay down from standing position
            takeAction(8);
        } else
        {
            takeAction(7);
        }

        currentAction = laying;
        laidDown = true;
    }

    void walk()
    {
        if (laidDown)
        {
            if (evolutionStage > 0 && evolutionStage < 4)
            {
                // if child/adolescent, just sit and then walk
                sitFromLay();
                takeAction(0);
            } else if (evolutionStage > 3)
            {
                // if adult, stand up and then walk
                standFromLay();
                takeAction(0);
            }
        } else
        {
            if (currentAction.name != "standing" && evolutionStage > 3)
            {
                // stand up if not already standing
                takeAction(1);
            }
            // walk!!!!!
            takeAction(0);
        }
        

        if (evolutionStage == 1)
        {
            personalityScript.shakenIndex = 5.0f;
        } else if (evolutionStage == 3)
        {
            personalityScript.lSkill += 1.0f;
        }
        
        
    }

    void kick()
    {
        // kick only if the ball is visible, otherwise AIBO will remain in its current action state
        if (ballVisible)
        {
            takeAction(6);
            currentAction = kicking;
        }
        
    }

    void takeAction(int actionID)
    {
        string triggerName = "action_" + actionTriggers[actionID];
        controller.SetTrigger(triggerName);
    }

    void setBaselineProbabilityWeights()
    {
        // setting up dictionaries that define which personality types can perform
        // which actions, and how heavily each action is weighted at a baseline for this
        // personality type

        // newborn
        Dictionary<string, float> newborn = new Dictionary<string, float>
        {
            { "lay", 1.0f },
            { "delay between action", 10f }
        };

        // baby
        Dictionary<string, float> baby = new Dictionary<string, float>
        {
            { "lay", 0.8f },
            { "sit", 0.1f },
            { "adolescent walk", 0.1f },
            { "delay between action", 10f }
        };

        // child
        Dictionary<string, float> lazyChild = new Dictionary<string, float>
        {
            { "sit", 0.6f },
            { "adolescent walk", 0.1f },
            { "kick", 0.1f },
            { "lay", 0.2f },
            { "delay between action", 20f }
        };
        Dictionary<string, float> rumbleChild = new Dictionary<string, float>
        {
            { "sit", 0.4f },
            { "adolescent walk", 0.3f },
            { "kick", 0.2f },
            { "lay", 0.1f },
            { "delay between action", 10f }
        };

        // youth/adolescent
        Dictionary<string, float> lazyBoy = new Dictionary<string, float>
        {
            { "adolescent walk", 0.3f },
            { "sit", 0.45f },
            { "lay", 0.15f },
            { "kick", 0.1f },
            { "delay between action", 25f }
        };
        Dictionary<string, float> badBoy = new Dictionary<string, float>
        {
            { "adolescent walk", 0.4f },
            { "sit", 0.25f },
            { "lay", 0.1f },
            { "kick", 0.25f },
            { "delay between action", 17f }
        };
        Dictionary<string, float> goodBoy = new Dictionary<string, float>
        {
            { "adolescent walk", 0.5f },
            { "sit", 0.15f },
            { "lay", 0.05f },
            { "kick", 0.3f },
            { "delay between action", 10f }
        };

        // adult
        Dictionary<string, float> lazyCat = new Dictionary<string, float>
        {
            { "adult walk", 0.2f },
            { "sit", 0.35f },
            { "lay", 0.3f },
            { "kick", 0.15f },
            { "delay between action", 30f }
        };
        Dictionary<string, float> rumbleCat = new Dictionary<string, float>
        {
            { "adult walk", 0.3f },
            { "sit", 0.4f },
            { "lay", 0.1f },
            { "kick", 0.20f },
            { "delay between action", 25f }
        };
        Dictionary<string, float> lazyDog = new Dictionary<string, float>
        {
            { "adult walk", 0.45f },
            { "sit", 0.25f },
            { "lay", 0.05f },
            { "kick", 0.25f },
            { "delay between action", 20f }
        };
        Dictionary<string, float> rumbleDog = new Dictionary<string, float>
        {
            { "adult walk", 0.6f },
            { "sit", 0.1f },
            { "lay", 0.05f },
            { "kick", 0.25f },
            { "delay between action", 10f }
        };

        actionObjects = new Dictionary<string, Action>
        {
            { "adult walk", walking },
            { "adolescent walk", walking },
            { "sit", sitting },
            { "lay", laying },
            { "kick", kicking }
        };

        // dictionary where personality type names correspond w/ their 
        // respective weighting + timing dictionary
        personalities = new Dictionary<string, Dictionary<string, float>>
        {
            { "Newborn", newborn },
            { "Baby", baby },
            { "Lazy Child", lazyChild },
            { "Rumble Child", rumbleChild },
            { "Lazy Boy", lazyBoy },
            { "Bad Boy", badBoy },
            { "Good Boy", goodBoy },
            { "Lazy Cat", lazyCat },
            { "Rumble Cat", rumbleCat },
            { "Lazy Dog", lazyDog },
            { "Rumble Dog", rumbleDog }
        };
    }

}
