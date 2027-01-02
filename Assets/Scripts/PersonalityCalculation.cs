using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using System.Runtime.Serialization;

public class PersonalityCalculation : MonoBehaviour
{

    // interactions
    [SerializeField] float totalPraises;
    [SerializeField] float totalScolds;

    // related to the robot's current feelings
    [SerializeField] float negativeEmotionWeight;
    [SerializeField] float positiveEmotionWeight;
    [SerializeField] float timeToRecover = 5.0f;
    public string currentMood;
    public TextMeshProUGUI moodText;

    public TextMeshProUGUI evoStageText;
 
    // stages 1-5, newborn, baby, child, young, adult
    [SerializeField] public int evolutionStage;
    // current stage name as a string 
    [SerializeField] string evoStageStr;

    // baseline stages
    string[] stages = {"Newborn", "Baby", "Child", "Young", "Adult"};

    // stages based on personality
    string[] childTypes = {"Lazy Child", "Rumble Child"};
    string[] youngTypes = {"Lazy Boy", "Bad Boy", "Good Boy"};
    string[] adultTypes = {"Lazy Cat", "Rumble Cat", "Lazy Dog", "Rumble Dog"};
    
    [SerializeField] public string personalityType;

    // Determining factor to decide whether a Baby
    // turns into a Lazy Child or a Rumble Child (for the purpose
    // of this application, will represent whether the AIBO has walked in Baby stage;
    // this might be changed in later versions of this game)
    public float shakenIndex;

    // Determines evolution between Child and Young,
    // and Young and Adult. Essentially indicates whether the majority
    // of the current stage was spent in a predominantly "blue" (cool-colored)
    // room.
    bool blueRoom;

    // Determines whether to evolve a Lazy Boy 
    // to a Lazy Cat or Rumble Cat (Youth to Adult)
    // (for the purposes of this application, lSkill will represent 
    // the number of times AIBO walked in Child stage, this might be
    // changed in later versions of this game)
    public float lSkill;

    // These flags ensure the game
    // doesn't try to evolve to Child/Young/Adult
    // several times
    bool evolvedToChild;
    bool evolvedToYoung;
    bool evolvedToAdult;

    /*

    EVOLUTION TIMES (for reference)
    ***************
    166 mins --> Newborn to Baby
    500 mins --> Baby to Child
    1666 mins --> Child to Young
    6666 mins --> Young to Adult

    Per AiboHack: "Evolution (or 'Growing') from one stage 
    happens after a certain amount of 'quality time' is spent 
    at the old stage. If you are interacting with the dog, 
    'quality time' passes at the same rate as real time. 
    If you are ignoring the dog, 'quality time' passes slower 
    than real time."

    Source: https://www.aibohack.com/111/evolve.htm

    */

    [SerializeField] float qualityTime;

    Queue<float> interactions = new Queue<float>();
    float timeWindow = 60f;

    [SerializeField] string qualityTimeType;

    ActionController actionControllerScript;
    [SerializeField] ColorDetection colorDetection;


    void Start()
    {
        evolvedToChild = false;
        evolvedToYoung = false;
        evolvedToAdult = false;

        shakenIndex = 0f;
        blueRoom = false;
        lSkill = 0f;

        qualityTime = 0f;
        qualityTimeType = "Slow";

        evolutionStage = 0;
        personalityType = "Undetermined";

        negativeEmotionWeight = 0.5f;
        positiveEmotionWeight = 0.5f;
        currentMood = "Joy";

        totalPraises = 0;
        totalScolds = 0;

        StartCoroutine(shiftMoodsToBaseline()); 
        StartCoroutine(incrementTime()); 

        actionControllerScript = GetComponent<ActionController>();

    }

    void Update()
    {

        determineQualityTimeType();
        
        evoStageStr = stages[evolutionStage];
        evoStageText.text = personalityType;

        moodText.text = currentMood;
        
    }

    void ageUp()
    {
        if(qualityTime < 166)
        {
            // Newborn
            evolutionStage = 0;
        }  
        else if (qualityTime >= 166 && qualityTime < 500)
        {
            // Baby
            evolutionStage = 1;
        } 
        else if (qualityTime >= 500 && qualityTime < 1666)
        {
            // Child
            evolutionStage = 2;
        } 
        else if (qualityTime >= 1666 && qualityTime < 6666)
        {
            // Young
            evolutionStage = 3;
        } 
        else
        {
            // Adult
            evolutionStage = 4;
        }


        determinePersonality();
        
    }

    void determinePersonality()
    {
        blueRoom = colorDetection.checkBlueRoom();
        if(evolutionStage == 0)
        {
            personalityType = "Newborn";
        }
        if(evolutionStage == 1)
        {
            personalityType = "Baby";
        }
        if(evolutionStage == 2 && !evolvedToChild)
        {
            evolvedToChild = true;
            // Baby to Child stage
            if(shakenIndex >= 5.0)
            {
                // Rumble Child
                personalityType = childTypes[1];
            } 
            else
            {
                // Lazy Child
                personalityType = childTypes[0];
            }
            
        } 
        else if(evolutionStage == 3 && !evolvedToYoung)
        {
            evolvedToYoung = true;
            // Child to Young stage
            if (blueRoom)
            {
                if (personalityType.Equals(childTypes[0]))
                {
                    // Lazy Boy
                    personalityType = youngTypes[0];
                } 
                else
                {
                    // Good Boy
                    personalityType = youngTypes[2];
                }
                blueRoom = false;
                
            } 
            else
            {
                // Bad Boy
                personalityType = youngTypes[1];
            }
            
            
        } 
        else if(evolutionStage == 4 && !evolvedToAdult)
        {
            evolvedToAdult = true;
            // Young to Adult stage
            if (personalityType.Equals(youngTypes[0]))
            {
                if(lSkill < 5.0)
                {
                    // Lazy Cat
                    personalityType = adultTypes[0];
                } 
                else
                {
                    // Rumble Cat
                    personalityType = adultTypes[1];
                }
            } 
            else if(personalityType.Equals(youngTypes[1]))
            {
                if (blueRoom)
                {
                    // Lazy Dog
                   personalityType = adultTypes[2]; 
                   blueRoom = false;
                }
                else
                {
                    // Rumble Cat
                   personalityType = adultTypes[1]; 
                }

            } 
            else
            {
                if (blueRoom)
                {
                    // Rumble Dog
                    personalityType = adultTypes[3];
                    blueRoom = false;
                }
                else
                {
                    // Lazy Dog
                    personalityType = adultTypes[2];
                }
            }

        } 
    
    }

