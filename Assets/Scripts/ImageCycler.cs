using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ImageCycler : MonoBehaviour
{
    public List<Sprite> spriteList;
    private int curSpriteID;
    private Image imageComp;
    
    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        curSpriteID = 0;
        imageComp = GetComponent<Image>();
        Cursor.visible = false;
    }

    // Update is called once per frame
    void Update()
    {
        transform.position = Input.mousePosition;
    }

    public void CycleImage()
    {
        curSpriteID++;
        if (curSpriteID == spriteList.Count) 
        {
            curSpriteID = 0;
        }
        imageComp.sprite = spriteList[curSpriteID];
    }

}
