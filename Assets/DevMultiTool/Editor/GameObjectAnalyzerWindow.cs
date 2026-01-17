using UnityEditor;
using UnityEngine;
using System.Collections.Generic;
using System;

public class GameObjectAnalyzerWindow : EditorWindow
{
    private List<List<string>> reportList = new List<List<string>>();
    private Vector2 scrollPosition;
    private bool containsGameObjects;

    public void SetReport(string report)
    {
        reportList.Clear();
        containsGameObjects = report.Contains("GameObject:");

        if (containsGameObjects)
        {
            string[] reportSections = report.Split(new string[] { "GameObject:" }, StringSplitOptions.RemoveEmptyEntries);
            for (int i = 0; i < reportSections.Length; i++)
            {
                var lines = new List<string>(reportSections[i].Split('\n'));
                if (!string.IsNullOrEmpty(lines[0].Trim()))
                {
                    lines[0] = "GameObject:" + lines[0].Trim();
                    reportList.Add(lines);
                }
                else if (lines.Count > 1)
                {
                    lines.RemoveAt(0);
                    reportList.Add(lines);
                }
            }
        }
        else
        {
            reportList.Add(new List<string>(report.Split('\n')));
        }
    }

    void OnGUI()
    {
        GUILayout.Label("ANALYZER REPORT", EditorStyles.boldLabel);

        scrollPosition = EditorGUILayout.BeginScrollView(scrollPosition, GUILayout.Width(position.width), GUILayout.Height(position.height - 50));

        GUIStyle style = new GUIStyle(GUI.skin.label);
        style.richText = true;
        style.wordWrap = true;

        GUIStyle gameObjectNameStyle = new GUIStyle(GUI.skin.label);
        gameObjectNameStyle.richText = true;
        gameObjectNameStyle.wordWrap = true;
        gameObjectNameStyle.normal.textColor = new Color(0, 1, 0);
        gameObjectNameStyle.fontSize = 16;

        foreach (List<string> reportSection in reportList)
        {
            if (reportSection.Count > 0)
            {
                if (containsGameObjects && reportSection[0].StartsWith("GameObject:"))
                {
                    GUILayout.Label(reportSection[0], gameObjectNameStyle);
                }
                else
                {
                    GUILayout.Label(reportSection[0], style);
                }

                for (int i = 1; i < reportSection.Count; i++)
                {
                    GUILayout.Label(reportSection[i], style);
                }
            }
        }

        EditorGUILayout.EndScrollView();

        EditorGUILayout.BeginHorizontal();
        GUILayout.Label("GameObjects in report: " + (containsGameObjects ? (reportList.Count - 1).ToString() : "N/A"));
        if (containsGameObjects && reportList.Count > 100)
        {
            GUIStyle warningStyle = new GUIStyle(GUI.skin.label);
            warningStyle.richText = true;
            warningStyle.normal.textColor = new Color(1, 0, 0);
            //  GUILayout.BeginHorizontal();
            // GUILayout.Label("<b>Warning:</b> More than 100 GameObjects", warningStyle);
            if (reportList.Count > 199)
            {
                GUILayout.Label("<b>Warning:</b> Not all objects reported. You selected more than 200. Please select less", warningStyle);
            }
            //  GUILayout.EndHorizontal();
        }
        if (GUILayout.Button("Close", GUILayout.Width(230), GUILayout.Height(20)))
        {
            Close();
        }
        EditorGUILayout.EndHorizontal();
    }
}