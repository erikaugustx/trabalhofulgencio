using MiniRouteOptimizer.Models;

namespace MiniRouteOptimizer.Services;

public sealed class DijkstraService
{
    public RouteResult FindShortestPath(CityGraph graph, string origin, string destination)
    {
        ArgumentNullException.ThrowIfNull(graph);

        if (string.IsNullOrWhiteSpace(origin))
        {
            throw new ArgumentException("Origin vertex is required.", nameof(origin));
        }

        if (string.IsNullOrWhiteSpace(destination))
        {
            throw new ArgumentException("Destination vertex is required.", nameof(destination));
        }

        if (origin == destination)
        {
            return new RouteResult(new[] { origin }, 0);
        }

        var distances = graph
            .GetVertices()
            .ToDictionary(vertex => vertex, _ => int.MaxValue, StringComparer.Ordinal);

        if (!distances.ContainsKey(origin) || !distances.ContainsKey(destination))
        {
            return new RouteResult(Array.Empty<string>(), int.MaxValue);
        }

        var previous = new Dictionary<string, string>(StringComparer.Ordinal);
        var queue = new PriorityQueue<string, int>();

        distances[origin] = 0;
        queue.Enqueue(origin, 0);

        while (queue.TryDequeue(out var current, out var queuedDistance))
        {
            if (queuedDistance > distances[current])
            {
                continue;
            }

            if (current == destination)
            {
                break;
            }

            foreach (var edge in graph.GetNeighbors(current))
            {
                if (distances[current] > int.MaxValue - edge.Cost)
                {
                    continue;
                }

                var candidateDistance = distances[current] + edge.Cost;

                if (candidateDistance >= distances[edge.To])
                {
                    continue;
                }

                distances[edge.To] = candidateDistance;
                previous[edge.To] = current;
                queue.Enqueue(edge.To, candidateDistance);
            }
        }

        if (distances[destination] == int.MaxValue)
        {
            return new RouteResult(Array.Empty<string>(), int.MaxValue);
        }

        var path = new Stack<string>();
        var step = destination;

        while (true)
        {
            path.Push(step);

            if (step == origin)
            {
                break;
            }

            if (!previous.TryGetValue(step, out step!))
            {
                return new RouteResult(Array.Empty<string>(), int.MaxValue);
            }
        }

        return new RouteResult(path.ToArray(), distances[destination]);
    }
}
