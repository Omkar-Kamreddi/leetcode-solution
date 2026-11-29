// Last updated: 11/29/2026, 5:38:18 PM
1public class Solution
2{
3    public bool[] FriendRequests(
4        int n,
5        int[][] restrictions,
6        int[][] requests)
7    {
8        var dsu = new DisjointSet(n);
9        bool[] result = new bool[requests.Length];
10
11        for (int i = 0; i < requests.Length; i++)
12        {
13            int rootU = dsu.Find(requests[i][0]);
14            int rootV = dsu.Find(requests[i][1]);
15
16            if (rootU == rootV)
17            {
18                result[i] = true;
19                continue;
20            }
21
22            // Accept unless we find a blocking restriction.
23            bool allowed = true;
24
25            foreach (int[] restriction in restrictions)
26            {
27                int rootX = dsu.Find(restriction[0]);
28                int rootY = dsu.Find(restriction[1]);
29
30                bool connectsRestrictedPeople =
31                    (rootX == rootU && rootY == rootV) ||
32                    (rootX == rootV && rootY == rootU);
33
34                if (connectsRestrictedPeople)
35                {
36                    allowed = false;
37                    break;
38                }
39            }
40
41            result[i] = allowed;
42
43            if (allowed)
44            {
45                dsu.Union(rootU, rootV);
46            }
47        }
48
49        return result;
50    }
51
52    // Nested inside Solution, so private is valid.
53    private sealed class DisjointSet
54    {
55        private readonly int[] parent;
56        private readonly int[] size;
57
58        public DisjointSet(int n)
59        {
60            parent = new int[n];
61            size = new int[n];
62
63            for (int i = 0; i < n; i++)
64            {
65                parent[i] = i;
66                size[i] = 1;
67            }
68        }
69
70        public int Find(int person)
71        {
72            if (parent[person] != person)
73            {
74                parent[person] = Find(parent[person]);
75            }
76
77            return parent[person];
78        }
79
80        public void Union(int first, int second)
81        {
82            int rootFirst = Find(first);
83            int rootSecond = Find(second);
84
85            if (rootFirst == rootSecond)
86            {
87                return;
88            }
89
90            if (size[rootFirst] < size[rootSecond])
91            {
92                parent[rootFirst] = rootSecond;
93                size[rootSecond] += size[rootFirst];
94            }
95            else
96            {
97                parent[rootSecond] = rootFirst;
98                size[rootFirst] += size[rootSecond];
99            }
100        }
101    }
102}