public class Solution {
    public int MissingNumber(int[] arr) {
        var firstDiff = arr[1] - arr[0];
        var secondDiff = arr[^1] - arr[^2];
        var origDiff = Math.Abs(firstDiff) <= Math.Abs(secondDiff) ? firstDiff : secondDiff;

        var left = 0;
        var right = arr.Length - 1;
        while (left < right) {
            var mid = (right + left) / 2;
            var expected = arr[0] + mid * origDiff;
            if (arr[mid] == expected) {
                left = mid + 1;
            } else {
                right = mid;
            }
        }

        return arr[left - 1] + origDiff;
    }
}
