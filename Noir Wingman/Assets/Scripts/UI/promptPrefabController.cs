using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.EventSystems;
using Unity.VisualScripting;
using UnityEngine.UI;

public class promptPrefabController : ButtonMaster
{
    public DialogueContainer myContainer;
    [SerializeField] TMP_Text myText;
    public selectPerson conversationRoot;
    [SerializeField] TMP_Text patienceValue;
    [SerializeField] GameObject hasReadOverlay;
    [SerializeField] Outline boxOutline;

    [SerializeField] GameObject tempClockPrefab;
    [SerializeField] float transTimerMax = 0.6f;
    private float transTimer = 0;
    [SerializeField] Vector3 tempClockPos;
    // Start is called before the first frame update
    public override void Start()
    {
        base.Start();
        myText.text = myContainer.prompt.Trim('"');
        patienceValue.text = myContainer.patienceMod.ToString();
        if(myContainer.read)
        {
            hasReadOverlay.SetActive(true);
        }
        if (conversationRoot.patience < myContainer.patienceMod)
        {
            //hasReadOverlay.SetActive(true);
            boxOutline.effectColor = Color.red;
        }


    }

    IEnumerator Transition()
    {
        transTimer = 0;
        promptManager.instance.canSelect = false;
        if (!myContainer.read)
        {
            promptManager.instance.patienceHolder.text = (conversationRoot.patience - myContainer.patienceMod).ToString();
            GameObject clockParticle = Instantiate(tempClockPrefab, transform.position, Quaternion.identity, promptManager.instance.transform);
            clockParticle.transform.localPosition = tempClockPos;
            clockParticle.GetComponent<TempClockCon>().TempInstantiate(transTimerMax, Color.white, true, myContainer.patienceMod);
        }

        while (transTimer < transTimerMax)
        {
            transTimer += Time.deltaTime;
            yield return null;
        }
        promptManager.instance.canSelect = true;
        promptManager.instance.dialogueMenu.SetActive(true);
        DialogController.instance.rootConversation = conversationRoot;
        DialogController.instance.convoToPrint = myContainer;
        DialogController.instance.startNewConvo("");
        promptManager.instance.resetContents(true);
    }

    public override void OnPointerEnter(PointerEventData data)
    {
        base.OnPointerEnter(data);
        hasReadOverlay.transform.localScale = baseSize * hoverMod;
    }

    public override void OnPointerExit(PointerEventData data)
    {
        base.OnPointerExit(data);
        hasReadOverlay.transform.localScale = baseSize;
    }

    public override void PressedEffect()
    {
        if ((conversationRoot.patience >= myContainer.patienceMod || myContainer.read) && promptManager.instance.canSelect)
        {
            StartCoroutine(Transition());

        }

    }

}
