public class Node
{
    // Constructors for the node class

    /// <summary>
    /// Initializes a new instance of the <see cref="Node"/> class.
    /// </summary>
    /// <param name="aX">The x-coordinate.</param>
    /// <param name="aY">The y-coordinate.</param>
    /// (parent is null by default)
    public Node(int aX, int aY) { x = aX; y = aY; }

    /// <summary>
    /// Initializes a new instance of the <see cref="Node"/> class.
    /// </summary>
    /// <param name="aX">The x-coordinate.</param>
    /// <param name="aY">The y-coordinate.</param>
    /// <param name="aParent">The parent node.</param>
    public Node(int aX, int aY, Node aParent) { x = aX; y = aY; parent = aParent; }

    // Variables for the node class
    public Node parent = null;
    public int x, y;
}
