using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections.Generic;
using UnityEngine.InputSystem;

// this is much longer than i thought it would be but i'm not breaking it up

public class PuzzleFunctions : MonoBehaviour
{
    public static PuzzleFunctions pf;

    // add any successful print statements, i guess
    public GameObject puzzles;
    public GameObject puzzleBgGlasses;
    public GameObject bomb;
    public GameObject wave;
    public GameObject bodyAnchor;
    public GameObject puzzleCursorTop;
    public GameObject puzzleCursorBottom;
    public GameObject gluglug;
    public GameObject microwaveDoor;
    public GameObject plateJars;
    public GameObject[] microNum = new GameObject[3];
    public GameObject[] jars = new GameObject[12];

    protected internal bool alreadySolved;
    private System.Random random = new System.Random();

    private List<string> cookTime = new List<string>{};
    private Image[] microNumImg = new Image[3];
    private int jarIndex;

    private int colorIndex = 0;
    private string[] colors = new string[]{"red", "blue", "yellow"};
    private bool swapColor = true;
    private string currPart = "";
    protected internal bool newImg = true;
    private RectTransform puzzleRTT;
    private RectTransform puzzleRTB;
    private int hardCapNumParts = 1000;
    private int currNumParts = 0;
    private int currGS = 0;

    void Start(){
        pf = this;
        puzzles.SetActive(false);
        alreadySolved = ButtonFunctions.bf.isPuzzleSolved();
        if (microNum[0] != null){
            for (int i=0; i<microNum.Length; i++){
                microNumImg[i] = microNum[i].GetComponent<Image>();
            }
        }
        if (puzzleCursorTop != null){
            puzzleCursorTop.SetActive(false);
            puzzleCursorBottom.SetActive(false);
            puzzleRTT = puzzleCursorTop.GetComponent<RectTransform>();
            puzzleRTB = puzzleCursorBottom.GetComponent<RectTransform>();
        }
    }

    public void showPuzzleWindow(){
        if (!alreadySolved){
            puzzles.SetActive(true);
        }
    }
    public void hidePuzzleWindow(){
        puzzles.SetActive(false);
    }

    //BOMB
    public void cutIncorrectWire(){
        Bomb.bomb.detonate();
    }
    public void cutCorrectWire(){
        Bomb.bomb.defuse();
    }
    public void removeChip(){
        Bomb.bomb.defuse();
    }

    //RADIO
    public void increaseAmplitude(){
        WaveGenerator.wg.increaseAmplitude();
    }
    public void decreaseAmplitude(){
        WaveGenerator.wg.decreaseAmplitude();
    }
    public void increaseFrequency(){
        WaveGenerator.wg.increaseFrequency();
    }
    public void decreaseFrequency(){
        WaveGenerator.wg.decreaseFrequency();
    }
    public void square(){
        WaveGenerator.wg.drawSquare();
    }
    public void sawtooth(){
        WaveGenerator.wg.drawSawtooth();
    }
    public void triangle(){
        WaveGenerator.wg.drawTriangle();
    }
    public void sine(){
        WaveGenerator.wg.drawSine();
    }

    // MICROWAVE
    public void microwaveButton(string num){
        if (cookTime.Count >= 3){
            return;
            // what do microwaves do with too many numbers?
            // would it be a better mechanic to just erase the highest number and move everything up?
        }
        cookTime.Insert(0, num);
        
        for (int i=0; i< cookTime.Count; i++){
            microNumImg[2-i].sprite = Resources.Load<Sprite>("microwave/numbers/numbers-" + cookTime[i]);
        }
    }
    public void microwaveStart(){
        microwaveDoor.SetActive(true);
        // play hum audio?
        // when done, open door
        // on all items, swap for gluglug!
    }
    public void addFood(){
        string cur = Bookkeeper.bk.getCurrentCursor();
        if (cur.Length == 0 || jarIndex >= 12){
            return;
        }

        if (cur.Contains("-captured")){
            Image jar = jars[jarIndex].GetComponent<Image>();
            jar.sprite = Resources.Load<Sprite>("inventory/" + cur);
            jars[jarIndex].SetActive(true);
            jarIndex++;
            Inventory.inv.currToUsedItem("inventory/" + cur);
            // hide cursor
            // remove jar from inventory
        }
    }

