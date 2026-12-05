using UnityEngine;
using System.IO;
using System.Collections.Generic;
using System;
using System.Linq;
using CsvHelper;
using System.Globalization;

public class DataReader : MonoBehaviour
{
    [SerializeField] protected TextAsset dataFile;

    private Dictionary<int, GameAge> ages = new Dictionary<int, GameAge>();

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //read CSV file into GameAge objects and add to the dictionary
        ReadCSV(dataFile);
    }

    private void ReadCSV(TextAsset csvFile)
    {
        using (var reader = new StringReader(csvFile.text))
        using (var csv = new CsvReader(reader, CultureInfo.InvariantCulture))
        {
            // Read header row first
            csv.Read();
            csv.ReadHeader();

            while (csv.Read()) //move through each row in the csv file
            {
                GameAge ageData = new GameAge();

                ageData.age = csv.TryGetField<int>("Age", out int n) ? n : 0;
                ageData.description = csv.TryGetField<string>("Description", out string s1) ? s1 : "Unknown";
                ageData.useAi = csv.TryGetField<string>("Choice1", out string s2) ? s2 : "Unknown";
                ageData.noAi = csv.TryGetField<string>("Choice2", out string s3) ? s3 : "Unknown";
                ageData.noText = csv.TryGetField<string>("noText", out string s4) ? s4 : "Unknown";
                ageData.yesText = csv.TryGetField<string>("yesText", out string s5) ? s5 : "Unknown";
                ageData.aiPositive = csv.TryGetField("aiPositive", out string raw) && (raw.Trim().ToLower() == "yes");
                ageData.yes1Text = csv.TryGetField<string>("yes1", out string s6) ? s6 : "Unknown";
                ageData.yes2Text = csv.TryGetField<string>("yes2", out string s7) ? s7 : "Unknown";
                ageData.yes3Text = csv.TryGetField<string>("yes3", out string s8) ? s8 : "Unknown";
                ageData.yes4Text = csv.TryGetField<string>("yes4", out string s9) ? s9 : "Unknown";
                ageData.yesCorrect = csv.TryGetField<int>("yesNumCorrect", out int n1) ? n1 : 0;
                ageData.no1Text = csv.TryGetField<string>("no1", out string s10) ? s10 : "Unknown";
                ageData.no2Text = csv.TryGetField<string>("no2", out string s11) ? s11 : "Unknown";
                ageData.no3Text = csv.TryGetField<string>("no3", out string s12) ? s12 : "Unknown";
                ageData.no4Text = csv.TryGetField<string>("no4", out string s13) ? s13 : "Unknown";
                ageData.noCorrect = csv.TryGetField<int>("noNumCorrect", out int n2) ? n2 : 0;
                ageData.correctAdvance = csv.TryGetField<int>("correctAdvanceTiles", out int n3) ? n3 : 0;
                ageData.incorrectAdvance = csv.TryGetField<int>("incorrectAdvanceTiles", out int n4) ? n4 : 0;
                ageData.correctHealth = csv.TryGetField<int>("correctAdvanceHealth", out int n5) ? n5 : 0;
                ageData.incorrectHealth = csv.TryGetField<int>("incorrectAdvanceHealth", out int n6) ? n6 : 0;
                ageData.correctRelationship = csv.TryGetField<int>("correctAdvanceRelationship", out int n7) ? n7 : 0;
                ageData.incorrectRelationship = csv.TryGetField<int>("incorrectAdvanceRelationship", out int n8) ? n8 : 0;

                Debug.Log("Row Description: " + ageData.description);
                ages.Add(ageData.age, ageData);
            }
            Debug.Log("Read " + ages.Count.ToString() + " rows to create dictionary of ageData objects.");
        }
    }

    public GameAge getAgeData(int age)
    {
        return ages[age];
    }
}

public class GameAge
{
    public int age { get; set; }
    public string description { get; set; }
    public string useAi { get; set; }
    public string noAi { get; set; }

    public string noText { get; set; }
    public string yesText { get; set; }
    public bool aiPositive { get; set; }

    public string yes1Text { get; set; }
    public string yes2Text { get; set; }
    public string yes3Text { get; set; }
    public string yes4Text { get; set; }
    public int yesCorrect { get; set; }

    public string no1Text { get; set; }
    public string no2Text { get; set; }
    public string no3Text { get; set; }
    public string no4Text { get; set; }
    public int noCorrect { get; set; }

    public int correctAdvance { get; set; }
    public int incorrectAdvance { get; set; }
    public int correctHealth { get; set; }
    public int incorrectHealth { get; set; }
    public int correctRelationship { get; set; }
    public int incorrectRelationship { get; set; }
}
