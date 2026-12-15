using System.Collections.Generic;
using System.IO;
using UnityEngine;

[RequireComponent(typeof(EnemyController))]
public class EnemyBehavior : MonoBehaviour
{
    EnemyController controller;

    Transform player;

    [SerializeField] private EnemyData enemyData;

    private void Awake()
    {
        // controller has the animations + moving + shooting
        controller = GetComponent<EnemyController>();

        player = GameObject.FindGameObjectWithTag("Player").transform;
    }

    private void Start()
    {
        controller.InitializeController();

        // imagine get path would be replaced with "GetDjikstraPath(player.transform.position);"
        List<Vector2Int> path = GetPath(player.position);

        if (path.Count > 0)
        {
            // You add a list of vector2int (the tiles position in gridspace) as the walk buffer.
            // The controller will walk automatically once you add a path to it's buffer.
            controller.SetMoveBuffer(path);
        }
    }
    private void Update()
    {
        // This is required to update the controller that moves the enemy and makes it shoot.
        controller.UpdateController();

        //MoveNorth();

        // Maybe update your statemachine here? ;)
        if (controller.moveBuffer.Count == 0)
        {
            controller.SetMoveBuffer(GetPath(player.position));
        }
    }

    public void MoveNorth() // The most basic way to move the controller (used only for testing)
    {
        Vector2Int myCurrent = controller.GetPosition(transform.position);
        Vector2Int moveForward = myCurrent += new Vector2Int(0, 1);
        if (controller.CanStep(myCurrent, moveForward)) controller.AppendMoveBuffer(moveForward);
    }

    public List<Vector2Int> GetPath(Vector3 aGoal)
    {
        List<Vector2Int> path = new List<Vector2Int>();

        // In the beginning for your djikstra you might want a start and goal position in gridspace!
        // GetPosition will return a world pos converted to gridspace
        // (it will always return the closest tile to the position you gave)

        Vector2Int start = controller.GetPosition(transform.position);


        Vector2Int goal = controller.GetPosition(aGoal);


        // you can check if a point is even walkable
        if (!controller.IsWalkable(start) || !controller.IsWalkable(goal))
        {
            return path;
        }

        // you can get the 8 neighbors of a tile
        List<Vector2Int> neighbors = controller.GetNeighbors(start);

        // This current acts as a marker for where i currently am in the algorithm
        Vector2Int current = start;

        int closestDistance = int.MaxValue;

        // While the closest distance is greater than the minimum distance and the path count is less than 10, keep searching for the next tile to add to the path
        while (closestDistance > enemyData.minDistance && path.Count < 10) // the path count is limited to 10 to prevent infinite loops
        {
            // Get the neighbors of the current tile
            List<Vector2Int> currentNeighbors = controller.GetNeighbors(current);
            // Filter out the neighbors that are not walkable
            List<Vector2Int> walkableNeighbors = currentNeighbors.FindAll(n => controller.IsWalkable(n));
            
            // If there are no walkable neighbors, break the loop
            if (walkableNeighbors.Count == 0)
            {
                break;
            }
            
            // Find the neighbor that is closest to the goal
            Vector2Int closestNeighbor = walkableNeighbors[0];
            
            foreach (Vector2Int neighbor in walkableNeighbors)
            {
                int distance = (int)Vector2Int.Distance(neighbor, goal);
                if (distance < closestDistance)
                {
                    closestDistance = distance;
                    closestNeighbor = neighbor;
                }
            }
            // Add the closest neighbor to the path and set it as the current tile,
            // so long as that tile isnt the goal tile.
            // OR too close to the goal tile.
            // If it is too close, break the loop and return the path as is.
            if (closestNeighbor != goal && closestDistance >= enemyData.minDistance)
            {
                path.Add(closestNeighbor);
                current = closestNeighbor;
            }
            else
            {
                break;
            }
        }

        // The shoot buffer is not part of the grid positions,
        // It only lives in world position.

        // Adding multiple at the same time means that the enemy will
        // stop moving and shoot until it's shoot buffer is empty
        if (controller.shootBuffer.Count == 0)
        {
            controller.AddShootBuffer(player.position);
        }

        return path;
    }
}
