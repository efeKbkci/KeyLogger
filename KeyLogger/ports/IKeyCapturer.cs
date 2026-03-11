namespace KeyLogger.ports;

using System;
using System.Windows.Forms;

public interface IKeyCapturer
{
    /*
     * Klavye üzerinde bir tuşa basıldığı zaman KeyCaptured.Invoke() metodu çağrılacak. 
     * IKeyProcessor sınıfından bir metot bu metodu dinleyerek basılan tuşu işleyecek ve KeyStorage sınıfına kaydedecek.
     */
    event Action<Keys> KeyCaptured;
    void StartCapturing();
    void StopCapturing();
}

