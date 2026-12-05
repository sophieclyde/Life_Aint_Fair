using UnityEngine;
using UnityEngine.UI;
using System;
using System.Linq;
using TMPro;
using UnityEngine.SceneManagement;
using System.Collections;
using System.Collections.Generic;

public class QuizController : MonoBehaviour
{
    [SerializeField] bool Demo_Mode;

    [Header("Main Sections & Player Objects")]
    [SerializeField] protected PlayerController player;
    [SerializeField] protected GameObject mainGame;
    [SerializeField] protected GameObject mainGameNextButton;
    [SerializeField] protected GameObject QuizScreens;

    [Header("Buttons & Color-changing Objects")]
    [SerializeField] protected Image HeaderBar;
    [SerializeField] protected UBHover NextButton;
    [SerializeField] protected Image SeeChoicesButton;
    [SerializeField] protected Image SubmitButton1;
    [SerializeField] protected Image AwesomeButton;
    [SerializeField] protected Image StrikeButton;
    [SerializeField] protected Image SubmitButton2;

    [Header("Changable Text Objects")]
    [SerializeField] protected TMP_Text TitleText;
    [SerializeField] protected TMP_Text DescriptionText;
    [SerializeField] protected TMP_Text Option1Text;
    [SerializeField] protected TMP_Text Option2Text;
    [SerializeField] protected TMP_Text PositiveResultText;
    [SerializeField] protected TMP_Text NegativeResultText;
    [SerializeField] protected TMP_Text QuizOption1Text;
    [SerializeField] protected TMP_Text QuizOption2Text;
    [SerializeField] protected TMP_Text QuizOption3Text;
    [SerializeField] protected TMP_Text QuizOption4Text;

    [Header("Quiz Sections & Other Screens")]
    [SerializeField] protected GameObject Background;
    [SerializeField] protected GameObject InitialQuestion;
    [SerializeField] protected GameObject DecisionPage;
    [SerializeField] protected UBHover AIOption1;
    [SerializeField] protected UBHover AIOption2;
    [SerializeField] protected GameObject DecisionResultsAnimation;
    [SerializeField] protected GameObject GoodResultsPage;
    [SerializeField] protected GameObject BadResultsPage;
    [SerializeField] protected GameObject Quiz;
    [SerializeField] protected UBHover QuizOption1;
    [SerializeField] protected UBHover QuizOption2;
    [SerializeField] protected UBHover QuizOption3;
    [SerializeField] protected UBHover QuizOption4;
    [SerializeField] protected GameObject FinalScreen;

    private DataReader dataReader;
    private GameAge currentAgeData;
    private Color currentColor;

    private bool usedAI;
    private bool correctAIAnswer;
    private int quizAnswer;
    private int[] blueAges = {8, 18, 26, 38, 48, 57, 71, 90, 99};
    private int[] redAges = {5, 13, 21, 33, 42, 55, 63, 74, 85, 93};
    private int[] turquoiseAges = {3, 16, 35, 45, 53, 66, 76, 87, 96};
    private int[] yellowAges = {0, 11, 20, 29, 40, 50, 60, 82, 91, 100};

    public void StartFirstRound()
    {
        //read all age information into the game on start
        dataReader = GameObject.FindFirstObjectByType<DataReader>();
        currentAgeData = dataReader.getAgeData(0);
    }

    public void StartNextRound()
    {
        if ((player.getAge() >= 8) && (Demo_Mode)) //Only three rounds in the demo version of the game
        {
            EndGame();
            QuizScreens.SetActive(false);
            InitialQuestion.SetActive(false);
            mainGame.SetActive(false);
        }

        currentAgeData = dataReader.getAgeData(player.getAge());
        Debug.Log("The player's current age is: " + player.getAge().ToString());

        //set the color to the color range matching the age/gameboard color for that age
        if (yellowAges.Contains(player.getAge()))
        {
            currentColor = new Color32(210, 170, 78, 255); //yellow
        } else if (blueAges.Contains(player.getAge()))
        {
            currentColor = new Color32(1, 7, 60, 255); //blue
        } else if (turquoiseAges.Contains(player.getAge()))
        {
            currentColor = new Color32(30, 107, 116, 255); //turquoise
        } else
        {
            currentColor = new Color32(143, 15, 22, 255); //red
        }
        colorAllSections();

        //fill all quiz screens with the correct text
        setTextFromDatasheet();

        //enable quiz screens
        //QuizScreens.SetActive(true);
        //mainGame.SetActive(false);
        //InitialQuestion.SetActive(true);
    }

    private void colorAllSections()
    {
        //Change all color-able colors for the quiz to the color matching the position on the gameboard
        HeaderBar.color = currentColor;
        SeeChoicesButton.color = currentColor;
        SubmitButton1.color = currentColor;
        SubmitButton2.color = currentColor;
        AwesomeButton.color = currentColor;
        StrikeButton.color = currentColor;
    }

