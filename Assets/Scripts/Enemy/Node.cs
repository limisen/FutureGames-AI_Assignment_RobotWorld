using UnityEngine;

public class Node
{
    // Constructors for various ways of initializing a new Node
    #region Constructors for the node class
    /// <summary>
    /// Initializes a new instance of the <see cref="Node"/> class.
    /// </summary>
    /// <param name="aX">The x-coordinate.</param>
    /// <param name="aY">The y-coordinate.</param>
    /// (parent is null by default)
    public Node(int aX, int aY) { x = aX; y = aY; }
    public Node(Vector2Int aPos) { x = aPos.x; y = aPos.y; }

    /// <summary>
    /// Initializes a new instance of the <see cref="Node"/> class.
    /// </summary>
    /// <param name="aX">The x-coordinate.</param>
    /// <param name="aY">The y-coordinate.</param>
    /// <param name="aParent">The parent node.</param>
    public Node(int aX, int aY, Node aParent) { x = aX; y = aY; parent = aParent; }
    public Node(Vector2Int aPos, Node aParent) { x = aPos.x; y = aPos.y; parent = aParent; }

    /// <summary>
    /// Initializes a new instance of the <see cref="Node"/> class.
    /// </summary>
    /// <param name="aX">The x-coordinate.</param>
    /// <param name="aY">The y-coordinate.</param>
    /// <param name="aParent">The parent node.</param>
    /// <param name="aCostOfTraversal"> = nr of nodes taken to get to the goal (player).</param>
    public Node(int aX, int aY, Node aParent, float aCostOfTraversal) { x = aX; y = aY; parent = aParent; costOfTraversal = aCostOfTraversal; }
    public Node(Vector2Int aPos, Node aParent, float aCostOfTraversal) { x = aPos.x; y = aPos.y; parent = aParent; costOfTraversal = aCostOfTraversal; }
    #endregion End of Constructors for the node class

    // Variables/Properties for the Node class
    public float costOfTraversal;
    
    public int x, y;
    public Vector2Int positon { get { return new Vector2Int(x, y); } }

    public Node parent = null;
}
