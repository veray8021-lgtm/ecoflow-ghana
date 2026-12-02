namespace EcoFlowGhana.DataStructures;

/// <summary>Genuine doubly linked list: each node stores Previous and Next references.</summary>
public sealed class DoublyLinkedList<T>
{
    public sealed class Node(T value) { public T Value { get; set; } = value; public Node? Previous { get; set; } public Node? Next { get; set; } }
    public Node? Head { get; private set; }
    public Node? Tail { get; private set; }
    public int Count { get; private set; }

    public void InsertBeginning(T value) { var node = new Node(value) { Next = Head }; if (Head is not null) Head.Previous = node; else Tail = node; Head = node; Count++; }
    public void InsertEnd(T value) { var node = new Node(value) { Previous = Tail }; if (Tail is not null) Tail.Next = node; else Head = node; Tail = node; Count++; }
    public void InsertAt(int position, T value) { if (position < 0 || position > Count) throw new ArgumentOutOfRangeException(nameof(position)); if (position == 0) { InsertBeginning(value); return; } if (position == Count) { InsertEnd(value); return; } var current = NodeAt(position); var node = new Node(value) { Previous = current.Previous, Next = current }; current.Previous!.Next = node; current.Previous = node; Count++; }
    public bool Delete(Predicate<T> match) { for (var n = Head; n is not null; n = n.Next) if (match(n.Value)) { if (n.Previous is not null) n.Previous.Next = n.Next; else Head = n.Next; if (n.Next is not null) n.Next.Previous = n.Previous; else Tail = n.Previous; Count--; return true; } return false; }
    public T? Find(Predicate<T> match) { for (var n = Head; n is not null; n = n.Next) if (match(n.Value)) return n.Value; return default; }
    public bool Update(Predicate<T> match, Action<T> update) { for (var n = Head; n is not null; n = n.Next) if (match(n.Value)) { update(n.Value); return true; } return false; }
    public IReadOnlyList<T> Forward() { var result = new List<T>(); for (var n = Head; n is not null; n = n.Next) result.Add(n.Value); return result; }
    public IReadOnlyList<T> Backward() { var result = new List<T>(); for (var n = Tail; n is not null; n = n.Previous) result.Add(n.Value); return result; }
    public T? At(int position) => position < 0 || position >= Count ? default : NodeAt(position).Value;
    private Node NodeAt(int position) { if (position < Count / 2) { var n = Head!; for (var i = 0; i < position; i++) n = n.Next!; return n; } else { var n = Tail!; for (var i = Count - 1; i > position; i--) n = n.Previous!; return n; } }
}