    private void setTextFromDatasheet()
    {
        TitleText.text = "Age " + player.getAge().ToString();
        DescriptionText.text = currentAgeData.description;
        Option1Text.text = "Option 1: " + currentAgeData.useAi;
        Option2Text.text = "Option 2: " + currentAgeData.noAi;
        if (currentAgeData.aiPositive)
        {
            PositiveResultText.text = currentAgeData.yesText;
            NegativeResultText.text = currentAgeData.noText;
        }
        else
        {
            PositiveResultText.text = currentAgeData.noText;
            NegativeResultText.text = currentAgeData.yesText;
        }
    }

    private void setQuizOptions(bool aiChosen)
    { 
        //set visible choices based on if the player used AI or not this round
        if (aiChosen)
        {
            QuizOption1Text.text = "A) " + currentAgeData.yes1Text;
            QuizOption2Text.text = "B) " + currentAgeData.yes2Text;
            QuizOption3Text.text = "C) " + currentAgeData.yes3Text;
            QuizOption4Text.text = "D) " + currentAgeData.yes4Text;
        }
        else
        {
            QuizOption1Text.text = "A) " + currentAgeData.no1Text;
            QuizOption2Text.text = "B) " + currentAgeData.no2Text;
            QuizOption3Text.text = "C) " + currentAgeData.no3Text;
            QuizOption4Text.text = "D) " + currentAgeData.no4Text;
        }
    }

    public void submitAIChoice()
    {
        if (currentAgeData.aiPositive && usedAI)
        {
            GoodResultsPage.SetActive(true);
            correctAIAnswer = true;
        } else if (!currentAgeData.aiPositive && !usedAI)
        {
            GoodResultsPage.SetActive(true);
            correctAIAnswer = true;
        }
        else
        {
            BadResultsPage.SetActive(true);
            correctAIAnswer = false;
        }
    }

    public void acknowledge()
    {
        Quiz.SetActive(true);
    }

    public void answerYesAI()
    {
        usedAI = true;
        setQuizOptions(true);
    }

    public void answerNoAI()
    {
        usedAI = false;
        setQuizOptions(false);
    }

    public void setQuizAnswer(int questionNum)
    {
        int quizAnswer = questionNum;
    }

    public void highlightCorrectAnswer()
    {
        int correctAnswer;

        if (usedAI)
        {
            correctAnswer = currentAgeData.yesCorrect;
        }
        else
        {
            correctAnswer = currentAgeData.noCorrect;
        }

        switch (correctAnswer)
        {
            case 1:
                QuizOption1.setGreen();
                break;

            case 2:
                QuizOption2.setGreen();
                break;

            case 3:
                QuizOption3.setGreen();
                break;

            case 4:
                QuizOption4.setGreen();
                break;

            default:
                Debug.Log("No correct answer given. No highlight applied.");
                break;
        }
    }

    public void EndRound()
    {
        //update player based on if they answered the use AI question right
        if (correctAIAnswer)
        {
            Debug.Log("Updated player stats by +" + currentAgeData.correctAdvance.ToString() + " years, +" + currentAgeData.correctHealth.ToString() + " health, +" + currentAgeData.correctRelationship.ToString() + " relationship score.");
            player.updatePlayer(currentAgeData.correctAdvance, currentAgeData.correctHealth, currentAgeData.correctRelationship);
        }
        else
        {
            Debug.Log("Updated player stats by +" + currentAgeData.incorrectAdvance.ToString() + " years, +" + currentAgeData.incorrectHealth.ToString() + " health, +" + currentAgeData.incorrectRelationship.ToString() + " relationship score.");
            player.updatePlayer(currentAgeData.incorrectAdvance, currentAgeData.incorrectHealth, currentAgeData.incorrectRelationship);
        }

        //deselect all clicked buttons
        AIOption1.deSelect();
        AIOption2.deSelect();
        QuizOption1.deSelect();
        QuizOption2.deSelect();
        QuizOption3.deSelect();
        QuizOption4.deSelect();
        NextButton.deSelect();
        SeeChoicesButton.gameObject.GetComponent<UBHover>().deSelect();
        SubmitButton1.gameObject.GetComponent<UBHover>().deSelect();
        AwesomeButton.gameObject.GetComponent<UBHover>().deSelect();
        StrikeButton.gameObject.GetComponent<UBHover>().deSelect();
        SubmitButton2.gameObject.GetComponent<UBHover>().deSelect();

        //check if the player is old enough that the game should end
        if (player.getAge() >= 100) //full game finishes with age 100
        {
            mainGame.SetActive(false);
            EndGame();
        }
    }

    public void EndGame()
    {
        //enable end screen and disable all previous screens
        FinalScreen.SetActive(true);
    }

    public void resetGame()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(0);
    }
}
