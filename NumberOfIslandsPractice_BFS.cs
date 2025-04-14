using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeckOfCards
{
    internal class NumberOfIslandsPracticeBFS
    {
        public class NumberIslandBFSSolution
        {
            public int NumIslands(char[][] grid)
            {
                // Sanity Checks to handle the invalid inputs.
                if (grid == null || grid.Length == 0 || grid[0].Length  == 0)
                {
                    return 0;
                }

                int rows = grid.Length;
                int cols = grid[0].Length;
                int isLandCount = 0;

                // Adding the directions of traversal.
                int[][] directions = [
                    [0,1],   // right direction
                    [0,-1],  // left direction
                    [1,0],  // Downwards
                    [-1,0]  // upwards
                ];

                // Iterating over the cells to perform BFS.
                for (int r = 0; r < grid.Length; r++)
                {
                    for (int c = 0; c < grid[0].Length; c++)
                    {
                        // During the iteration, if we encounter an island, then we increment the count and expolore the other directions.
                        if (grid[r][c] == '1')
                        {
                            isLandCount++;
                            Queue<(int,int)> queue = new Queue<(int,int)>();
                            queue.Enqueue((r,c)); // The Queue will contain the current coordinates of the island.
                            grid[r][c] = '0'; // Marking this cell as visited.

                            while(queue.Count > 0)
                            {
                                // Popping the co-ordinates to explore the further directions.
                                var (x,y) = queue.Dequeue();

                                foreach(var dir in directions)
                                {
                                    int nx = x + dir[0];
                                    int ny = y + dir[1];

                                    if(nx >= 0 && ny >= 0 && nx < rows && ny < cols && grid[nx][ny] == '1')
                                    {
                                        queue.Enqueue((nx,ny));
                                        grid[nx][ny] = '0';
                                    }
                                }
                            }
                        }
                    }
                }

                return isLandCount;
            }


        }
    }
}
