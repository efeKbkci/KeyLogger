using KeyLogger.use_cases;
using System;
using System.Windows.Forms;
using static System.Windows.Forms.AxHost;

namespace KeyLogger;

enum LoggingState
{
    NoFileSelected,
    Ready,
    Logging
}

public partial class Keylogger : Form
{
    private LoggingManager LoggingManager { get; init; }

    private LoggingState state = LoggingState.NoFileSelected;

    public Keylogger(LoggingManager loggingManager)
    {
        this.LoggingManager = loggingManager;

        InitializeComponent();

        this.AcceptButton = null;
        this.CancelButton = null;

        startButton.TabStop = false;
        stopButton.TabStop = false;
        selectFileButton.TabStop = false;
    }

    private void Form1_Load(object sender, System.EventArgs e)
    {

    }

    private void StartBtnClick(object sender, System.EventArgs e)
    {
        string filePath = this.logFileLabel.Text.Replace("Log File: ", "");

        if (filePath == "None")
        {
            MessageBox.Show("Lütfen bir log dosyası seçin.");
            return;
        }

        LoggingManager.Start(filePath);

        state = LoggingState.Logging;
        UpdateUI();

        this.stateLabel.Text = "Logging Started";
    }

    private void StopBtnClick(object sender, System.EventArgs e)
    {
        LoggingManager.Stop();

        state = LoggingState.NoFileSelected;
        UpdateUI();

        this.stateLabel.Text = "Logging Stopped";
        this.logFileLabel.Text = "Log File: None";
    }

    private void SelectBtnClick(object sender, System.EventArgs e)
    {
        OpenFileDialog dialog = new();

        dialog.Filter = "Text files (*.txt)|*.txt";
        dialog.Title = "Log dosyasını seç";
        dialog.DefaultExt = "txt";
        dialog.AddExtension = true;

        if (dialog.ShowDialog() == DialogResult.OK)
        {
            string path = dialog.FileName;
            this.logFileLabel.Text = $"Log File: {path}";
            state = LoggingState.Ready;
            UpdateUI();
        }
    }
    private void UpdateUI()
    {
        switch (state)
        {
            case LoggingState.NoFileSelected:
                startButton.Enabled = false;
                stopButton.Enabled = false;
                selectFileButton.Enabled = true;
                break;

            case LoggingState.Ready:
                startButton.Enabled = true;
                stopButton.Enabled = false;
                selectFileButton.Enabled = true;
                break;

            case LoggingState.Logging:
                startButton.Enabled = false;
                stopButton.Enabled = true;
                selectFileButton.Enabled = false;
                break;
        }
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        LoggingManager.Stop();
    }
}

