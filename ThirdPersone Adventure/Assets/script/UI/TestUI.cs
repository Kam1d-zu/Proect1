using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TestUI : MonoBehaviour
{
    [SerializeField] private Toggle toggle;
    [SerializeField] private Slider slider;
    [SerializeField] private TMP_Dropdown dropdown;
    void Start()
    {
//        toggle.onValueChanged.AddListener(Toggle);
  //      slider.onValueChanged.AddListener(Slider);
    //    dropdown.onValueChanged.AddListener(Dropdown);
      //  dropdown.options.Add(new TMP_Dropdown.OptionData("Ultra"));
    }

    public void Dropdown(int value)
    {
        switch (value)
        {
            case 0:
                Debug.Log("Low Graphics settings");
                break;
            case 1:
                Debug.Log("Medium Graphics settings");
                break;
            case 2:
                Debug.Log("High Graphics settings");
                break;
            case 3:
                Debug.Log("Ultra Graphics settings");
                break;
        }
    }

    private void Slider(float value)
    {
        Debug.Log(value);
    }
    private void Toggle(bool isOn)
    {
        if (isOn)
        {
            Debug.Log("On");  
        }
        else
        {
            Debug.Log("Off");
        }
    }
    
}
