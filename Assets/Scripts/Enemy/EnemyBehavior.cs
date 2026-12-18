using Scripts;
using System.Collections.Generic;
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
            if (controller.shootBuffer.Count == 0)
            {
                controller.AddShootBuffer(player.position);
            }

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
        // Define start and end positions
        Vector2Int start = controller.GetPosition(transform.position);
        Vector2Int goal = controller.GetPosition(aGoal);

        // Check if a the start and goal points are even walkable
        if (!controller.IsWalkable(start) || !controller.IsWalkable(goal))
        {
            // IF they aren't return a empty path.
            return new List<Vector2Int>();
        }

        // Collection of visited Nodes
        Dictionary<Vector2, Node> visitedNodes = new Dictionary<Vector2, Node>();
        // Collection of unvisited Nodes
        PriorityNodeQueue unvisitedNodes = new PriorityNodeQueue();

        // Define the starting node
        Node startNode = new Node(start, null, 0);
        unvisitedNodes.Enqueue(startNode); // Add it to unvisited so we have somewhere to start our search

        Node currentNode = startNode;

        // begin the Node discovery loop
        while (unvisitedNodes.Count > 0)
        {
            currentNode = unvisitedNodes.DequeuePostSort();

            if (visitedNodes.ContainsKey(currentNode.positon)) continue;

            visitedNodes.Add(currentNode.positon, currentNode);


            // Get the neighbors of the current Node
            List<Vector2Int> currentNeighborPositions = controller.GetNeighbors(currentNode.positon);
            // Filter out the neighbors that are not walkable
            currentNeighborPositions = currentNeighborPositions.FindAll(n => controller.IsWalkable(n));


            foreach (Vector2Int neighborPosition in currentNeighborPositions)
            {
                // Create a node out of the neighborPosition | Define it's parent
                Node neighborNode = new Node(neighborPosition, currentNode);

                // Set it's cost of traversal
                neighborNode.costOfTraversal = neighborNode.parent.costOfTraversal + 1;

                // Check if it's already discoverd
                if (!visitedNodes.ContainsKey(neighborPosition))
                {
                    //unvisitedNodes.Enqueue(neighborNode);
                    unvisitedNodes.Enqueue(neighborNode);
                }
                // else skip it
            }

            // if the current node is the goal add it to the path then break
            if (currentNode.positon == goal)
            {
                break;
            }
        }

        #region Build the Path

        // Prepare a list of Vector2Ints so that we can return it.
        List<Vector2Int> returnPath = new List<Vector2Int>();

        while (currentNode.positon != startNode.positon)
        {
            // Re-trace the steps back to the start
            // Through the nodes parent
            returnPath.Add(currentNode.positon);
            currentNode = currentNode.parent;
        }

        // reverse it, so it's traversable from sourse to goal.
        returnPath.Reverse();
        #endregion

        return returnPath;
    }
}
