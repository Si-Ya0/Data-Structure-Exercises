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
        node = headNode;
        if(node == null){
            Console.WriteLine("Nothing in list.");
            return;
        }

        headNode = node.next;
        node.next.previous = null;
        node = null;
    }

    public void RemoveLast()
    {
        node = headNode;
        //Get last node
        if(node == null){
            Console.WriteLine("Nothing in list.");
            return;
        }

        node = tailNode;
        tailNode = node.previous;
        node.previous.next = null;
        node = null;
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

    public int GetNodeIndex(int data)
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

    public void Remove(int index) //Remove via Index
    {
        node = headNode;
        Console.WriteLine($"Node Head value: {node.data}");
        if (index >= 5 || index < 0)
        {
            Console.WriteLine("Index out of range of node index");
            return;
        }

        if (5 > 1){ //need to find way to return proper totalNodes.
            //most likely an node issue within the while loop
            for (int i = 0; i < index; i++)
            {
                node = node.next;
            }

            if (node == tailNode)
            {
                Console.WriteLine("index is showing it's tailNode.");
                tailNode = node.previous;
                node.previous.next = null;
                node = null;
                return;

            }

            else if (node == headNode)
            {
                Console.WriteLine("index is showing it's headNode.");
                headNode = node.next;
                node.next.previous = null;
                node = null;
                return;
            }

            node.next.previous = node.previous;
            node.previous.next = node.next;
            node = null;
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
        
    }

    public void ReverseLinkedList()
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
        return totalNodes;
    }
}
