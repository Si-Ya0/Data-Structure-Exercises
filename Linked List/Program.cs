using System;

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

public class LinkedList
{
    Node headNode;
    Node tailNode;
    Node node;

    void Start()
    {

        //Append test
        Append(35);
        Append(23);
        Append(75);
        Append(12);

        PrintLinkedList();

        Insert(2, 1000);
        PrintLinkedList();

    }

    void PrintLinkedList()
    {
        node = headNode;
        Console.WriteLine($"Added nodes: ");
        while (node != null)
        {
            Console.WriteLine(node.data);
            node = node.next;
        }
        Console.WriteLine("____________________________");
    }


    void Append(int data)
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

    void Prepend(int data){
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

    void RemoveFirst()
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

    void RemoveLast()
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

    void Insert(int index, int data) //Inserts at specified index.
    {
        Node newNode = new Node(data);
        Node tempLeftNode;
        Node tempRightNode;
        node = headNode;
        for (int i = 0; i < index - 1; i++)
        {
            tempLeftNode = node;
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

    void Search(int data){

    }

    void Search(Node selectedNode)
    {
        
    }


    void Remove(int Index) //Remove via Index
    {
        
    }

    void Remove(Node selectedNode)
    {
        
    }


    void ReverseLinkedList()
    {
        //how to sort this algo...

    }
}
