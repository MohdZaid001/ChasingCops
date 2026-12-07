using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ClickMenuUpgrade : MonoBehaviour
{
    public GameObject[] toClose;
    public RectTransform bottomPanel;
    public void openUpgradePanel()
    {
        SetMargin(294f,294f);

        foreach (GameObject go in toClose)
        {
            go.SetActive(false);
        }
    }
    public void closeUpgradePanel()
    {
        SetMargin(1245f, 294f);

        foreach (GameObject go in toClose)
        {
            go.SetActive(true);
        }
    }

    private void SetMargin(float top, float bottom)
    {
        Vector2 offsetMin = bottomPanel.offsetMin;
        Vector2 offsetMax = bottomPanel.offsetMax;

        offsetMin.y = bottom;
        offsetMax.y = -top;

        bottomPanel.offsetMin = offsetMin;
        bottomPanel.offsetMax = offsetMax;
    }
}
