using System;
using Helix.Genetics;

namespace Helix.Utilities
{
    internal static class CyclicConnectionTest
    {
        public static IEnumerable<int> CyclicNodeIds(this List<Connection> connections)
        {
            // Build adjacency list
            var adjacencyList = new Dictionary<int, List<int>>();
            var allNodes = new HashSet<int>();

            foreach (var conn in connections)
            {
                allNodes.Add(conn.SourceId);
                allNodes.Add(conn.DestinationId);

                if (!adjacencyList.ContainsKey(conn.SourceId))
                {
                    adjacencyList[conn.SourceId] = new List<int>();
                }
                adjacencyList[conn.SourceId].Add(conn.DestinationId);
            }

            // Use DFS to find all nodes that are part of cycles
            var cyclicNodes = new HashSet<int>();
            var visiting = new HashSet<int>();
            var visited = new HashSet<int>();

            foreach (var node in allNodes)
            {
                if (!visited.Contains(node))
                {
                    DFS(node, adjacencyList, visiting, visited, cyclicNodes, new Stack<int>());
                }
            }

            return cyclicNodes;
        }

        private static bool DFS(
            int node,
            Dictionary<int, List<int>> adjacencyList,
            HashSet<int> visiting,
            HashSet<int> visited,
            HashSet<int> cyclicNodes,
            Stack<int> path)
        {
            if (visiting.Contains(node))
            {
                // Found a cycle - mark all nodes in the cycle path
                var cycleNodes = new List<int>();
                var foundStart = false;
                foreach (var n in path.Reverse())
                {
                    if (n == node) foundStart = true;
                    if (foundStart) cycleNodes.Add(n);
                }
                cycleNodes.Add(node);

                foreach (var n in cycleNodes)
                {
                    cyclicNodes.Add(n);
                }
                return true;
            }

            if (visited.Contains(node))
            {
                return false;
            }

            visiting.Add(node);
            path.Push(node);

            if (adjacencyList.ContainsKey(node))
            {
                foreach (var neighbor in adjacencyList[node])
                {
                    if (DFS(neighbor, adjacencyList, visiting, visited, cyclicNodes, path))
                    {
                        // This node is part of a cycle path
                        cyclicNodes.Add(node);
                    }
                }
            }

            path.Pop();
            visiting.Remove(node);
            visited.Add(node);

            return false;
        }
    }
}
