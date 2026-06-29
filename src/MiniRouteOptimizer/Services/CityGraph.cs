using MiniRouteOptimizer.Models;

namespace MiniRouteOptimizer.Services;

public sealed class CityGraph
{
    private readonly Dictionary<string, List<Edge>> _adjacency = new(StringComparer.Ordinal);

    public void AddConnection(string from, string to, int cost)
    {
        if (string.IsNullOrWhiteSpace(from))
        {
            throw new ArgumentException("Origin vertex is required.", nameof(from));
        }

        if (string.IsNullOrWhiteSpace(to))
        {
            throw new ArgumentException("Destination vertex is required.", nameof(to));
        }

        if (cost < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(cost), "Connection cost cannot be negative.");
        }

        if (!_adjacency.TryGetValue(from, out var edges))
        {
            edges = new List<Edge>();
            _adjacency[from] = edges;
        }

        _adjacency.TryAdd(to, new List<Edge>());
        edges.Add(new Edge(from, to, cost));
    }

    public IReadOnlyCollection<string> GetVertices()
    {
        return _adjacency.Keys.ToArray();
    }

    public IReadOnlyCollection<Edge> GetEdges()
    {
        return _adjacency.Values.SelectMany(edges => edges).ToArray();
    }

    public IReadOnlyCollection<Edge> GetNeighbors(string vertex)
    {
        return _adjacency.TryGetValue(vertex, out var edges)
            ? edges.ToArray()
            : Array.Empty<Edge>();
    }
}
