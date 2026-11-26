// Last updated: 11/26/2026, 10:19:22 PM
1public class Solution
2{
3    public bool CanAliceWin(int n)
4    {
5        int required = 10;
6        bool aliceTurn = true;
7
8        while (n >= required)
9        {
10            n -= required;
11            required--;
12            aliceTurn = !aliceTurn;
13        }
14
15        // The current player cannot move and loses.
16        return !aliceTurn;
17    }
18}