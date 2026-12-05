using UnityEngine;
using System;
using System.Collections;
using System.Linq;
using UnityEngine.UI;
using TMPro;

public class PlayerController : MonoBehaviour
{
    [SerializeField] protected QuizController quizController;
    [SerializeField] protected float moveTime = 2f;
    [SerializeField] protected GameObject healthBar;
    [SerializeField] protected GameObject relationshipBar;
    [SerializeField] protected GameObject LocationNodes;

    private int currentAge;
    private int currentHealth;
    private int relationshipScore;

    private string playerName;
    private int[] ageList = { 0, 3, 5, 8, 11, 13, 16, 18, 20, 21, 23, 26, 29, 33, 35, 38, 40, 42, 45, 48, 50, 53, 55, 57, 60, 63, 66, 71, 74, 76, 80, 82, 85, 87, 90, 91, 93, 96, 99 };

    void Start()
    {
        resetGame();
    }

    public void resetGame()
    {
        //reset all variables
        currentAge = 0;
        currentHealth = 75;
        relationshipScore = 50;

        //make sure the health and relationship bars are visually reset
        updateHealthBar();
        updateRelationshipBar();

        //move the player to the very first position
        this.transform.position = LocationNodes.transform.GetChild(0).position;
    }

    IEnumerator movePlayer(Vector3 startPos, Vector3 endPos, float time)
    {
        for (float t = 0; t < 1; t += Time.deltaTime / time)
        {
            transform.position = Vector3.Lerp(startPos, endPos, t);
            yield return null;
        }
    }

    public void updatePlayer(int ageDelta, int healthDelta, int relationshipDelta)
    {
        currentAge += ageDelta;
        currentHealth += healthDelta;
        if (currentHealth > 100) currentHealth =
        relationshipScore += relationshipDelta;

        //get the closest number in the list of possible ages to the actual age of the player
        Debug.Log("Initial updated age: " + currentAge.ToString());
        int closest = ageList.OrderBy(n => Math.Abs(n - currentAge)).First();
        currentAge = closest;
        Debug.Log("Updating age to: " + currentAge.ToString());

        //change the health and relationship bars to match the new health and relationship levels
        updateHealthBar();
        updateRelationshipBar();

        //get the transform of the empty gameobject on top of the square for the player's current age
        Vector3 ageMarker = LocationNodes.transform.Find("Age " + currentAge.ToString()).position;

        //move the player to the current age-space
        StartCoroutine(movePlayer(this.transform.position, ageMarker, moveTime));
    }

    private void updateHealthBar()
    {
        //TODO: possibly animate the bar going up?
        Image healthbarFill = healthBar.transform.GetChild(1).GetComponent<Image>();
        healthbarFill.fillAmount = (float)currentHealth / 100f;
        TMP_Text healthbarLabel = healthBar.transform.GetChild(3).GetComponent<TMP_Text>();
        healthbarLabel.SetText(currentHealth.ToString() + "%");
    }

    private void updateRelationshipBar()
    {
        //TODO: possibly animate the bar going up?
        Image relationshipbarFill = relationshipBar.transform.GetChild(1).GetComponent<Image>();
        relationshipbarFill.fillAmount = (float)relationshipScore / 100f;
        TMP_Text relationshipbarLabel = relationshipBar.transform.GetChild(3).GetComponent<TMP_Text>();
        relationshipbarLabel.SetText(relationshipScore.ToString() + "%");
    }

    public int getAge()
    {
        return currentAge;
    }

    public int getRelationship()
    {
        return relationshipScore;
    }

    public int getHealth()
    {
        return currentHealth;
    }

}
