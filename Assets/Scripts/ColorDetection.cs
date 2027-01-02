using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ColorDetection : MonoBehaviour
{
    // so that only blocks are detected and not walls etc
    LayerMask layerMask;

    // Constants
    Color RED;
    Color ORANGE;
    Color YELLOW;
    Color GREEN;
    Color BLUE;
    Color PURPLE;
    Color PINK;
    Color[] ALL_COLORS;
    string[] NAMES;

    public TextMeshProUGUI colorText;
    public TextMeshProUGUI warmText;
    public TextMeshProUGUI coolText;

    public Color colorSeen;

    public string colorName;

    public bool blueRoom;

    public float warmTime;
    public float coolTime;

    float startTime;

    float endTime;

    string lastColorSeen;

    void Awake()
    {
        warmTime = 0;
        coolTime = 0;

        RED = new Color(1, 0, 0, 1);
        ORANGE = new Color(1, 0.502f, 0, 1);
        YELLOW = new Color(1, 1, 0.2f, 1);
        GREEN = new Color(0.2f, 1, 0.2f, 1);
        BLUE = new Color(0, 0, 1, 1);
        PURPLE = new Color(0.502f, 0, 1, 1);
        PINK = new Color(1, 0, 1, 1);
        ALL_COLORS = new Color[]{RED, ORANGE, YELLOW, GREEN, BLUE, PURPLE, PINK};
        NAMES = new string[]{"Red", "Orange", "Yellow", "Green", "Blue", "Purple", "Pink"};

        colorSeen = new Color(0,0,0,1);

        layerMask = LayerMask.GetMask("Block");
    }

    void FixedUpdate()
    {
        RaycastHit hit;

        if(Physics.Raycast(transform.position, transform.up, out hit, 40f, layerMask))
        {
            Debug.DrawLine(transform.position, hit.point, Color.red);

            // object must have a collider and a renderer for color to be detectted
            if (hit.collider.gameObject.GetComponent<Renderer>() != null)
            {
                colorSeen = hit.collider.gameObject.GetComponent<Renderer>().sharedMaterial.color;
                checkColor();  
            }
            
        }
        else
        {
            colorText.text = "No Color Detected";
            Debug.DrawLine(transform.position, hit.point, Color.blue);
            colorText.fontSharedMaterial.SetColor(ShaderUtilities.ID_OutlineColor, new Color(0,0,0,1));
        }        
    }

    void checkColor()
    {
        Color closestColor = new Color(0,0,0,1);
        float maxDistance = 1.5f;
        float distance = 0f;
        string name = "";

        // find preset color that is closest to the one AIBO sees now
        for(int i = 0; i < ALL_COLORS.Length; i++)
        {
            float rDiff = Mathf.Abs(colorSeen.r - ALL_COLORS[i].r);
            float gDiff = Mathf.Abs(colorSeen.g - ALL_COLORS[i].g);
            float bDiff = Mathf.Abs(colorSeen.b - ALL_COLORS[i].b);
            

            distance = Mathf.Sqrt(rDiff*rDiff + gDiff*gDiff + bDiff*bDiff);
            
            if(distance < maxDistance)
            {
                maxDistance = distance;
                closestColor = ALL_COLORS[i];
                name = NAMES[i];
            } 
        }
        
        colorText.text = name;
        colorName = name;
        
        if (!running)
        {
           StartCoroutine(addColorSeenTime()); 
        }
        
        colorText.fontSharedMaterial.SetColor(ShaderUtilities.ID_OutlineColor, closestColor);
    }

    // boolean to ensure the coroutine cannot start a bajillion times per second
    bool running = false;
    IEnumerator addColorSeenTime()
    {
        running = true;
        lastColorSeen = colorName;

        if (lastColorSeen == "Red" || lastColorSeen == "Orange" || lastColorSeen == "Yellow")
        {
            warmTime += 1.0f;

        } else if (lastColorSeen == "Green" || lastColorSeen == "Blue" || lastColorSeen == "Purple")
        {
            coolTime += 1.0f;

        }

        warmText.text = warmTime.ToString();
        coolText.text = coolTime.ToString();

        yield return new WaitForSeconds(1.0f);
        running = false;
    }

    public bool checkBlueRoom()
    {
        if (warmTime >= coolTime)
        {
            return true;
        }

        return false;
    }
}
