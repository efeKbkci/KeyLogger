namespace KeyLogger.adapters;

using KeyLogger.ports;
using System;
using System.Collections.Generic;

public class LogBuffer : ILogBuffer
{
    public event Action<string> BufferFull;

    private readonly int buffer_size = 25;
    private readonly List<string> buffer = [];

    public void Add(string key)
    {
        buffer.Add(key);

        if (IsFull())
        {
            BufferFull?.Invoke(Flush());
        }
    }

    public string Flush()
    {
        string log = string.Join("", buffer);
        buffer.Clear();
        return log;
    }

    public bool IsFull()
    {
        return buffer.Count >= buffer_size;
    }

    public bool IsEmpty()
    {
        return buffer.Count == 0;
    }
}

