using System.Windows.Forms;

namespace KeyLogger.ports;

public interface IKeyProcessor
{
    string ProcessKey(Keys key);
}

