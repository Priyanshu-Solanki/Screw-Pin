using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{

    public static GameManager instance;

    public Vector3 extraPinPosition;
    public Vector3 colorPinPosition;

    public int extraPinCount = 0;
    public int colorPinCount = 0;

    public GameObject[] extraPins;

    public string currentColorType;

    public GameObject[] holeBlocks;
    public int currentBlock;

    public Vector3 extraPinOriginalPos;
    public Vector3 colorPinOriginalPos;

    public string[] colors = { "red", "blue", "green", "yellow", "grey", "pink", "purple", "orange" };
    public bool[] isSpaceOccupied;

    private void Awake()
    {
        if (instance == null)
            instance = this;
    }

    private void Start()
    {
        extraPinOriginalPos = extraPinOriginalPos;
        colorPinOriginalPos = colorPinPosition;

        currentColorType = colors[currentBlock];
    }

    public void ChangeBlock()
    {
        holeBlocks[currentBlock].SetActive(false);
        currentBlock += 1;
        holeBlocks[currentBlock].SetActive(true);
        colorPinCount = 0;
        colorPinPosition = colorPinOriginalPos;
        currentColorType = colors[currentBlock];

        for(int i=0;i<extraPins.Length;i++)
        {
            if(extraPins[i].gameObject &&  extraPins[i].gameObject.GetComponent<Pin>().type.ToString() == currentColorType)
            {
                colorPinCount++;
                extraPins[i].gameObject.transform.position = colorPinPosition;
                colorPinPosition += new Vector3(0.88f, 0f, 0f);

                extraPins[i].gameObject.transform.parent = holeBlocks[currentBlock].transform;

                isSpaceOccupied[i] = false;
            }

            if (colorPinCount >= 3)
                ChangeBlock();
        }
    }
}
