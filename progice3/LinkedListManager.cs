using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace progice3
{
    public class LinkedListManager
    {
        private Node head;

        public void AddNode(int number, string text)
        {
            Node newNode = new Node(number, text);

            if (head == null)
            {
                head = newNode;
                return;
            }

            Node temp = head;
            while (temp.Next != null)
                temp = temp.Next;

            temp.Next = newNode;
        }

        public void Sort()
        {
            if (head == null || head.Next == null)
                return;

            bool swapped;
            do
            {
                swapped = false;
                Node current = head;
                Node prev = null;

                while (current.Next != null)
                {
                    if (current.StoryNumber > current.Next.StoryNumber)
                    {
                        Node temp = current.Next;
                        current.Next = temp.Next;
                        temp.Next = current;

                        if (prev == null)
                            head = temp;
                        else
                            prev.Next = temp;

                        prev = temp;
                        swapped = true;
                    }
                    else
                    {
                        prev = current;
                        current = current.Next;
                    }
                }
            } while (swapped);
        }
        public string GetFullStory()
        {
            StringBuilder sb = new StringBuilder();
            Node current = head;
            while (current != null)
            {
                sb.AppendLine(current.StoryText);
                current = current.Next;
            }
            return sb.ToString();
        }

        public string[] GetStoryArray()
        {
            var list = new List<string>();
            Node current = head;
            while (current != null)
            {
                list.Add(current.StoryText);
                current = current.Next;
            }
            return list.ToArray();
        }
    }
}
