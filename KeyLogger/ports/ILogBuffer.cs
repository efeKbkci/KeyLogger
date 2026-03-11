using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KeyLogger.ports;

public interface ILogBuffer 
{   
    event Action<string> BufferFull;
    void Add(string key);
    bool IsFull();
    bool IsEmpty();
    string Flush();
}

