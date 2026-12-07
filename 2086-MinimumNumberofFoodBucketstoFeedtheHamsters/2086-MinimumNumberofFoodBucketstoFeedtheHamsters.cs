// Last updated: 12/7/2026, 10:33:24 PM
1public class Solution
2{
3    public int MinimumBuckets(string hamsters)
4    {
5        char[] cells = hamsters.ToCharArray();
6        int buckets = 0;
7
8        for (int i = 0; i < cells.Length; i++)
9        {
10            if (cells[i] != 'H')
11            {
12                continue;
13            }
14
15            // Already fed by an existing bucket.
16            if (i > 0 && cells[i - 1] == 'B')
17            {
18                continue;
19            }
20
21            // Prefer the right side to potentially share the bucket.
22            if (i + 1 < cells.Length && cells[i + 1] == '.')
23            {
24                cells[i + 1] = 'B';
25                buckets++;
26            }
27            else if (i > 0 && cells[i - 1] == '.')
28            {
29                cells[i - 1] = 'B';
30                buckets++;
31            }
32            else
33            {
34                return -1;
35            }
36        }
37
38        return buckets;
39    }
40}