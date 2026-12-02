public class Solution {
    public int FindDerangement(int n) {
        // we can't use a classic backtracking permutation approach here because n is too big
        // we should use DP here
        if (n == 1)
            return 0;
        else if (n == 2)
            return 1;

        var dp = new int[2];
        dp[0] = 0;
        dp[1] = 1;

        for (var i = 3; i <= n; i++) {
            var val = ((i - 1L) * (long)(dp[0] + dp[1])) % 1000000007;
            dp[0] = dp[1];
            dp[1] = (int)val;
        }

        return dp[1];
    }
}
