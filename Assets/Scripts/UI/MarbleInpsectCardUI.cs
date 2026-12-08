using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MarbleInpsectCardUI : MonoBehaviour
{
    [SerializeField]
    private TextMeshProUGUI titleText;
    [SerializeField]
    private TextMeshProUGUI descriptionText;
    [SerializeField]
    private TextMeshProUGUI pointsText;
    [SerializeField]
    private TextMeshProUGUI energyText;
    [SerializeField]
    private TextMeshProUGUI exhaustText;
    [SerializeField]
    private Image cardPanel;
    
    public void UpdateInformation(Marble marble)
    {
        MarbleData marbleData = marble.GetMarbleData();
        titleText.SetText(marbleData.MarbleName);
        //cardPanel.sprite = marbleData.sprite;
        string description = marbleData.MarbleDescription;
        if (marbleData.AbilityObject != null)
        {
            int maxTriggers = marbleData.AbilityObject.abilityMaxTriggers;
            if (maxTriggers > 0)
            {
                description += $"\n\n(Uses left {maxTriggers - marble.timesCasted}/{maxTriggers})";
            }
        }
        descriptionText.SetText(description);
        string points = marble.GetPoints() + " PT" + (marble.GetPoints() > 1 ? "S" : "");
        pointsText.SetText(points);
        if (GameManager.UseEnergy)
        {
            energyText.SetText(marbleData.EnergyCost + "");
        }
        else
        {
            energyText.SetText("");
        }
        exhaustText.gameObject.SetActive(marbleData.Exhaust);
    }
}
