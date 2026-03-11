namespace KeyLogger.ports;

public interface IStorageStrategy
{
    void Open(string path);
    void Save(string log);
    void Close();
}

