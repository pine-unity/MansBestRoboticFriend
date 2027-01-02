using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class IntroScreen : MonoBehaviour
{

    [SerializeField] GameObject mainGameUI;
    [SerializeField] GameObject startUI;
    [SerializeField] Slider slider;

    // Start is called before the first frame update
    void Start()
    {
        mainGameUI.SetActive(false);
        startUI.SetActive(true);
        gameObject.SetActive(true);
        transform.position = new Vector3(-2.8f, 32.25f, -45.29f);
        transform.rotation = Quaternion.Euler(14.515f, 0f, 0f);

        // freeze game before starting
        Time.timeScale = 0;
    }

    // Update is called once per frame
    void Update()
    {
        // camera movement behaves like a sine graph
        transform.rotation = Quaternion.Euler(14.515f, Mathf.Sin(Time.realtimeSinceStartup * 0.5f) * 20, 0f);
     
    }

    public void StartGame()
    {
        StartCoroutine(run());
    }
    private IEnumerator run()
    {
        yield return new WaitForSecondsRealtime(1f);
        mainGameUI.SetActive(true);
        startUI.SetActive(false);
        gameObject.SetActive(false);
        Time.timeScale = 1;
    }

    public void updateGameSpeed()
    {
        Time.timeScale = slider.value;
        
    }
}
