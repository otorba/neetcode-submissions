public class MyCalendar {
    private readonly List<(int Start, int End)> _meetings;

    public MyCalendar() {
        _meetings = new();
    }

    public bool Book(int startTime, int endTime) {
        var i = FindGreater(startTime);
        if (i == _meetings.Count ||
            startTime < _meetings[i].Start && endTime <= _meetings[i].Start) {
            _meetings.Insert(i, (startTime, endTime));
            return true;
        }

        return false;
    }

    private int FindGreater(int startTime) {
        var left = 0;
        var right = _meetings.Count;

        while (left < right) {
            var mid = (left + right) / 2;
            if (_meetings[mid].End <= startTime) {
                left = mid + 1;
            } else {
                right = mid;
            }
        }

        return right;
    }
}

/**
 * Your MyCalendar object will be instantiated and called as such:
 * MyCalendar obj = new MyCalendar();
 * bool param_1 = obj.Book(startTime,endTime);
 */