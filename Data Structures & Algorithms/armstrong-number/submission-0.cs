public class Solution {
    public bool IsArmstrong(int n) {
        var str = n.ToString();
        var sum = 0D;
        var k = (double)str.Length;
        foreach (var c in str) {
            var number = double.Parse($"{c}");
            sum += Math.Pow(number, k);
        }

        return (int)sum == n;
    }
}
