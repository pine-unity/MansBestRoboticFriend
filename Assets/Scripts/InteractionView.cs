using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class InteractionView : MonoBehaviour
{
    public ActionController actionController;
    Action[] actionList;

    void Start()
    {
        actionList = actionController.actionList;
        Debug.Log(actionController.actionList);
        

        foreach (var action in actionList)
        {
            // a new gameobject is needed for each TMP component
            GameObject container = new GameObject();
            TextMeshProUGUI titleText = container.AddComponent<TextMeshProUGUI>();
            titleText.text = action.name;
            float height1 = titleText.preferredHeight;
            float width1 = titleText.preferredWidth;

            // TODO: set position of praise to be + the height of container
        
            GameObject containerPraise = new GameObject();
            TextMeshProUGUI praiseText = containerPraise.AddComponent<TextMeshProUGUI>();
            praiseText.text = action.praises.ToString();
            float height2 = titleText.preferredHeight;
            float width2 = titleText.preferredWidth;

            // TODO: set position of scold to be + the height of container and containerPraise

            GameObject containerScold = new GameObject();
            TextMeshProUGUI scoldText = containerScold.AddComponent<TextMeshProUGUI>();
            scoldText.text = action.scolds.ToString();
            float height3 = titleText.preferredHeight;
            float width3 = titleText.preferredWidth;

            // make these new containers actually show up on the screen
            container.transform.SetParent(gameObject.transform, false);
            containerPraise.transform.SetParent(gameObject.transform, false);
            containerScold.transform.SetParent(gameObject.transform, false);

        }
    }
}
