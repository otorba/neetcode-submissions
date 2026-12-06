public class PrefixTree {
    private class TreeNode {
        public readonly Dictionary<char, TreeNode> Children = new();
        public bool IsWord;
    }

    private readonly TreeNode _root;

    public PrefixTree() {
        _root = new();
    }

    public void Insert(string word) {
        var cur = _root;
        foreach (var l in word) {
            if (!cur.Children.TryGetValue(l, out var node))
                cur.Children[l] = node = new();

            cur = node;
        }
        cur.IsWord = true;
    }

    public bool Search(string word) {
        var cur = _root;
        foreach (var l in word) {
            if (!cur.Children.TryGetValue(l, out var node))
                return false;
            cur = node;
        }

        return cur.IsWord;
    }

    public bool StartsWith(string prefix) {
        var cur = _root;
        foreach (var l in prefix) {
            if (!cur.Children.TryGetValue(l, out var node))
                return false;
            cur = node;
        }

        return true;
    }
}
