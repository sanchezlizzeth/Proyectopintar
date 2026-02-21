using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.Interaction.Toolkit;

public class Draw : MonoBehaviour
{
    // Variables públicas
    public InputActionReference drawInput;
    public Transform drawPositionSource;
    public float lineWidth = 0.03f;
    public Material lineMaterial;
    public float distanceThreshold = 0.05f;

    // Variables privadas
    private List<Vector3> currentLinePositions = new List<Vector3>();
    private bool isDrawing = false;
    private LineRenderer currentLine;

    void Update()
    {
        float triggerValue = drawInput.action.ReadValue<float>();
        bool isPressed = triggerValue > 0.1f;

        if (!isDrawing && isPressed)
        {
            StartDrawing();
        }
        else if (isDrawing && !isPressed)
        {
            StopDrawing();
        }
        else if (isDrawing && isPressed)
        {
            UpdateDrawing();
        }
    }

    public void SetLineMaterial(Material mat)
    {
        lineMaterial = mat;
    }


    void StartDrawing()
    {
        isDrawing = true;

        GameObject lineObj = new GameObject("Line");
        currentLine = lineObj.AddComponent<LineRenderer>();

        currentLine.useWorldSpace = true;
        currentLine.material = lineMaterial;
        currentLine.startWidth = lineWidth;
        currentLine.endWidth = lineWidth;

        currentLinePositions.Clear();
        UpdateLine();
    }

    void UpdateLine()
    {
        currentLinePositions.Add(drawPositionSource.position);
        currentLine.positionCount = currentLinePositions.Count;
        currentLine.SetPositions(currentLinePositions.ToArray());
    }

    void StopDrawing()
    {
        isDrawing = false;
        currentLinePositions.Clear();
        currentLine = null;
    }

    void UpdateDrawing()
    {
        if (currentLine == null || currentLinePositions.Count == 0)
            return;

        Vector3 lastPosition = currentLinePositions[currentLinePositions.Count - 1];

        if (Vector3.Distance(lastPosition, drawPositionSource.position) > distanceThreshold)
        {
            UpdateLine();
        }
    }
}