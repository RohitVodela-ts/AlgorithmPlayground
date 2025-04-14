using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static SpecialProjects.BalancedBinaryTree;

namespace SpecialProjects
{
    internal class MaximumDepthOfBinaryTree
    {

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

        public class MaxDepthSolution
        {
            public int MaxDepth(TreeNode root)
            {
                // First we declare a queue to store the levels.
                Queue<TreeNode> queue = new Queue<TreeNode>();
                int numberOfLevels = 0;

                // We will enqueue the root node first.
                queue.Enqueue(root);

                //Infinite While Loop to traverse over the nodes.
                while (true)
                {
                    int nodeCountAtlevel = queue.Count;
                    // Exit Condition, If the queueSize is empty then exit.
                    if (nodeCountAtlevel == 0)
                    {
                        return numberOfLevels;
                    }

                    while (nodeCountAtlevel > 0)
                    {
                        TreeNode element = queue.Dequeue();

                        // Left Node Calculation
                        if (element.left != null)
                            queue.Enqueue(element.left);

                        // Right Node Calculation
                        if (element.right != null)
                            queue.Enqueue(element.right);

                        nodeCountAtlevel--;

                    }

                    // Incrementing the number of levels.
                    numberOfLevels++;

                }
            }
        }

    }
}
