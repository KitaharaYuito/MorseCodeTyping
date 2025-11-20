using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Collections.LowLevel.Unsafe;
using UnityEngine;
using UnityEngine.UI;

public class Setting : MonoBehaviour
{
    public Color _typedColor, _typingColor, _unTypedColor, _completeColor;
    public static Color typedColor, typingColor, unTypedColor, completeColor;
    void Awake(){
        DontDestroyOnLoad(this.gameObject);

        typedColor = _typedColor;
        typingColor = _typingColor;
        unTypedColor = _unTypedColor;
        completeColor = _completeColor;
    }

}