    // for demo purposes or if a person is bored, they can skip to the next stage (still accounts for previous interactions)
    public void skipStage()
    {
        if(evolutionStage == 0)
        {
            qualityTime = 166;
        } else if(evolutionStage == 1)
        {
            qualityTime = 500;
        } else if(evolutionStage == 2)
        {
            qualityTime = 1666;
        } else if(evolutionStage == 3)
        {
            qualityTime = 6666;
        }
        
        if (evolutionStage < 4)
        {
            ageUp();
        }
        
    }

    // determines whether to count time slower or faster 
    // based on user interaction with the robot
    void determineQualityTimeType()
    {
        if(interactions.Count > 0)
        {
            if(Time.time - interactions.Peek() > timeWindow)
            {
                qualityTimeType = "Slow";
                interactions.Dequeue();
            }
        }

    }

    // increases the time, to advance the robot 
    // through the evolution stages naturally
    IEnumerator incrementTime()
    {
        
        if (qualityTimeType.Equals("Slow"))
        {
            qualityTime += 0.25f; 
        } 
        else if (qualityTimeType.Equals("Normal"))
        {
            qualityTime += 1;
        }
        ageUp();
        yield return new WaitForSeconds(1f);
        

        StartCoroutine(incrementTime());
    
    }

    // will implement action-specific praises/scolds later
    public void praiseIncrease()
    {
        qualityTimeType = "Normal";
        totalPraises++;
        interactions.Enqueue(Time.time);

        actionControllerScript.currentAction.addPraise();

        if (positiveEmotionWeight < 1.0f)
        {
            positiveEmotionWeight += 0.1f;
        }

        if (negativeEmotionWeight >= 0.1f)
        {
            negativeEmotionWeight -= 0.1f;
        }

        if (positiveEmotionWeight >= negativeEmotionWeight + 0.3)
        {
            currentMood = "Joy";
        } else if(positiveEmotionWeight >= negativeEmotionWeight + 0.2)
        {
            currentMood = "Surprise";
        } else if(negativeEmotionWeight >= positiveEmotionWeight + 0.1)
        {
            currentMood = "Discontent";
        }

    }

    public void scoldIncrease()
    {
        qualityTimeType = "Normal";
        totalScolds++;
        interactions.Enqueue(Time.time);

        actionControllerScript.currentAction.addScold();

        if (negativeEmotionWeight < 1.0f)
        {
            negativeEmotionWeight += 0.1f;
        }
        
        if (positiveEmotionWeight >= 0.1f)
        {
            positiveEmotionWeight -= 0.1f;
        }
    
        if (negativeEmotionWeight >= positiveEmotionWeight + 0.4)
        {
            currentMood = "Sadness";
        } else if (negativeEmotionWeight >= positiveEmotionWeight + 0.3)
        {
            currentMood = "Fear";
        } else if (negativeEmotionWeight >= positiveEmotionWeight + 0.2)
        {
            currentMood = "Anger";
        }

    }

    // bayesian probability
    public float calculateProbability(Action action)
    {
        float probability;

        float b = pB();
        float bGivenA = pBGivenA(action.praises, action.scolds);

        probability = bGivenA / b;

        // has to be multiplied by baseline probability (determined by personality type) to give complete Bayes probability
        return probability;
    }

    // action-specific
    float pBGivenA(float praises, float scolds)
    {
        // Laplace smoothing to prevent division by 0
        float probability = (praises + 1f) / (praises + scolds + 2f);
        Debug.Log("Action-specific probability - P(B | A): " + probability);
        
        return probability; 
    }

    // global praises/scolds
    float pB()
    {
        // Laplace smoothing to prevent division by 0
        float probability = (totalPraises + 1f) / (totalPraises + totalScolds + 2f);
        Debug.Log("Baseline probability (global praises/scolds) - P(B): " + probability);
        return probability; 
    }
    
    // ensures the robot doesn't always stay at the same mood forever when 
    // interactions are lacking
    IEnumerator shiftMoodsToBaseline()
    {

        while (true)
        {
            positiveEmotionWeight = Mathf.MoveTowards(positiveEmotionWeight, 0.5f, 0.1f);
            negativeEmotionWeight = Mathf.MoveTowards(negativeEmotionWeight, 0.5f, 0.1f);

            currentMood = (positiveEmotionWeight >= negativeEmotionWeight) ? "Joy" : "Discontent";

            timeToRecover = (positiveEmotionWeight >= negativeEmotionWeight) ? 5.0f : 10.0f;

            yield return new WaitForSeconds(timeToRecover);
        }
        
    }

}
