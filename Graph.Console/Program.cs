using Graph.Library;

class program
{
    static void Main(string[] args)
    {
        var casa = new Node<string> { Value = "Casa" };
        var parco = new Node<string> { Value = "Parco" };
        var biblioteca = new Node<string> { Value = "Biblioteca" };
        var bar = new Node<string> { Value = "Bar" };
        var supermercato = new Node<string> { Value = "Supermercato" };
        var pizzeria = new Node<string> { Value = "Pizzeria" };
        var sushi = new Node<string> { Value = "Sushi" };
        var paninoteca = new Node<string> { Value = "Paninoteca" };
        var cinema = new Node<string> { Value = "Cinema" };

        casa.Neighbors = new List<Node<string>> { parco, biblioteca };
        parco.Neighbors = new List<Node<string>> { bar, supermercato };
        bar.Neighbors = new List<Node<string>> { pizzeria };
        supermercato.Neighbors = new List<Node<string>> { paninoteca };
        biblioteca.Neighbors = new List<Node<string>> { cinema };
        cinema.Neighbors = new List<Node<string>> { sushi };

        Console.WriteLine("Con BFS:\n");
        BFS(casa);
        Console.WriteLine();
        Console.WriteLine("Con DFS ricorsivo:\n");
        RecursiveDFS(casa, new HashSet<Node<string>>());
        Console.WriteLine();
        Console.WriteLine("Con DFS:\n");
        DFS(casa);
        Console.WriteLine();
    }
    static void BFS(Node<string> start)
    {
        var visited = new HashSet<Node<string>>();
        var queue = new Queue<Node<string>>();
        queue.Enqueue(start);
        visited.Add(start);
        while (queue.Count > 0)
        {
            var current = queue.Dequeue();
            Console.WriteLine(current.Value);
            foreach (var neighbor in current.Neighbors)
            {
                if (!visited.Contains(neighbor))
                {
                    visited.Add(neighbor);
                    queue.Enqueue(neighbor);
                }
            }
        }
    }

    static void RecursiveDFS(Node<string> node, HashSet<Node<string>> visited)
    {
        if (visited.Contains(node))
            return;

        Console.WriteLine(node.Value);
        visited.Add(node);

        foreach (var neighbor in node.Neighbors)
        {
            RecursiveDFS(neighbor, visited);
        }
    }

    static void DFS(Node<string> start)
    {
        var visited = new HashSet<Node<string>>();
        var stack = new Stack<Node<string>>();
        stack.Push(start);
        visited.Add(start);
        while (stack.Count > 0)
        {
            var current = stack.Pop();
            Console.WriteLine(current.Value);
            foreach (var neighbor in current.Neighbors)
            {
                if (!visited.Contains(neighbor))
                {
                    visited.Add(neighbor);
                    stack.Push(neighbor);
                }
            }
        }
    }
}