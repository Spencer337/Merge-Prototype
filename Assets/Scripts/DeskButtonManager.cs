using UnityEngine;

public class DeskButtonManager : MonoBehaviour
{
    public ItemSlot leftSlot;
    public ItemSlot rightSlot;
    public GameObject halfButton;
    public GameObject fullButton;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (leftSlot.isFilled == true && rightSlot.isFilled == true)
        {
            fullButton.SetActive(true);
            halfButton.SetActive(false);
        }
        else if (leftSlot.isFilled == true || rightSlot.isFilled == true)
        {
            fullButton.SetActive(false);
            halfButton.SetActive(true);
        }

    }

    public void SetInactive()
    {
        leftSlot.isFilled = false;
        rightSlot.isFilled = false;
        fullButton.SetActive(false);
        halfButton.SetActive(false);
    }
}
