using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;

public class CommonUtility : MonoBehaviour
{
    public static string LoadTextFromFile(string filename)
    {
        return File.ReadAllText(System.IO.Path.Combine(Application.streamingAssetsPath, filename));
    }


    public static void SaveTextToFile(string filename, string text)
    {
        File.WriteAllText(System.IO.Path.Combine(Application.streamingAssetsPath, filename), text);
    }
}
