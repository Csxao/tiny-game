using UnityEngine;

[CreateAssetMenu(menuName = "TinyFly/Difficulty", fileName = "Difficulty01")]
public class DifficultyConfig : ScriptableObject
{
    [Header("速度")]
    public float startSpeed = 3f;
    public float speedPerPoint = 0.06f;
    public float maxSpeed = 7f;

    [Header("出管间隔")]
    public float startInterval = 1.6f;
    public float minInterval = 0.9f;
    public float intervalPerPoint = 0.02f;

    [Header("缝隙")]
    public float gapSize = 2.4f;
    public Vector2 gapCenterRange = new Vector2(-1.6f, 1.6f);

    public float CurrentSpeed(int score) => Mathf.Min(startSpeed + score * speedPerPoint, maxSpeed);
    public float CurrentInterval(int score) => Mathf.Max(startInterval - score * intervalPerPoint, minInterval);
}