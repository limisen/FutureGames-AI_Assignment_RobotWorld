using System;
using System.Collections.Generic;
using System.Linq;


namespace Scripts
{
    public class PriorityNodeQueue
    {
        private List<Node> queue;

        private int count;

        public int Count { get { return count; } }

        public PriorityNodeQueue()
        {
            queue = new List<Node>();
            count = 0;
        }

        /// <summary> Adds the passed in element to the end of the queue </summary>
        public void Enqueue(Node NewInElement)
        {
            queue.Add(NewInElement);
            count++;
        }

        /// <summary> Adds the passed in element to the correct position in the queue. Based on costOfTraversal </summary>
        public void EnqueueNodeWithPriority(Node NewInElement)
        {
            if (queue.Count > 1)
            {
                //throw new NotImplementedException();

                // Sort the collection
                IOrderedEnumerable<Node> SortedQueue = queue.OrderBy(queue => queue.costOfTraversal);

                List<Node> Temp = new List<Node>();

                foreach (Node node in SortedQueue)
                {
                    if (NewInElement.costOfTraversal <= node.costOfTraversal && !Temp.Contains(NewInElement))
                    {
                        Temp.Add(NewInElement);
                    }

                    Temp.Add(node);
                }
                // If the costOfTraversal is the biggest yet make sure it's still added to the end.
                if (!Temp.Contains(NewInElement))
                {
                    Temp.Add(NewInElement);
                }

                queue = Temp;
            }
            else
            {
                queue.Add(NewInElement);
            }
            count++;
        }

        /// <summary> Removes the element at the front of the queue </summary>
        /// <returns> Returns the removed element </returns>
        public Node Dequeue()
        {
            if (queue.Count == 0)
            {
                throw new System.Exception("Queue is empty, cannot dequeue");
            }

            Node ElementRemoved = queue[0];
            queue.RemoveAt(0);
            count--;

            return ElementRemoved;
        }

        /// <summary> Removes the element at the front of the queue </summary>
        /// <returns> Returns the removed element </returns>
        public Node DequeuePostSort()
        {
            if (queue.Count == 0)
            {
                throw new System.Exception("Queue is empty, cannot dequeue");
            }
            else if (queue.Count > 1)
            {
                //throw new NotImplementedException();

                // Sort the collection by acending costOfTraversal
                IOrderedEnumerable<Node> SortedQueue = queue.OrderBy(queue => queue.costOfTraversal);

                List<Node> Temp = new List<Node>();

                foreach (Node node in SortedQueue)
                {
                    Temp.Add(node);
                }

                queue = Temp;
            }

            Node ElementRemoved = queue[0];
            queue.RemoveAt(0);
            count--;

            return ElementRemoved;
        }

        /// <summary> Returns the element at the front of the queue </summary>
        public Node Peek()
        {
            if (queue.Count == 0)
            {
                throw new System.Exception("Queue is empty, cannot Peek");
            }

            return queue[0];
        }

        /// <summary> Returns a Bool of wheter the collection contains inputed element </summary>
        public bool Contains(Node Element)
        {
            return queue.Contains(Element);
        }


        /// <summary> Removes all the elements in the queue </summary>
        public void Clear()
        {
            queue.Clear();
            count = 0;
        }
    }
}