public class Solution {
    public bool IsArmstrong(int n) {
        var remaining = n;
        var k = 0D;
        while (remaining > 0) {
            remaining = remaining / 10;
            k++;
        }

        remaining = n;
        var sum = 0D;
        while (remaining > 0) {
            var lastDigit = (double)(remaining % 10);
            sum += Math.Pow(lastDigit, k);
            remaining = remaining / 10;
        }

        return (int)sum == n;
    }
}
