// Last updated: 11/27/2026, 11:38:44 PM
1public class Solution {
2    public int MaximumSaleItems(int[][] items, int budget) {
3        int n = items.Length;
4        int minPrice = int.MaxValue;
5
6        // Step 1: Find the cheapest item
7        foreach (var item in items)
8        {
9            minPrice = Math.Min(minPrice, item[1]);
10        }
11
12        // Step 2: Initialize DP with ordinary purchases
13        int[] dp = new int[budget + 1];
14
15        for (int b = 0; b <= budget; b++)
16        {
17            dp[b] = b / minPrice;
18        }
19
20        // Step 3: Process first-purchase rewards
21        for (int i = 0; i < n; i++)
22        {
23            int factor = items[i][0];
24            int price = items[i][1];
25            int reward = 1;
26
27            // Count eligible free items
28            for (int j = 0; j < n; j++)
29            {
30                if (i != j && items[j][0] % factor == 0)
31                {
32                    reward++;
33                }
34            }
35
36            // Step 4: 0/1 Knapsack
37            for (int b = budget; b >= price; b--)
38            {
39                dp[b] = Math.Max(
40                    dp[b],
41                    dp[b - price] + reward
42                );
43            }
44        }
45
46        return dp[budget];
47    }
48}