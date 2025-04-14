using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SpecialProjects
{
    internal class BalancedBinaryTree
    {
        /**
 * Definition for a binary tree node. */

        public class TreeNode
        {
            public int val;
            public TreeNode left;
            public TreeNode right;
            public TreeNode(int val = 0, TreeNode left = null, TreeNode right = null)
            {
                this.val = val;
                this.left = left;
                this.right = right;
            }
        }
        public class Solution
        {
            public bool IsBalanced(TreeNode root)
            {
                // Performing a DFS to get the height.
                return CheckHeightDFS(root) != -1;
            }

            public int CheckHeightDFS(TreeNode root)
            {

                if (root == null) return 0;

                int leftHeight = CheckHeightDFS(root.left);
                if (leftHeight == -1) return -1;

                int rightHeight = CheckHeightDFS(root.right);
                if (rightHeight == -1) return -1;

                if (Math.Abs(leftHeight - rightHeight) > 1) return -1;

                return Math.Max(leftHeight, rightHeight) + 1;

            }
        }
    }
}
