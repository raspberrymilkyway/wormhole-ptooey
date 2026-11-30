using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections.Generic;

public class InventoryScene : MonoBehaviour
{
    // handle items scattered around the scene and the inventory ui in a scene
    public static InventoryScene isc;

    public List<string> itemPaths = new List<string>{};
    public List<GameObject> itemObjects = new List<GameObject>{};
    public GameObject inventory;
    public GameObject background;
    public Button leftArrow;
    public Button rightArrow;
    public Image cursor;

    private int invInd = 0; //max 5
    private int xMod = 0;
    private int yPad = 85;

    void Start(){
        isc = this;
        for (int i=0; i<itemPaths.Count; i++){
            bool show = Inventory.inv.isItemLoose(itemPaths[i]);
            bool keepBase = Inventory.inv.shouldBaseStay(itemPaths[i]);
            if (!show && keepBase){
                show = true;
                ((ClickableClick)itemObjects[i].GetComponent("ClickableClick")).inventoryItem = false;
            }
            itemObjects[i].SetActive(show);
        }
        cursor.gameObject.SetActive(false);
        addItemBackgrounds();
        setInventory();
    }

    protected internal void obtainItem(string path){
        itemObjects[itemPaths.IndexOf(path)].SetActive(false);
        Inventory.inv.looseToCurrItem(path);
    }

    protected internal void setInventory(){
        List<string> curr = Inventory.inv.getCurrItems();
        int currInv = Bookkeeper.bk.getInventoryIndex();
        int i = currInv*5;
        arrowClickable(curr.Count, currInv);

        for (int j=0; i<curr.Count && j<5; j++){
            string name = curr[i].Split("/", 2)[1].Replace("/", "_");
            addItemToDisplay(curr[i], name);
            i++;
        }
    }

    protected internal void swapInventory(){
        List<string> curr = Inventory.inv.getCurrItems();
        int currInv = Bookkeeper.bk.getInventoryIndex();
        while (inventory.transform.childCount > 0){
            GameObject go = inventory.transform.GetChild(0).gameObject;
            DestroyImmediate(go);
            // repurposing would mean changing the listeners over too
            // destroying and readding seems simpler for me, although idk how efficient it is in comparison
            // only 5 objects max though, so it likely doesn't matter much here
        }
        invInd = 0;

        int i=currInv*5;
        arrowClickable(curr.Count, currInv);

        for (int j=0; i<curr.Count && j<5; j++){
            string name = curr[i].Split("/", 2)[1].Replace("/", "_");
            addItemToDisplay(curr[i], name);
            i++;
        }
    }

    protected internal void addItemBackgrounds(){
        for (int i=0; i<5; i++){
            GameObject itemBg = new GameObject();
            itemBg.name = "bg" + i;

            Image bimg = itemBg.AddComponent<Image>();
            bimg.sprite = Resources.Load<Sprite>("inventory/inventory-square");

            RectTransform brt = itemBg.GetComponent<RectTransform>();
            brt.SetParent(background.transform); //store in background
            brt.sizeDelta = new Vector3(175, 165, 0);
            brt.position = new Vector3(inventory.transform.position.x + xMod, inventory.transform.position.y - yPad - 180*i, 0); //but don't use background for calculations
        }
    }

    protected internal void addItemToDisplay(string path, string name){
        if (invInd < 5){
            GameObject item = new GameObject();
            item.name = name;

            Image iimg = item.AddComponent<Image>();
            iimg.sprite = Resources.Load<Sprite>(path);

            Button ibut = item.AddComponent<Button>();
            ibut.onClick.AddListener(() => ButtonFunctions.bf.changeCursor(name));

            RectTransform irt = item.GetComponent<RectTransform>();
            irt.SetParent(inventory.transform);
            irt.sizeDelta = new Vector3(150, 150, 0); //resize image
            irt.position = new Vector3(inventory.transform.position.x + xMod, inventory.transform.position.y - yPad - 180*invInd, 0);

            item.SetActive(true);
            invInd++;
        }
        else{
            rightArrow.interactable = true;
        }
    }

    protected internal void removeItemFromDisplay(int index, string path=""){
        if (index < 0){
            for (int i=0; i<inventory.transform.childCount; i++){
                if (inventory.transform.GetChild(index).gameObject.name.Equals(path)){
                    index = i;
                    break;
                }
            }
        }
        GameObject go = inventory.transform.GetChild(index).gameObject;
        DestroyImmediate(go);
        invInd--;
        int x = (int)Mathf.Floor(invInd/5);
        int currInv = Bookkeeper.bk.getInventoryIndex();
        if (x != currInv){
            // swap inventory page
            Bookkeeper.bk.setInventoryIndex(x);
            // load in page
            swapInventory();
        }
        else{
            rightArrow.interactable = false;
            for (int i=index; i<inventory.transform.childCount; i++){
                RectTransform rt = inventory.transform.GetChild(i).gameObject.GetComponent<RectTransform>();
                rt.position = new Vector3(inventory.transform.position.x + xMod, inventory.transform.position.y - yPad - 180*i, 0);
            }
            if (currInv*5 + invInd < Inventory.inv.getCountCurrItems()){
                string item = Inventory.inv.getCurrItem(currInv*5 + invInd);
                string name = item.Split("/", 2)[1].Replace("/", "_");
                addItemToDisplay(item, name);
            }
        }
    }

    
    private void arrowClickable(int currCt, int currInv){
        float floor = Mathf.Floor(currCt/5);

        if (currInv == floor || (currInv == floor-1 && currCt%5 == 0)){
            rightArrow.interactable = false;
        }
        else if (currInv < floor){
            rightArrow.interactable = true;
        }
        if (currInv == 0){
            leftArrow.interactable = false;
        }
        else{
            leftArrow.interactable = true;
        }
    }
}