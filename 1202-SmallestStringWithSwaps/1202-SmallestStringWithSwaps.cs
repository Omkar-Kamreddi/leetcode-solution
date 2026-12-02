// Last updated: 12/2/2026, 10:08:23 PM
1using System;
2using System.Collections.Generic;
3
4public class Solution
5{
6    public string SmallestStringWithSwaps(
7        string s,
8        IList<IList<int>> pairs)
9    {
10        int n = s.Length;
11        var dsu = new DisjointSet(n);
12
13        // Step 1: Connect indices using the allowed pairs.
14        foreach (IList<int> pair in pairs)
15        {
16            dsu.Union(pair[0], pair[1]);
17        }
18
19        // Step 2: Collect indices belonging to each component.
20        var groups = new Dictionary<int, List<int>>();
21
22        for (int index = 0; index < n; index++)
23        {
24            int root = dsu.Find(index);
25
26            if (!groups.TryGetValue(root, out var indices))
27            {
28                indices = new List<int>();
29                groups[root] = indices;
30            }
31
32            indices.Add(index);
33        }
34
35        char[] result = s.ToCharArray();
36
37        // Step 3: Sort and place each component's characters.
38        foreach (List<int> indices in groups.Values)
39        {
40            char[] characters = new char[indices.Count];
41
42            for (int i = 0; i < indices.Count; i++)
43            {
44                characters[i] = s[indices[i]];
45            }
46
47            Array.Sort(characters);
48
49            for (int i = 0; i < indices.Count; i++)
50            {
51                result[indices[i]] = characters[i];
52            }
53        }
54
55        return new string(result);
56    }
57
58    private sealed class DisjointSet
59    {
60        private readonly int[] parent;
61        private readonly int[] size;
62
63        public DisjointSet(int count)
64        {
65            parent = new int[count];
66            size = new int[count];
67
68            for (int i = 0; i < count; i++)
69            {
70                parent[i] = i;
71                size[i] = 1;
72            }
73        }
74
75        public int Find(int element)
76        {
77            if (parent[element] != element)
78            {
79                parent[element] = Find(parent[element]);
80            }
81
82            return parent[element];
83        }
84
85        public void Union(int first, int second)
86        {
87            int firstRoot = Find(first);
88            int secondRoot = Find(second);
89
90            if (firstRoot == secondRoot)
91            {
92                return;
93            }
94
95            if (size[firstRoot] < size[secondRoot])
96            {
97                parent[firstRoot] = secondRoot;
98                size[secondRoot] += size[firstRoot];
99            }
100            else
101            {
102                parent[secondRoot] = firstRoot;
103                size[firstRoot] += size[secondRoot];
104            }
105        }
106    }
107}