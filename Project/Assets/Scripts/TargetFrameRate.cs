using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TargetFrameRate : MonoBehaviour
{
    // 144 prepisat na konci na 30
    void Start() {
        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = 144;   
    }
}
 