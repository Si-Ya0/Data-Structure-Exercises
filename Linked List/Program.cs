public class Node
{
    public int data;
    public Node next;
    public Node previous;
    public Node(int data) //Constructor  for node class and data
    {
        this.data = data;
        this.next = null;
        this.previous = null;
    }
}

public enum SortType
{
    SMALL_TO_LARGE, LARGE_TO_SMALL
}

public class MyLinkedList
{
    Node headNode;
    Node tailNode;
    Node node;

    static void Main(string[] args)
    {
        MyLinkedList myLinkedList = new MyLinkedList(); //Have to assign specifically to the class as a var (didn't know and it OOP'ed)

        //Append test
        myLinkedList.Append(35);
        myLinkedList.Append(23);
        myLinkedList.Append(75);
        myLinkedList.Append(12);
        myLinkedList.Append(155);
        myLinkedList.Append(1324);
        myLinkedList.Append(15322);

        myLinkedList.PrintLinkedList();

        myLinkedList.Insert(2, 1000);
        myLinkedList.PrintLinkedList();

        myLinkedList.Search(4);
        myLinkedList.Search(35);

        myLinkedList.GetNodeIndex(myLinkedList.headNode);
        myLinkedList.GetNodeIndex(myLinkedList.Search(75));

        myLinkedList.PrintLinkedList();
        myLinkedList.Remove(2);
        myLinkedList.PrintLinkedList();
        myLinkedList.Remove(myLinkedList.headNode);
        myLinkedList.Remove(myLinkedList.tailNode);
        myLinkedList.RemoveFirst();
        myLinkedList.RemoveLast();
        myLinkedList.PrintLinkedList();

    }

    public void PrintLinkedList()
    {
        Console.WriteLine("____________________________");
        node = headNode;
        Console.WriteLine($"Added nodes: ");
        while (node != null)
        {
            Console.WriteLine(node.data);
            node = node.next;
        }
        Console.WriteLine("____________________________");
    }

    public void Append(int data)
    {
        Node newNode = new Node(data); //data for that node
        Node tempNode = newNode;
        
        //Checks if there is no head to list
        if (node == null && headNode == null)
        {
            node = newNode;
            headNode = node;
            tailNode = node;
            return;
        }

        else
        {
            node = headNode;
            while (node != null)
            {
                tempNode = node;
                node = node.next;
                //loop ends once landed on empty node.
            }
            node = newNode; 
            node.previous = tempNode;
            node.previous.next = node;
            tailNode = node;
        }
    }

    public void Prepend(int data){
        Node newNode = new Node(data);
        Node tempNode = newNode;
        node = headNode;

        if (node == null && tailNode == null)
        {
            node = newNode;
            headNode = node;
            tailNode = node;
            return;
        }

        if(node.previous == null)
        {
            node.previous = new Node(data);
            tempNode = node;
            node = node.previous;
            node.next = tempNode;
            headNode = node;
        }
    }

    public void RemoveFirst()
    {
        Remove(headNode);
    }

    public void RemoveLast()
    {
        Remove(tailNode);
    }

    public void Insert(int index, int data) //Inserts at specified index.
    {
        Node newNode = new Node(data);
        Node tempLeftNode;
        Node tempRightNode;
        node = headNode;
        for (int i = 0; i < index - 1; i++)
        {
            node = node.next;
        }
        tempRightNode = node;
        tempLeftNode = node.previous;

        node = newNode;
        node.next = tempRightNode;
        node.previous = tempLeftNode;
        tempLeftNode.next = node;
        tempRightNode.previous = node;
    }


    public int GetNodeIndex(Node selectedNode)
    {
        int index = 0;
        node = headNode;
        while (node != null)
        {
            if (node == selectedNode)
            {
                Console.WriteLine("Node Index: " + index);
                return index;
            }
            index++;
            node = node.next;
        }
        
        Console.WriteLine("Can't find Node Index");
        return 0;
    }

    public int GetNodeIndex(int data) //This only works if there isn't duplicate data (it would just hit first ndoe with data)
    {
        int index = 0;
        node = headNode;

        while (node != null)
        {
            if (node.data == data)
            {
                Console.WriteLine("Node Index: " + index);
                return index;
            }
            index++;
            node = node.next;
        }

        return 0;
    }
    
    public Node Search(int data){
        node = headNode;
        while (node != null)
        {
            if (node.data == data)
            {
                Console.WriteLine("Found Node: " + node + "| Node value: " + node.data);
                return node;
            }

            node = node.next;
        }

        Console.WriteLine("Can't find node: Returning Null");
        return null;
    }

    public Node Search(Node selectedNode)
    {
        node = headNode;
        
        while (node != null)
        {
            if (node == selectedNode)
            {
                Console.WriteLine("Found Node: " + node + "| Node value: " + node.data);
                return node;
            }
            node = node.next;
        }

        Console.WriteLine("Can't find node: Returning Null");
        return null;
    }

    public Node SearchByIndex(int index)
    {
        Node tempNode;
        tempNode = headNode;
        
        return tempNode;
    }

    public void Remove(int index) //Remove via Index
    {
        node = headNode;
        Console.WriteLine($"Node Head value: {node.data}");
        if (index >= TotalNodes() || index < 0)
        {
            Console.WriteLine("Index out of range of node index");
            return;
        }

        if (TotalNodes() > 1){ //need to find way to return proper totalNodes.
            //most likely an node issue within the while loop
            for (int i = 0; i < index; i++)
            {
                node = node.next;
            }

            Remove(node);
        }

        else if (TotalNodes() == 1){
            node = null;
            headNode = null;
            tailNode = null;
        }

        else
        {
            Console.WriteLine("No nodes to remove");
        }
    }

    public void Remove(Node selectedNode)
    {
        if (selectedNode == headNode)
        {
            Console.WriteLine("index is showing it's headNode.");
            headNode = selectedNode.next;
            selectedNode = null;
            headNode.previous = null;
            return;
        }

        else if (selectedNode == tailNode)
        {
            Console.WriteLine("index is showing it's tailNode.");
            tailNode = selectedNode.previous;
            selectedNode = null;
            tailNode.next = null;
            return;
        }

        else if (selectedNode == null)
        {
           Console.WriteLine("selectedNode is null");
        }

        node.next.previous = node.previous;
        node.previous.next = node.next;
        node = null;
    }

    public void ReverseLinkedList()
    {
        //how to reverse algo
    }

    public void SortLinkedList()
    {
        
    }

    public int TotalNodes()
    {
        int totalNodes = 0;
        node = headNode;

        while (node != null)
        {
            totalNodes++;
            node = node.next;
        }
        Console.WriteLine("Total Nodes: " + totalNodes);
        node = headNode;
        return totalNodes;
    }
}
