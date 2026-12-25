public class Solution {
    public int MinCostConnectPoints(int[][] points) {
        var heap = new PriorityQueue<int, int>();
        heap.Enqueue(0, 0);
        var seen = new HashSet<int>();
        var minCost = 0;

        while (heap.TryDequeue(out var pointIdx, out var cost)) {
            if (seen.Contains(pointIdx))
                continue;

            minCost += cost;
            seen.Add(pointIdx);
            if (seen.Count == points.Length)
                break;

            for (var i = 0; i < points.Length; i++) {
                if (seen.Contains(i))
                    continue;

                var source = points[pointIdx];
                var target = points[i];

                var dist = Math.Abs(source[0] - target[0]) + Math.Abs(source[1] - target[1]);
                heap.Enqueue(i, dist);
            }
        }

        return minCost;
    }
}
