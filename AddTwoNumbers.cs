/**
 * Definition for singly-linked list.
 * public class ListNode {
 *     public int val;
 *     public ListNode next;
 *     public ListNode(int val=0, ListNode next=null) {
 *         this.val = val;
 *         this.next = next;
 *     }
 * }
 */
public class Solution {

    int remainder = 0;

    ListNode head = null;
    ListNode current = null;

    public ListNode AddTwoNumbers(ListNode l1, ListNode l2) {
        /*
        - take first number of each node, add together
        - if the number is > 10, carry the one
        - if the last number > 10, add new node with value of 1
        */

        while (l1 != null || l2 != null) {

            int val1 = (l1 != null) ? l1.val : 0;
            int val2 = (l2 != null) ? l2.val : 0;

            int sum = val1 + val2 + remainder;

            if (sum >= 10) {
                remainder = 1;
                sum = sum - 10;
            } else {
                remainder = 0;
            }

            ListNode newNode = new ListNode(sum);

            if (head == null) {
                head = newNode;
                current = newNode;
            } else {
                current.next = newNode;
                current = current.next;
            }

            if (l1 != null) l1 = l1.next;
            if (l2 != null) l2 = l2.next;
        }

        if (remainder == 1) {
            current.next = new ListNode(1);
        }

        return head;
    }
}