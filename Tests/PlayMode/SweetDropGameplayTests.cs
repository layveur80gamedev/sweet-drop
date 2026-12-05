using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

public class SweetDropGameplayTests
{
    private const string BestScoreKey = "BestScore";
    private GameObject scoreObject;
    private GameObject fruitObject;
    private ScoreManager scoreManager;
    private Fruit previousFruit;
    private bool preferencesCaptured;
    private bool hadBestScore;
    private int savedBestScore;

    [SetUp]
    public void SetUp()
    {
        Assert.IsTrue(ScoreManager.instance == null,
            "Run these tests in an empty Play Mode test scene.");
        previousFruit = Fruit.instance;
        hadBestScore = PlayerPrefs.HasKey(BestScoreKey);
        savedBestScore = PlayerPrefs.GetInt(BestScoreKey, 0);
        preferencesCaptured = true;
        PlayerPrefs.SetInt(BestScoreKey, 20);
        scoreObject = new GameObject("Test Score Manager");
        scoreManager = scoreObject.AddComponent<ScoreManager>();
        fruitObject = new GameObject("Test Fruit");
    }

    [UnityTearDown]
    public IEnumerator TearDown()
    {
        if (scoreObject != null) Object.Destroy(scoreObject);
        if (fruitObject != null) Object.Destroy(fruitObject);
        if (preferencesCaptured)
        {
            Fruit.instance = previousFruit;
            if (hadBestScore) PlayerPrefs.SetInt(BestScoreKey, savedBestScore);
            else PlayerPrefs.DeleteKey(BestScoreKey);
            PlayerPrefs.Save();
            preferencesCaptured = false;
        }
        yield return null;
    }

    [Test]
    public void AddScore_AccumulatesPoints()
    {
        scoreManager.AddScore(5f);
        scoreManager.AddScore(7f);
        Assert.That(scoreManager.score, Is.EqualTo(12f));
    }

    [Test]
    public void AddScore_BelowRecord_PreservesBestScore()
    {
        scoreManager.AddScore(10f);
        Assert.That(scoreManager.bestScore, Is.EqualTo(20));
        Assert.That(PlayerPrefs.GetInt(BestScoreKey), Is.EqualTo(20));
    }

    [Test]
    public void AddScore_AboveRecord_UpdatesSavedBestScore()
    {
        scoreManager.AddScore(25f);
        Assert.That(scoreManager.bestScore, Is.EqualTo(25));
        Assert.That(PlayerPrefs.GetInt(BestScoreKey), Is.EqualTo(25));
    }

    [TestCase(0, 5f)]
    [TestCase(2, 7f)]
    [TestCase(4, 9f)]
    public void AddPointsOnFusion_UsesOriginalScoringRule(int fruitIndex, float expected)
    {
        Fruit fruit = fruitObject.AddComponent<Fruit>();
        fruit.fruitIndex = fruitIndex;
        fruit.AddPointsOnFusion(fruit.fruitIndex);
        Assert.That(scoreManager.score, Is.EqualTo(expected));
    }
}
