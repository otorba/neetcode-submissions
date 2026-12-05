public class Solution {
    public int[] CountBits(int n) {
        var output = new int[n + 1];

        for (var i = 0; i <= n; i++) {
            var count = 0;
            var cur = i;
            while (cur > 0) {
                if ((cur & 1) == 1)
                    count++;
                cur = cur >> 1;
            }
            output[i] = count;
        }

        return output;
    }
}
