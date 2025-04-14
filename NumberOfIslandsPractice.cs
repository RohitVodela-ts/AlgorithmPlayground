using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeckOfCards
{
    internal class NumberOfIslandsPractice
    {
        public class NumberIslandSolution
        {
            public int NumIslands(char[][] grid)
            {
                // Sanity Checks to handle the invalid inputs.
                if (grid == null || grid.Length == 0 || grid[0].Length  == 0)
                {
                    return 0;
                }

                int isLandCount = 0;

                // Iterating over the cells to perform DFS.
                for (int i = 0; i < grid.Length; i++)
                {
                    for (int j = 0; j < grid[0].Length; j++)
                    {
                        if (grid[i][j] == '1')
                        {
                            PerformDFS(grid,i,j);
                            isLandCount++;
                        }
                    }
                }


                return isLandCount;
            }


            public void PerformDFS(char[][] grid, int i, int j)
            {
                if (i < 0 || i >= grid.Length || j < 0 || j >= grid[0].Length || grid[i][j] == '0')
                {
                    return;
                }

                grid[i][j] = '0'; // Marking the islands as visited by placing a zero over there.

                // Now we are recursively calling the method to perform DFS on the direct neighbours.
                PerformDFS(grid, i + 1, j);
                PerformDFS(grid, i - 1, j);
                PerformDFS(grid, i, j + 1);
                PerformDFS(grid, i, j - 1);
                                  
            }
        }
    }
}
