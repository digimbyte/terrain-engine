using System;

[Serializable]
public struct SList<T>
{
    public T[] array;
    public int Count;
    public int Lenght;
    public int DoubleSize;

    public SList(int Capacity)
    {
        this.Count = 0;
        this.array = new T[Capacity];
        this.Lenght = Capacity;
        this.DoubleSize = 0;
    }

    public SList(int Capacity,int DoubleSize)
    {
        this.Count = 0;
        this.array = new T[Capacity];
        this.Lenght = Capacity;
        this.DoubleSize = DoubleSize;
    }

    public void Add(T value)
    {
        if (Lenght == Count)
        {
            int newLen = (DoubleSize == 0) ? Math.Max(Count * 2, 1) : Math.Max(Count + DoubleSize, Count + 1);
            T[] newArray = new T[newLen];
            Array.Copy(array, 0, newArray, 0, Count);
            array = newArray;
            Lenght = newLen;
        }

        array[Count++] = value;
    }

    public void AddSafe(T value)
    {
        array[Count++] = value;
    }

    public void AddSafe(T valueA, T valueB, T valueC, T valueD)
    {
        CheckArray(4);
        array[Count++] = valueA;
        array[Count++] = valueB;
        array[Count++] = valueC;
        array[Count++] = valueD;
    }

    public void AddRange(T[] values)
    {
        int Size = values.Length;
        if (Lenght - (Count + Size) <= 0)
        {
            int newLen = Math.Max(Count * 2 + Size, Count + Size + 1);
            T[] newArray = new T[newLen];
            Array.Copy(array, 0, newArray, 0, Count);
            array = newArray;
            Lenght = newLen;
        }

        Array.Copy(values, 0, array, Count, Size);
        Count += Size;
    }

    public void AddRange(SList<T> values)
    {
        int Size = values.Length;
        if (Lenght - (Count + Size) <= 0)
        {
            int newLen = Math.Max(Count * 2 + Size, Count + Size + 1);
            T[] newArray = new T[newLen];
            Array.Copy(array, 0, newArray, 0, Count);
            array = newArray;
            Lenght = newLen;
        }

        Array.Copy(values.array, 0, array, Count, Size);
        Count += Size;
    }

    public bool Remove(T obj)
    {
        int Index = Array.IndexOf(array, obj, 0, Count);
        if (Index >= 0)
        {
            RemoveAt(Index);
            return true;
        }

        return false;
    }

    public void RemoveAt(int index)
    {
        if ((uint)index >= (uint)Count)
        {
            return;
        }

        --Count;
        if (index < Count)
        {
            Array.Copy(array, index + 1, array, index, Count - index);
        }

        array[Count] = default(T);
    }

    public bool Contains(T obj)
    {
        if (Array.IndexOf(array, obj, 0, Count) >= 0)
        {
            return true;
        }

        return false;
    }

    public void Set(T[] values)
    {
        array = values;
        Lenght = values.Length;
        Count = Lenght;
    }

    public void Clear()
    {
        if (Count > 0)
        {
            Array.Clear(array, 0, array.Length);
        }
        Count = 0;

    }

    /// <summary>
    /// Do not reset array, only to use if list do not contains any reference for GC
    /// </summary>
    public void ClearFast()
    {
        Count = 0;
    }

    public T[] ToArray()
    {
        if (Count == 0)
            return null;

        T[] New = new T[Count];
        Array.Copy(array, New, Count);
        return New;
    }

    public void CheckArray(int Size)
    {
        if (Lenght - (Count + Size) <= 0)
        {
            int newLen = (DoubleSize == 0) ? Math.Max(Count * 2 + Size, Count + Size + 1) : Math.Max(Count + DoubleSize + Size, Count + Size + 1);
            T[] newArray = new T[newLen];
            Array.Copy(array, 0, newArray, 0, Count);
            array = newArray;
            Lenght = newLen;
        }
    }


    public int Length
    {
        get
        {
            return Count;
        }
    }

}