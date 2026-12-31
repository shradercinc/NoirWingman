using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting.FullSerializer;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.UIElements;

public struct DialogueContainer 
{
    public string dialogueName;
    public string prompt;
    public string[] reaction;
    public string[] expression;

    public string[] conditionVar;
    public string[] conditionOpr;
    public int[] conditionVal;
    public string[] effectVar;
    public string[] effectOpr;
    public int[] effectVal;

    public int[] position;
    public string[] speaker;
    public int patienceReq;
    public int patienceMod;

    public bool read;


    public void DialogInstantiation(string name, string NPrompt, string[] NReaction, string[] Nexpression, string[] NConditionVar, string[] NConditionOpr, int[] NConditionVal, string[] NEffectVar, string[] NEffectOpr, int[] NEffectVal, int[] Nposition, string[] Nspeaker, int NpatienceReq, int NpatienceMod)
    {
        read = false;

        dialogueName = name;
        prompt = NPrompt;
        reaction = NReaction;
        expression = Nexpression;
        conditionVar = NConditionVar;
        conditionOpr = NConditionOpr;
        conditionVal = NConditionVal;
        effectVar = NEffectVar;
        effectOpr = NEffectOpr;
        effectVal = NEffectVal;
        position = Nposition;
        speaker = Nspeaker;
        patienceReq = NpatienceReq;
        patienceMod = NpatienceMod;

    }

    public void nowRead()
    {
        this.read = true;
    }

}
public class selectPerson : ButtonMaster
{
    [SerializeField] TextAsset MyConversationTSV;
    [SerializeField] TextAsset MyEndConversationsTSV;
    [SerializeField] TextAsset MyIntroConversationTSV;
    string[,] preparsed;
    public Dictionary<string, int> dialogVars = new();
    public List<DialogueContainer> fullConversation = new();
    public List<DialogueContainer> endConversation = new();
    public List <DialogueContainer> introConversation = new();
    [SerializeField] GameObject promptMenu;
    [SerializeField] GameObject patronMenu;
    // In order, expressions are always Neutral, Happy, Sad, Angry, Laughing (to be ammended or altered)
    [SerializeField] public List<Sprite> Expressions;
    public bool instantiated = false;
    public int patience = 10;

    //These variables are related to the voting/selection phase
    private bool selectionEnabled = false;
    [SerializeField] AnimationCurve throbCurve;
    [SerializeField] float throbTMax = 0.5f;
    [SerializeField] float throbMod = 0.2f;
    private float throbT = 0;
    bool throbI = false;

    bool POIIntroComplete = false;

    [SerializeField] public string TempEndString;

    public override void Start()
    {
        fullConversation = convertTSVtoDialogue(MyConversationTSV);
        if (MyEndConversationsTSV != null) endConversation = convertTSVtoDialogue(MyEndConversationsTSV);
        //print(convertTSVtoDialogue(MyIntroConversationTSV));
        print(name);
        if (MyIntroConversationTSV != null) introConversation = convertTSVtoDialogue(MyIntroConversationTSV);

        instantiated = true;

    }

    public List<DialogueContainer> convertTSVtoDialogue(TextAsset newTSV)
    {
        preparsed = TSVReader.instance.readTSV(newTSV);
        List<DialogueContainer> TempDiaList = new List<DialogueContainer>();

        string tname;
        string tprompt;
        string[] treaction;
        string[] texpression;
        string[] tcondVar;
        string[] tcondOpr;
        int[] tcondVal;
        string[] teffVar;
        string[] teffOpr;
        int[] teffVal;
        string[] tspeaker;
        int[] tposition;
        int tpatienceReq;
        int tpatienceMod;

        //print(preparsed.GetLength(0));
        for (int i = 0; i < preparsed.GetLength(0) - 2; i++)
        {
            string[] prep;

            tname = preparsed[i, 0].Trim(' ');

            tprompt = preparsed[i, 1].Trim(' ');
            
            treaction = preparsed[i, 2].Split("|");
            for (int s = 0; s < treaction.Length; s++) treaction[s] = treaction[s].Trim('"', ' ');
            print(preparsed[i, 4]);
            print(preparsed[i, 1]);
            print(preparsed[i, 2]);
            print(preparsed[i, 3]);
            texpression = preparsed[i, 3].Split("|");
            for (int s = 0; s < texpression.Length; s++) texpression[s] = texpression[s].Trim('"', ' '); 


            tcondVar = preparsed[i, 4].Split("|");
            for (int s = 0; s < tcondVar.Length; s++)
            {
                tcondVar[s] = tcondVar[s].Trim('"', ' ');
                if (!dialogVars.ContainsKey(tcondVar[s]) && tcondVar[s] != "Null") dialogVars.Add(tcondVar[s], 0);
            }

            tcondOpr = preparsed[i, 5].Split("|");
            for (int s = 0; s < tcondOpr.Length; s++) tcondOpr[s] = tcondOpr[s].Trim('"', ' ');

            prep = preparsed[i, 6].Split("|");
            tcondVal = new int[prep.Length];
            for (int s = 0; s < prep.Length; s++) tcondVal[s] = int.Parse(prep[s]);


            teffVar = preparsed[i, 7].Split("|");
            for (int s = 0; s < teffVar.Length; s++)
            {
                teffVar[s] = teffVar[s].Trim('"', ' ');
                if (!dialogVars.ContainsKey(teffVar[s]) && teffVar[s] != "Null") dialogVars.Add(teffVar[s], 0);
            }

            teffOpr = preparsed[i, 8].Split("|");

            prep = preparsed[i,9].Split("|");
            teffVal = new int[prep.Length];
            for (int s = 0; s < prep.Length; s++) teffVal[s] = int.Parse(prep[s]);

            prep = preparsed[i, 10].Split("|");
            tposition = new int[prep.Length];
            print(tname + ": " + prep.Length + "/" + treaction.Length);
            for (int j = 0; j < prep.Length; j++)tposition[j] = int.Parse(prep[j]);


            tspeaker = preparsed[i, 11].Split("|");
            for(int s = 0; s < tspeaker.Length; s++) tspeaker[s] = tspeaker[s].Trim(' ');
            
            tpatienceReq = int.Parse(preparsed[i, 12]);
            
            tpatienceMod = int.Parse(preparsed[i, 13]);


            //ERROR CODES
            for (int j = 0; j < tposition.Length; j++) if (tposition[j] < 0 || tposition[j] > 3) Debug.LogError("ERROR: Position value index overflow in " + tname);

            if (texpression.Length != treaction.Length) Debug.LogError("ERROR: Expression index length discrepincy in " + tname + " | Reaction:" + treaction.Length + " - Expression:" + texpression.Length);
            if (tposition.Length != treaction.Length) Debug.LogError("ERROR: Position index length discrepincy in " + tname + " | Reaction:" + treaction.Length + " - Position:" + tposition.Length);
            if (tspeaker.Length != treaction.Length) Debug.LogError("ERROR: Speaker index length discrepincy in " + tname + " | Reaction:" + treaction.Length + " - Speaker:" + tspeaker.Length);


            DialogueContainer singleLine = new DialogueContainer();
            singleLine.DialogInstantiation(tname, tprompt, treaction, texpression, tcondVar, tcondOpr, tcondVal, teffVar, teffOpr, teffVal, tposition, tspeaker, tpatienceReq, tpatienceMod);
            TempDiaList.Add(singleLine);


        }
        return TempDiaList;
    }

