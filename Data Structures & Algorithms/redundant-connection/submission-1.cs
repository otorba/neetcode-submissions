public class Solution {
    public int[] FindRedundantConnection(int[][] edges) {
        var ranks = new Dictionary<int, int>();
        var parents = new Dictionary<int, int>();
        for (var n = 1; n <= edges.Length; n++) {
            ranks[n] = 0;
            parents[n] = n;
        }

        for (var i = 0; i < edges.Length; i++) {
            var ai = edges[i][0];
            var bi = edges[i][1];
            if (!Union(ai, bi, parents, ranks))
                return edges[i];
        }

        return new int[0];
    }

    private bool Union(int ai, int bi, Dictionary<int, int> parents, Dictionary<int, int> ranks) {
        var pa = Find(ai, parents);
        var pb = Find(bi, parents);

        if (pa == pb)
            return false;

        // union by rank
        if (ranks[pa] < ranks[pb]) {
            parents[pa] = pb;
        } else if (ranks[pa] > ranks[pb]) {
            parents[pb] = pa;
        } else {
            parents[pa] = pb;
            ranks[pb] = ranks[pb] + 1;
        }

        return true;
    }

    private int Find(int node, Dictionary<int, int> parents) {
        var cur = node;
        while (cur != parents[cur]) {
            // path compression
            parents[cur] = parents[parents[cur]];
            cur = parents[cur];
        }
        return cur;
    }
}
