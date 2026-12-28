public class Solution {
    public bool CanFinish(int numCourses, int[][] prerequisites) {
        // Khan's algo

        // arrange
        if (prerequisites.Length == 0)
            return true;

        var adj = new List<int>[numCourses];
        var inDegree = new int[numCourses];
        for (var i = 0; i < prerequisites.Length; i++) {
            var a = prerequisites[i][0];
            var b = prerequisites[i][1];

            if (adj[a] == null)
                adj[a] = new();

            adj[a].Add(b);
            inDegree[b]++;
        }

        var queue = new Queue<int>();
        for (var i = 0; i < numCourses; i++) {
            if (inDegree[i] == 0)
                queue.Enqueue(i);
        }

        var processedCourses = 0;

        // act
        while (queue.Count > 0) {
            var itemCount = queue.Count;
            for (var i = 0; i < itemCount; i++) {
                var course = queue.Dequeue();
                processedCourses++;

                var dependencies = adj[course];
                if (dependencies != null) {
                    foreach (var dCourse in dependencies) {
                        inDegree[dCourse]--;
                        if (inDegree[dCourse] == 0)
                            queue.Enqueue(dCourse);
                    }
                }
            }
        }

        return processedCourses >= numCourses;
    }
}
