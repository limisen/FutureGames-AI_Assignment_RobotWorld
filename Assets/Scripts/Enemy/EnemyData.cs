using UnityEngine;

[CreateAssetMenu(fileName = "EnemyData", menuName = "Scriptable Objects/EnemyData")]
public class EnemyData : ScriptableObject
{
    [SerializeField] public int minDistance = 1; // How close the enemy needs to be to the player before it stops moving
    [SerializeField] public int maxDistAwayFromActiveGoal = 3; // How far away the goal position is allowed to be from the player's current pos, before getting a new path

    [SerializeField] public float shootingRange = 3f; // How close the enemy has to be before it's allowed to add to the shoot buffer
}
