public class Solution {
    public int NetworkDelayTime(int[][] times, int n, int k) {
        // setup
        var adj = new List<(int Target, int Time)>[n + 1];
        for (var i = 0; i < times.Length; i++) {
            var source = times[i][0];
            var target = times[i][1];
            var time = times[i][2];

            if (adj[source] == null)
                adj[source] = new();

            adj[source].Add((target, time));
        }
        var dict = new Dictionary<int, int>();     // node -> min time
        var heap = new PriorityQueue<int, int>();  // min heap
        heap.Enqueue(k, 0);

        // logic
        while (heap.Count > 0) {
            heap.TryDequeue(out var node, out var existingTime);
            if (dict.ContainsKey(node))
                continue;

            dict[node] = existingTime;
            if (dict.Count == n)
                break;

            if (adj[node] != null)
                foreach (var (target, timeToTarget) in adj[node]) {
                    heap.Enqueue(target, timeToTarget + existingTime);
                }
        }

        return dict.Count == n ? dict.Values.Max() : -1;
    }
}
