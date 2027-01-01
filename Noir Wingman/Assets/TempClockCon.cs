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


    // Start is called before the first frame update
    void Start()
    {
        
    }

    public void TempInstantiate(float NTimer, Color NColor, bool Tempcheck)
    {
        isTemp = Tempcheck;
        fadeTimerMax = NTimer; 
        Background.color = NColor;
    }

    // Update is called once per frame
    void Update()
    {
        if (isTemp && fadetimer < fadeTimerMax) 
        {
            fadetimer += Time.deltaTime;
            if (fadetimer > fadeTimerMax) fadetimer = fadeTimerMax;
            float newRatio = fadetimer / fadeTimerMax;
            Icon.color = new Color(Icon.color.r, Icon.color.g, Icon.color.b, newRatio);
            Background.color = new Color(Background.color.r, Background.color.g, Background.color.b, newRatio);
            Display.color = new Color(Display.color.r, Display.color.g, Display.color.b, newRatio);
            if (fadetimer == fadeTimerMax) Destroy(gameObject);
        }
    }
}
