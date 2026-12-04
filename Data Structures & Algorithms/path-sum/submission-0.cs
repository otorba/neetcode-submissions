/**
 * Definition for a binary tree node.
 * public class TreeNode {
 *     public int val;
 *     public TreeNode left;
 *     public TreeNode right;
 *     public TreeNode(int val=0, TreeNode left=null, TreeNode right=null) {
 *         this.val = val;
 *         this.left = left;
 *         this.right = right;
 *     }
 * }
 */
public class Solution {
    public bool HasPathSum(TreeNode root, int targetSum) {
        var sum = 0;
        return Helper(root, ref sum, targetSum);
    }

    private bool Helper(TreeNode node, ref int currentSum, int targetSum) {
        if (node == null)
            return false;

        currentSum += node.val;
        if (node.left == null && node.right == null && currentSum == targetSum)
            return true;

        if (Helper(node.left, ref currentSum, targetSum))
            return true;

        if (Helper(node.right, ref currentSum, targetSum))
            return true;

        currentSum -= node.val;
        return false;
    }
}