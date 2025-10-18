namespace Example_Add_Two_Numbers
{
    public class ListNode
    {
      public byte val;
      public ListNode next;
      public ListNode(byte val = 0, ListNode next = null)
        {
            this.val = val;
            this.next = next;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            ListNode l1 = new ListNode(9,
                new ListNode(9, 
                    new ListNode(9, 
                        new ListNode(9, 
                            new ListNode(9,
                                new ListNode(9,
                                    new ListNode(9)))))));
            ListNode l2 = new ListNode(9,
                new ListNode(9, new ListNode(9, new ListNode(9))));
            var test = AddTwoNumbers(l1, l2);
        }
        public static ListNode AddTwoNumbers(ListNode l1, ListNode l2)
        {
            ListNode l3 = new ListNode(0);
            ListNode l3Transport = l3;
            byte toNext = 0;

            while (l1 != null || l2 != null || toNext != 0)
            {
                byte sum = toNext;

                if(l1 is not null)
                    sum += (byte)l1.val;

                if(l2 is not null)
                    sum += (byte)l2.val;

                toNext = (byte)(sum / 10);
                l3Transport.next = new ListNode((byte)(sum % 10));
                l3Transport = l3Transport.next;
                l1 = l1?.next;
                l2 = l2?.next;
            }
            return l3.next;
        }
    }
}
