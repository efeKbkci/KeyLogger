namespace KeyLogger.adapters;

using System;
using System.IO;
using KeyLogger.ports;

public class PlainTextKeyStorage : IStorageStrategy
{
    private StreamWriter writer;
    public void Save(string log)
    {
        if (writer == null)
            throw new InvalidOperationException("Storage not opened.");

        writer.Write(log);
        writer.Flush();
    }

    public void Open(string path)
    {
        Close();
        writer = new StreamWriter(path, false);
    }

    public void Close()
    {
        writer?.Dispose();
        writer = null;
    }
}