    // MEDBAY
    public void blue(){
        swapColor = false;
        colorIndex = Array.IndexOf(colors, "blue");
        swapPuzzleCursor();
    }
    public void red(){
        swapColor = false;
        colorIndex = Array.IndexOf(colors, "red");
        swapPuzzleCursor();
    }
    public void yellow(){
        swapColor = false;
        colorIndex = Array.IndexOf(colors, "yellow");
        swapPuzzleCursor();
    }
    public void eraseAll(){
        int i = 0;
        while (bodyAnchor.transform.childCount > 1) {
            GameObject go = bodyAnchor.transform.GetChild(i).gameObject;
            if (go != puzzleCursorBottom){
                DestroyImmediate(go);
            }
            else{
                i++;
            }
        }
        ButtonFunctions.bf.hideCursor();
        currNumParts = 0;
    }
    public void flip(){
        if (currPart != ""){
            puzzleRTT.localScale = new Vector3(puzzleRTT.localScale.x*-1, 1, 1);
            puzzleRTB.localScale = new Vector3(puzzleRTB.localScale.x*-1, 1, 1);
        }
    }
    public void grow(float amt=1.5f){
        if (currPart != "" && currGS < 5){
            puzzleRTT.sizeDelta = new Vector3(puzzleRTT.sizeDelta.x * amt, puzzleRTT.sizeDelta.y * amt, 0);
            puzzleRTB.sizeDelta = new Vector3(puzzleRTB.sizeDelta.x * amt, puzzleRTB.sizeDelta.y * amt, 0);
            currGS++;
        }
    }
    public void layerDown(){
        int curr = puzzleRTB.GetSiblingIndex();
        if (curr == 0){
            return;
        }
        else{
            puzzleRTB.SetSiblingIndex(curr-1);
        }
    }
    public void layerUp(){
        int curr = puzzleRTB.GetSiblingIndex();
        if (curr == bodyAnchor.transform.childCount-1){
            return;
        }
        else{
            puzzleRTB.SetSiblingIndex(curr+1);
        }
    }
    public void shrink(float amt=1.5f){
        if (currPart != "" && currGS > -5){
            puzzleRTT.sizeDelta = new Vector3(puzzleRTT.sizeDelta.x / amt, puzzleRTT.sizeDelta.y / amt, 0);
            puzzleRTB.sizeDelta = new Vector3(puzzleRTB.sizeDelta.x / amt, puzzleRTB.sizeDelta.y / amt, 0);
            currGS--;
        }
    }
    public void trash(){
        currPart = "";
        swapColor = true;
        newImg = true;
        currGS = 0;
        puzzleRTT.localScale = new Vector3(1, 1, 1);
        puzzleRTB.localScale = new Vector3(1, 1, 1);
        swapPuzzleCursor();
    }
    public void antenna(){
        currPart = "assembly-antenna";
        handlePartClick();
    }
    public void arm(){
        currPart = "assembly-arm";
        handlePartClick();
    }
    public void eye(){
        currPart = "assembly-eye";
        handlePartClick();
    }
    public void head(){
        currPart = "assembly-head";
        handlePartClick();
    }
    public void leg(){
        currPart = "assembly-leg";
        handlePartClick();
    }
    public void mouth(){
        currPart = "assembly-mouth";
        handlePartClick();
    }
    public void tail(){
        currPart = "assembly-tail";
        handlePartClick();
    }
    public void torso(){
        currPart = "assembly-torso";
        handlePartClick();
    }

    private void handlePartClick(){
        if (swapColor){
            colorIndex = colorIndex+1 > 2 ? 0 : colorIndex+1;
            if (colorIndex == 0){
                shuffle();
            }
        }
        
        newImg = true;
        swapPuzzleCursor();
    }
    private void shuffle(){
        int i = colors.Length;
        while (i > 1){
            int t = random.Next(i);
            i--;
            string temp = colors[t];
            colors[t] = colors[i];
            colors[i] = temp;
        }
    }
    private void swapPuzzleCursor(){
        if (currPart != ""){
            string s = "medbed/assembly/" + currPart;
            s = currPart.Equals("assembly-mouth") || currPart.Equals("assembly-eye") ? s : s + "-" + colors[colorIndex];
            Image imgT = puzzleCursorTop.GetComponent<Image>();
            imgT.sprite = Resources.Load<Sprite>(s);
            Image imgB = puzzleCursorBottom.GetComponent<Image>();
            imgB.sprite = imgT.sprite;
            if (newImg){
                newImg = false;
                imgT.SetNativeSize();
                puzzleRTT.localScale = new Vector3(1, 1, 1);
                imgB.SetNativeSize();
                puzzleRTB.localScale = new Vector3(1, 1, 1);
                currGS = 0;
            }
            puzzleCursorTop.SetActive(true);
            puzzleCursorBottom.SetActive(true);
        }
        else{
            puzzleCursorTop.SetActive(false);
            puzzleCursorBottom.SetActive(false);
        }
    }
    public void addImage(){
        if (currNumParts >= hardCapNumParts || currPart.Equals("")){
            return; //maxed. stop adding stuff.
        }

        GameObject go = new GameObject();
        go.name = currPart;

        Image igo = go.AddComponent<Image>();
        string s = "medbed/assembly/" + currPart;
        s = currPart.Equals("assembly-mouth") || currPart.Equals("assembly-eye") ? s : s + "-" + colors[colorIndex];
        igo.sprite = Resources.Load<Sprite>(s);
        go.AddComponent(typeof(IHatJHat.UI.HideInvisible));

        RectTransform rgo = go.GetComponent<RectTransform>();
        rgo.SetParent(bodyAnchor.transform);
        rgo.SetSiblingIndex(puzzleRTB.GetSiblingIndex()); //shove bottom cursor up one layer
        rgo.sizeDelta = puzzleRTB.sizeDelta;
        rgo.position = puzzleRTB.position;
        rgo.localScale = puzzleRTB.localScale;

        go.SetActive(true);
        currNumParts++;
    }
}