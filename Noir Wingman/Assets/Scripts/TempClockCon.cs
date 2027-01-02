using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class TempClockCon : MonoBehaviour
{

    private bool isTemp = false;
    [SerializeField] AnimationCurve curve;
    private float fadeTimerMax;
    private float fadetimer;
    [SerializeField] TMP_Text Display;
    [SerializeField] Image Background;
    [SerializeField] Image Icon;


    public void TempInstantiate(float NTimer, Color NColor, bool Tempcheck, int patienceDec)
    {
        isTemp = Tempcheck;
        fadeTimerMax = NTimer; 
        Background.color = NColor;
        if(patienceDec < 0) Display.text = "+" + (patienceDec * -1).ToString();
        else Display.text = "-" + patienceDec.ToString();

    }

    // Update is called once per frame
    void Update()
    {
        if (isTemp && fadetimer < fadeTimerMax) 
        {
            fadetimer += Time.deltaTime;
            if (fadetimer > fadeTimerMax) fadetimer = fadeTimerMax;
            float newRatio = 1 - (fadetimer / fadeTimerMax);
            Icon.color = new Color(Icon.color.r, Icon.color.g, Icon.color.b, newRatio);
            Background.color = new Color(Background.color.r, Background.color.g, Background.color.b, newRatio);
            Display.color = new Color(Display.color.r, Display.color.g, Display.color.b, newRatio);
            if (fadetimer == fadeTimerMax) Destroy(gameObject);
        }
    }
}
