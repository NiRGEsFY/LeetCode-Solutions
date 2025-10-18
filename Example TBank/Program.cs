namespace Example_TBank
{

    public class Point
    {
        public Point(string id, Point next = null)
        {
            Id = id;
            Next = next;
        }
        public Point? Next;
        public string Id;
    }

    public class VipQueue
    {
        Point? First;
        Point? Last;
        Point? Mid;
        int Lenght = 0;
        public void Add(string id, bool isVip)
        {
            Lenght++;
            if (Last is null || Mid is null || First is null)
            {
                var newClient = new Point(id);
                First = newClient;
                Last = newClient;
                Mid = newClient;
                return;
            }

            if (!isVip)
            {
                Last.Next = new Point(id);
                Last = Last.Next;
            }
            else
            {

                var buffer = Mid.Next;
                Mid.Next = new Point(id, buffer);
                if (buffer is null)
                {
                    Last = Mid.Next;
                }
            }

            if (Lenght % 2 == 1)
            {
                Mid = Mid.Next;
            }

        }

        public string Get()
        {
            if (First is null)
                return "";

            Lenght--;

            string answer = First.Id;
            First = First.Next;

            if (Lenght % 2 == 1)
            {
                Mid = Mid.Next;
            }

            return answer;
        }
    }

    internal class Program
    {
        public static void assertEquals(string a, string b)
        {
            if (a == b)
                Console.WriteLine("Agree");
            else
                Console.WriteLine("Exception");
        }

        static void Main(string[] args)
        {
            Convert("asdasdasdasdasdasd", 5);
        }

        public static string Convert(string s, int numRows)
        {
            VipQueue vipQueue = new VipQueue();
            vipQueue.Add("1", true); // [1]
            vipQueue.Add("2", true); // [1, 2]
            vipQueue.Add("3", true); // [1, 3, 2]
            vipQueue.Add("4", true); // [1, 3, 4, 2]
            vipQueue.Add("5", false); // [1, 3, 4, 2, 5]
            assertEquals("1", vipQueue.Get()); // [3, 4, 2, 5]
            assertEquals("3", vipQueue.Get()); // [4, 2, 5]
            assertEquals("4", vipQueue.Get()); // [2, 5]
            assertEquals("2", vipQueue.Get()); // [5]
            assertEquals("5", vipQueue.Get()); // []

            vipQueue.Add("1", true); // [1]
            vipQueue.Add("2", true); // [1, 2]
            vipQueue.Add("3", true); // [1, 3, 2]
            assertEquals("1", vipQueue.Get()); // [3, 2]
            vipQueue.Add("4", true); // [3, 4, 2]
            vipQueue.Add("5", true); // [3, 4, 5, 2]
            assertEquals("3", vipQueue.Get()); // [4, 5, 2]
            assertEquals("4", vipQueue.Get()); // [5, 2]
            vipQueue.Add("6", false); // [5, 2, 6]
            assertEquals("5", vipQueue.Get()); // [2, 6]
            assertEquals("2", vipQueue.Get()); // [6]

            return "";
        }
    }
}
