public class Solution {
    public int MinCostConnectPoints(int[][] points) {
        // Kruska's algo

        // arrange
        var heap = new PriorityQueue<(int p1, int p2), int>();
        for (var i = 0; i < points.Length; i++) {
            var source = points[i];
            for (var j = 0; j < points.Length; j++) {
                if (i == j)
                    continue;
                var target = points[j];
                var dist = Math.Abs(source[0] - target[0]) + Math.Abs(source[1] - target[1]);
                heap.Enqueue((i, j), dist);
            }
        }
        heap.Enqueue((0, 0), 0);
        var minCost = 0;
        var processedPoints = 0;
        var pointsNumber = points.Length;
        var uf = new UnionFind(pointsNumber);

        // act
        while (processedPoints < pointsNumber - 1 && heap.TryDequeue(out var edge, out var dist)) {
            if (!uf.Union(edge.p1, edge.p2))
                continue;

            minCost += dist;
            processedPoints++;
        }

        return minCost;
    }

    private class UnionFind {
        private readonly int[] _ranks;
        private readonly int[] _parents;
        public UnionFind(int n) {
            _ranks = new int[n + 1];
            _parents = new int[n + 1];
            for (var i = 1; i < n + 1; i++) _parents[i] = i;
        }

        // return parent
        public int Find(int point) {
            while (point != _parents[point]) {
                _parents[point] = _parents[_parents[point]];
                point = _parents[point];
            }
            return point;
        }

        public bool Union(int point1, int point2) {
            var parent1 = Find(point1);
            var parent2 = Find(point2);

            if (parent1 == parent2)
                return false;

            if (_ranks[parent1] > _ranks[parent2])
                _parents[parent2] = parent1;
            else if (_ranks[parent1] < _ranks[parent2])
                _parents[parent1] = parent2;
            else {
                _parents[parent1] = parent2;
                _ranks[parent1] = _ranks[parent1] + _ranks[parent2] + 1;
                _ranks[parent2] = _ranks[parent1];
            }

            return true;
        }
    }
}
