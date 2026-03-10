namespace Graph.Library
{
    public class Node<T>
    {
        public T Value { get; set; }
        public List<Node<T>> Neighbors { get; set; } = new();

    }
}
