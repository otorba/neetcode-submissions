public class Solution {
    public int MissingNumber(int[] arr) {
        // we need to find an index after which the difference is bigger
        var maxDiff = int.MinValue;
        var minDiff = int.MaxValue;
        var prevIndex = -1;
        var isAscending = arr[arr.Length - 1] > arr[0];
        for (var i = 0; i < arr.Length - 1; i++) {
            var diff = Math.Abs(arr[i + 1] - arr[i]);
            if (diff > maxDiff) {
                prevIndex = i;
                maxDiff = diff;
            }
            if (diff < minDiff)
                minDiff = diff;
        }

        return isAscending ? arr[prevIndex] + minDiff : arr[prevIndex] - minDiff;
    }
}
