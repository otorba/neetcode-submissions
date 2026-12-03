public class PhoneDirectory {
    private readonly HashSet<int> _assigned = new();
    private readonly Stack<int> _released = new();
    private readonly int _maxNumbers;
    private int _next = 0;

    public PhoneDirectory(int maxNumbers) {
        _maxNumbers = maxNumbers;
    }

    public int get() {
        if (_assigned.Count == _maxNumbers)
            return -1;

        while (_released.Count > 0) {
            var released = _released.Pop();
            _assigned.Add(released);
            return released;
        }

        var assignedVal = _next;
        _next++;

        _assigned.Add(assignedVal);
        return assignedVal;
    }

    public bool check(int number) {
        return !_assigned.Contains(number);
    }

    public void release(int number) {
        _assigned.Remove(number);
        _released.Push(number);
    }
}

/**
 * Your PhoneDirectory object will be instantiated and called as such:
 * PhoneDirectory obj = new PhoneDirectory(maxNumbers);
 * int param_1 = obj.get();
 * bool param_2 = obj.check(number);
 * obj.release(number);
 */
