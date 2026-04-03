using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

public class AlertSystem : MonoBehaviour
{
    [SerializeField] private GameObject DetectedByCamUI;

    private HashSet<SecurityCamera> activeCameras = new HashSet<SecurityCamera>();

    private void Update()
    {
        DetectedByCamUI.SetActive(activeCameras.Count > 0);
    }

    public void ReportDetection(SecurityCamera cam)
    {
        if (!activeCameras.Contains(cam))
            activeCameras.Add(cam);
    }
    public void ReportNoDetection(SecurityCamera cam)
    {
        if (activeCameras.Contains(cam))
            activeCameras.Remove(cam);
    }
}
