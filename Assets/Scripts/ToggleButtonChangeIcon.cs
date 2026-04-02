using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.UI;
public class ToggleButtonChangeIcon : MonoBehaviour
{
   [SerializeField] private Sprite icon1;
   [SerializeField] private Sprite icon2;
   [SerializeField] private Toggle toggle;
   [SerializeField] private Image image;

    private void Awake()
    {
        SetImage(toggle.isOn);
        toggle.onValueChanged.AddListener(SetImage);
    }

    void SetImage(bool isOn)
    {
        if(isOn)
        {
            image.sprite = icon1;
        }
        else
        {
            image.sprite = icon2;
        }
    }
}
