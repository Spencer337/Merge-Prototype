using UnityEngine;

public class ButtonManager : MonoBehaviour
{
    public ItemSlot leftSlot;
    public ItemSlot rightSlot;
    public GameObject Button;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (leftSlot.isFilled == true && rightSlot.isFilled == true)
        {
            Button.SetActive(true);
        }
    }

    public void SetInactive()
    {
        leftSlot.isFilled = false;
        rightSlot.isFilled = false;
        Button.SetActive(false);
    }
}
