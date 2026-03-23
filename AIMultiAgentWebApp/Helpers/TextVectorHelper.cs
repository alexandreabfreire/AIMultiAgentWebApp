using System.Text.RegularExpressions;

namespace AIMultiAgentWebApp.Helpers
{
    public static class TextVectorHelper
    {
        // Cria vetor Bag-of-Words
        public static Dictionary<string, int> ToVector(string text)
        {
            var words = Regex.Split(text.ToLower(), @"\W+")
                             .Where(w => !string.IsNullOrWhiteSpace(w));

            var vector = new Dictionary<string, int>();
            foreach (var w in words)
            {
                if (vector.ContainsKey(w)) vector[w]++;
                else vector[w] = 1;
            }
            return vector;
        }

        // Calcula similaridade do cosseno
        public static double CosineSimilarity(Dictionary<string, int> vecA, Dictionary<string, int> vecB)
        {
            double dot = 0;
            foreach (var kv in vecA)
            {
                if (vecB.TryGetValue(kv.Key, out int val))
                    dot += kv.Value * val;
            }

            double magA = Math.Sqrt(vecA.Values.Sum(v => v * v));
            double magB = Math.Sqrt(vecB.Values.Sum(v => v * v));

            if (magA == 0 || magB == 0) return 0;
            return dot / (magA * magB);
        }

        // Encontra o melhor match de uma lista de candidatos
        public static string BestMatch(string input, IEnumerable<string> candidates, out double score)
        {
            var inputVec = ToVector(input);
            string best = null;
            double bestScore = 0;

            foreach (var candidate in candidates)
            {
                var candidateVec = ToVector(candidate);
                var sim = CosineSimilarity(inputVec, candidateVec);
                if (sim > bestScore)
                {
                    bestScore = sim;
                    best = candidate;
                }
            }

            score = bestScore;
            return best;
        }
    }
}