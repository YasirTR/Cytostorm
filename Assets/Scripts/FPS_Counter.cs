using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class FPS_Counter : MonoBehaviour
{
    public TextMeshProUGUI fpsText;
    private float deltaTime = 0.0f;
    private int frameCount = 0;
    private float fpsSum = 0.0f;
    private float refreshRate = 0.5f; // FPS her 0.5 saniyede bir güncellenecek

    void Update()
    {
        deltaTime += (Time.unscaledDeltaTime - deltaTime) * 0.1f;
        float fps = 1.0f / deltaTime;

        fpsSum += fps;
        frameCount++;

        // Belirli aralýklarla FPS'yi güncelle
        if (Time.time >= refreshRate)
        {
            float avgFPS = fpsSum / frameCount;
            fpsText.text = "FPS: " + Mathf.Ceil(avgFPS).ToString();

            // Sýfýrla
            frameCount = 0;
            fpsSum = 0;
            refreshRate += 0.5f; // Bir sonraki güncelleme zamaný
        }

    }
}
