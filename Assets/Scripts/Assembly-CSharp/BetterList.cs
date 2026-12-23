using System.Collections.Generic;

/// <summary>A list that keeps its buffer when it is cleared.</summary>
public class BetterList<T>
{
    public T[] buffer;
    public int size;

    // 0x162a0b0, MoveNext 0xf90404
    public IEnumerator<T> GetEnumerator()
    {
        if (buffer != null)
        {
            for (int i = 0; i < size; i++)
            {
                yield return buffer[i];
            }
        }
    }

    // 0x162a12c, 0x162a15c
    public T this[int i]
    {
        get { return buffer[i]; }
        set { buffer[i] = value; }
    }

    // 0x162a190
    private void AllocateMore()
    {
        T[] newBuffer = buffer != null ? new T[System.Math.Max(buffer.Length << 1, 32)] : new T[32];
        if (buffer != null && size > 0)
        {
            buffer.CopyTo(newBuffer, 0);
        }
        buffer = newBuffer;
    }

    // 0x162a244
    private void Trim()
    {
        if (size > 0)
        {
            if (size < buffer.Length)
            {
                T[] newBuffer = new T[size];
                for (int i = 0; i < size; i++)
                {
                    newBuffer[i] = buffer[i];
                }
                buffer = newBuffer;
            }
        }
        else
        {
            buffer = null;
        }
    }

    // 0x162a334
    public void Clear()
    {
        size = 0;
    }

    // 0x162a33c
    public void Release()
    {
        size = 0;
        buffer = null;
    }

    // 0x162a34c
    public void Add(T item)
    {
        if (buffer == null || size == buffer.Length)
        {
            AllocateMore();
        }
        buffer[size++] = item;
    }

    // 0x162a3d0
    public void Insert(int index, T item)
    {
        if (buffer == null || size == buffer.Length)
        {
            AllocateMore();
        }
        if (index < size)
        {
            for (int i = size; i > index; i--)
            {
                buffer[i] = buffer[i - 1];
            }
            buffer[index] = item;
            size++;
        }
        else
        {
            Add(item);
        }
    }

    // 0x162a4f4
    public bool Contains(T item)
    {
        if (buffer == null)
        {
            return false;
        }
        for (int i = 0; i < size; i++)
        {
            if (buffer[i].Equals(item))
            {
                return true;
            }
        }
        return false;
    }

    // 0x162a580
    public bool Remove(T item)
    {
        if (buffer != null)
        {
            EqualityComparer<T> comparer = EqualityComparer<T>.Default;
            for (int i = 0; i < size; i++)
            {
                if (comparer.Equals(buffer[i], item))
                {
                    size--;
                    buffer[i] = default(T);
                    for (int j = i; j < size; j++)
                    {
                        buffer[j] = buffer[j + 1];
                    }
                    buffer[size] = default(T);
                    return true;
                }
            }
        }
        return false;
    }

    // 0x162a6d0
    public void RemoveAt(int index)
    {
        if (buffer != null && index < size)
        {
            size--;
            buffer[index] = default(T);
            for (int i = index; i < size; i++)
            {
                buffer[i] = buffer[i + 1];
            }
            buffer[size] = default(T);
        }
    }

    // 0x162a7e8
    public T Pop()
    {
        if (buffer != null && size != 0)
        {
            T item = buffer[--size];
            buffer[size] = default(T);
            return item;
        }
        return default(T);
    }

    // 0x162a83c
    public T[] ToArray()
    {
        Trim();
        return buffer;
    }

    // 0x162a860
    public void Sort(CompareFunc comparer)
    {
        int start = 0;
        int last = size - 1;
        bool changed = true;
        while (changed)
        {
            changed = false;
            for (int i = start; i < last; i++)
            {
                if (comparer(buffer[i], buffer[i + 1]) > 0)
                {
                    T item = buffer[i];
                    buffer[i] = buffer[i + 1];
                    buffer[i + 1] = item;
                    changed = true;
                }
                else if (!changed)
                {
                    start = i == 0 ? 0 : i - 1;
                }
            }
        }
    }

    public delegate int CompareFunc(T left, T right);
}
