public class Solution {
    public int MinCostConnectPoints(int[][] points) {
        var seen = new HashSet<int>();
        var minDist = new int[points.Length];
        Array.Fill(minDist, int.MaxValue);
        minDist[0] = 0;
        var minCost = 0;

        while (seen.Count < points.Length) {
            // find the next min
            var next = (cost: int.MaxValue, idx: 0);
            for (var i = 0; i < points.Length; i++) {
                if (minDist[i] < next.cost && !seen.Contains(i)) {
                    next.idx = i;
                    next.cost = minDist[i];
                }
            }

            minCost += next.cost;
            seen.Add(next.idx);

            // cacl dist to each other points
            for (var i = 0; i < points.Length; i++) {
                if (seen.Contains(i))
                    continue;

                var source = points[next.idx];
                var target = points[i];

                var dist = Math.Abs(source[0] - target[0]) + Math.Abs(source[1] - target[1]);
                minDist[i] = Math.Min(minDist[i], dist);
            }
        }

        return minCost;
    }
}