    public void enableSelection()
    {
        selectionEnabled = true;
        backgroundRect.transform.localScale = baseSize;
    }

    public void disableSelection()
    {
        selectionEnabled = false;
        throbI = false;
        backgroundRect.transform.localScale = baseSize;
    }

    public override void OnMouseEnter()
    {
        mouseOver = true;
        if (!selectionEnabled) backgroundRect.transform.localScale = baseSize * hoverMod;
    }

    public override void OnMouseExit()
    {
        mouseOver = false;
        if (!selectionEnabled) backgroundRect.transform.localScale = baseSize;
    }

    public override void OnPointerEnter(PointerEventData data)
    {
        mouseOver = true;
        if(!selectionEnabled) backgroundRect.transform.localScale = baseSize * hoverMod;
    }

    public override void OnPointerExit(PointerEventData data)
    {
        mouseOver = false;
        if (!selectionEnabled) backgroundRect.transform.localScale = baseSize;
    }

    public override void Update()
    {
        base.Update();
        if (selectionEnabled)
        {
            if (throbI)
            {
                throbT += Time.deltaTime;
                if (throbT >= throbTMax) throbI = false;
            }
            else
            {
                throbT -= Time.deltaTime;
                if (throbT <= 0) throbI = true;
            }
            backgroundRect.transform.localScale = baseSize * (1 + (throbCurve.Evaluate(throbT/throbTMax) * throbMod));

        }
    }

    public override void PressedEffect()
    {
        if (!selectionEnabled)
        {
            promptMenu.SetActive(true);
            promptManager.instance.resetContents(false);
            promptManager.instance.currentPerson = this;
            promptManager.instance.patienceHolder.text = patience.ToString();
     


            if (!POIIntroComplete)
            {
                promptMenu.SetActive(false);
                DialogController Dia = DialogController.instance;
                Dia.gameObject.SetActive(true);
                Dia.rootConversation = this;
                Dia.convoToPrint = introConversation[0];
                Dia.startNewConvo("");
                POIIntroComplete = true;
            }
            else
            {
                promptManager.instance.LoadNewConvo(fullConversation);
            }
            patronMenu.SetActive(false);
        }
        else
        {
            selectionEnabled = false;
            print(endConversation[0].dialogueName);
            DialogController Dia = DialogController.instance;
            Dia.gameObject.SetActive(true);
            Dia.rootConversation = this;
            Dia.convoToPrint = endConversation[0];
            Dia.startNewConvo("Outro");
            patronMenu.SetActive(false);


            /*
            EndDialogController.endInstance.gameObject.SetActive(true);
            EndDialogController.endInstance.rootConversation = this;
            foreach (string i in endConversation[0].reaction) print(i);

            EndDialogController.endInstance.convoToPrint = endConversation[0]; //this should be changed to be relative to patience levels later
            
            EndDialogController.endInstance.startNewConvo(false);
            
            //simplified code, needs modification with patience system implementation
            DialogController.instance.gameObject.SetActive(true);
            DialogController.instance.convoToPrint = endConversation[0];
            DialogController.instance.rootConversation = this;
            DialogController.instance.startNewConvo(false);
            */

        }

    }
}
