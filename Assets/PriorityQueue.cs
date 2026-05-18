using System.Collections.Generic;

public class PriorityQueue<T>
{
    private List<(T item, int priority, int secondaryPriority)> heap = new List<(T, int, int)>();
    private HashSet<T> itemSet = new HashSet<T>();

    public int Count => heap.Count;
    public bool Contains(T item) => itemSet.Contains(item);

    public void Enqueue(T item, int priority, int secondaryPriority = 0)
    {
        heap.Add((item, priority, secondaryPriority));
        itemSet.Add(item);
        HeapifyUp(heap.Count - 1);
    }

    public T Dequeue()
    {
        T item = heap[0].item;
        itemSet.Remove(item);
        heap[0] = heap[heap.Count - 1];
        heap.RemoveAt(heap.Count - 1);
        if (heap.Count > 0)
            HeapifyDown(0);
        return item;
    }

    public void Clear()
    {
        heap.Clear();
        itemSet.Clear();
    }

    private void HeapifyUp(int index)
    {
        while (index > 0)
        {
            int parent = (index - 1) / 2;
            if (Compare(heap[index], heap[parent]) < 0)
            {
                Swap(index, parent);
                index = parent;
            }
            else break;
        }
    }

    private void HeapifyDown(int index)
    {
        int lastIndex = heap.Count - 1;
        while (true)
        {
            int left = 2 * index + 1;
            int right = 2 * index + 2;
            int smallest = index;

            if (left <= lastIndex && Compare(heap[left], heap[smallest]) < 0)
                smallest = left;
            if (right <= lastIndex && Compare(heap[right], heap[smallest]) < 0)
                smallest = right;

            if (smallest != index)
            {
                Swap(index, smallest);
                index = smallest;
            }
            else break;
        }
    }

    private int Compare((T item, int priority, int secondaryPriority) a, (T item, int priority, int secondaryPriority) b)
    {
        int cmp = a.priority.CompareTo(b.priority);
        if (cmp == 0)
            cmp = a.secondaryPriority.CompareTo(b.secondaryPriority);
        return cmp;
    }

    private void Swap(int i, int j)
    {
        var temp = heap[i];
        heap[i] = heap[j];
        heap[j] = temp;
    }
}
