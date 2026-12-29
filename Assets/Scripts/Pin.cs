using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Pin : MonoBehaviour
{
    public enum Type
    {
        red,
        blue,
        green,
        yellow,
        grey,
        orange,
        pink,
        purple
    }

    public Type type;
    public bool isPressed = false;
    private void OnMouseDown()
    {
        if(!isPressed)
        {
            if (type.ToString() == GameManager.instance.currentColorType)
            {
                transform.position = GameManager.instance.colorPinPosition;
                GameManager.instance.colorPinPosition += new Vector3(0.88f, 0f, 0f);
                GameManager.instance.colorPinCount += 1;

                transform.parent = GameManager.instance.holeBlocks[GameManager.instance.currentBlock].transform;

                if (GameManager.instance.colorPinCount == 3)
                    Invoke("Change", 1f);

            }
            else
            {
                int i = 0;
                while (i < GameManager.instance.isSpaceOccupied.Length)
                {
                    if (GameManager.instance.isSpaceOccupied[i] == false)
                    {
                        break;
                    }
                    else
                    {
                        i++;
                    }
                }

                if (i >= GameManager.instance.isSpaceOccupied.Length)
                {
                    Debug.Log("GameOver");
                    return;
                }

                transform.position = GameManager.instance.extraPinPosition + new Vector3(i, 0f, 0f);
                GameManager.instance.isSpaceOccupied[i] = true;
                GameManager.instance.extraPinCount += 1;

                GameManager.instance.extraPins[i] = gameObject;
            }

            isPressed = true;
        }   
    }

    public void Change()
    {
        GameManager.instance.ChangeBlock();
    }
}
