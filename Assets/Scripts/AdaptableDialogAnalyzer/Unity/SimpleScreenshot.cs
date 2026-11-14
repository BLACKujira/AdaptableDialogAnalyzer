using System;
using System.IO;
using UnityEngine;
using MonoBehaviour = UnityEngine.MonoBehaviour;

namespace AdaptableDialogAnalyzer.Unity
{
    public class SimpleScreenshot : MonoBehaviour
    {
        [Header("Settings")]
        public string saveFolder = "C:\\Users\\KUROKAWA_KUJIRA\\Desktop";

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.F12))
            {
                TakeScreenshot();
            }
        }

        private void TakeScreenshot()
        {
            try
            {
                // Ensure the directory exists
                Directory.CreateDirectory(saveFolder);

                // Generate filename with timestamp
                string fileName = $"Screenshot_{DateTime.Now:yyyyMMdd_HHmmss_fff}.png";
                string filePath = Path.Combine(saveFolder, fileName);

                // Capture screenshot
                ScreenCapture.CaptureScreenshot(filePath);

                Debug.Log($"Screenshot saved: {filePath}");
            }
            catch (Exception e)
            {
                Debug.LogError($"Failed to take screenshot: {e.Message}");
            }
        }
    }
}