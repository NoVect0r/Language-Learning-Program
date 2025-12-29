using _20250520.Services;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using NAudio.Wave;
using ScottPlot;

namespace _20250520.Tabs
{
    public class HybridChatTab : UserControl
    {
        // 기존 컨트롤들
        private TextBox inputBox;
        private Button btnSend;
        private Button btnStartRecording;
        private Button btnStopRecording;
        private RichTextBox conversationBox;
        private RichTextBox feedbackBox;

        // 볼륨 시각화를 위한 컨트롤 & 필드
        private ProgressBar pbVolume;
        private readonly int SampleRate = 16000;           // Whisper 권장값
        private readonly int BufferMilliseconds = 50;      // 타이머와 버퍼 주기
        private readonly double[] audioValues;
        private WaveInEvent? waveIn;
        private System.Windows.Forms.Timer volumeTimer;

        private WhisperSTTHelper whisperHelper;
        private GPTService gptService;

        public HybridChatTab()
        {
            this.Dock = DockStyle.Fill;

            // 버퍼 길이: 샘플레이트 * (밀리초/1000)
            audioValues = new double[SampleRate * BufferMilliseconds / 1000];

            InitializeComponents();
            whisperHelper = new WhisperSTTHelper();
            gptService = new GPTService(Shared.AppSettings.OpenAIApiKey);
            HookEvents();
        }

        private void InitializeComponents()
        {
            // --- 기존 컴포넌트 ---
            inputBox = new TextBox
            {
                Location = new Point(20, 20),
                Width = 600,
                ReadOnly = true,
                TabStop = false,
                Cursor = Cursors.Default
            };
            btnSend = new Button
            {
                Text = "보내기",
                Location = new Point(640, 18),
                Size = new Size(100, 30)
            };
            btnStartRecording = new Button
            {
                Text = "🎙 Start",
                Location = new Point(20, 60),
                Size = new Size(100, 30)
            };
            btnStopRecording = new Button
            {
                Text = "⏹ Stop",
                Location = new Point(130, 60),
                Size = new Size(100, 30),
                Enabled = false
            };
            conversationBox = new RichTextBox
            {
                Location = new Point(20, 120),
                Size = new Size(740, 260),
                ReadOnly = true,
                WordWrap = true,
                ScrollBars = RichTextBoxScrollBars.Vertical
            };
            feedbackBox = new RichTextBox
            {
                Location = new Point(20, 400),
                Size = new Size(740, 160),
                ReadOnly = true,
                WordWrap = true,
                ScrollBars = RichTextBoxScrollBars.Vertical
            };

            pbVolume = new ProgressBar
            {
                Location = new Point(20, 93),
                Size = new Size(720, 20),
                Minimum = 0,
                Maximum = 1000
            };

            this.Controls.AddRange(new Control[]
            {
                inputBox,
                btnSend,
                btnStartRecording,
                btnStopRecording,
                conversationBox,
                feedbackBox,
                pbVolume        // ← 추가
            });

            // 타이머 초기화
            volumeTimer = new System.Windows.Forms.Timer
            {
                Interval = BufferMilliseconds
            };
            volumeTimer.Tick += VolumeTimer_Tick;
        }

        private void HookEvents()
        {
            btnSend.Click += async (s, e) => await HandleUserMessage();
            inputBox.KeyDown += async (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    await HandleUserMessage();
                }
            };

            btnStartRecording.Click += async (s, e) =>
            {
                // 1) Whisper 녹음 시작
                await whisperHelper.StartRecordingAsync();

                // 2) NAudio 녹음 세팅
                waveIn = new WaveInEvent
                {
                    DeviceNumber = 0,
                    WaveFormat = new WaveFormat(SampleRate, 16, 1),
                    BufferMilliseconds = BufferMilliseconds
                };
                waveIn.DataAvailable += WaveIn_DataAvailable;
                waveIn.StartRecording();

                // 3) 볼륨 타이머도 동기화
                volumeTimer.Start();

                btnStartRecording.Enabled = false;
                btnStopRecording.Enabled = true;
            };

            btnStopRecording.Click += async (s, e) =>
            {
                // 1) Whisper 녹음 종료
                await whisperHelper.StopRecordingAsync();

                // 2) NAudio 녹음 중지
                if (waveIn is not null)
                {
                    waveIn.StopRecording();
                    waveIn.Dispose();
                    waveIn = null;
                }
                volumeTimer.Stop();
                pbVolume.Value = 0;

                btnStartRecording.Enabled = true;
                btnStopRecording.Enabled = false;

                // 3) 텍스트 변환 & 처리
                string recognizedText = await whisperHelper.TranscribeWavToTextAsync();
                inputBox.Text = recognizedText;
                if (!string.IsNullOrWhiteSpace(recognizedText))
                    await HandleUserMessage();
            };
        }

        /// <summary>
        /// NAudio의 DataAvailable 이벤트에서 들어온 샘플을 저장
        /// </summary>
        private void WaveIn_DataAvailable(object? sender, WaveInEventArgs e)
        {
            int samples = Math.Min(e.Buffer.Length / 2, audioValues.Length);
            for (int i = 0; i < samples; i++)
                audioValues[i] = BitConverter.ToInt16(e.Buffer, i * 2);
        }

        /// <summary>
        /// 지정된 주기마다 audioValues에서 최대값을 뽑아 ProgressBar에 반영
        /// </summary>
        private void VolumeTimer_Tick(object? sender, EventArgs e)
        {
            int level = (int)audioValues.Max();

            // ProgressBar 최대값 자동 확장
            if (level > pbVolume.Maximum)
                pbVolume.Maximum = level;

            pbVolume.Value = Math.Min(level, pbVolume.Maximum);
        }

        private async Task HandleUserMessage()
        {
            string userInput = inputBox.Text.Trim();
            if (string.IsNullOrEmpty(userInput))
            {
                MessageBox.Show("메시지를 입력해주세요.", "입력 누락", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            conversationBox.AppendText($"🧑‍🎓 {userInput}\n");
            inputBox.Clear();

            string gptResponse = await gptService.GetResponseAsync(userInput);
            conversationBox.AppendText($"🤖 {gptResponse}\n\n");

            var (corrected, enFeedback, krFeedback, _) = await gptService.GetGptFeedbackAsync(userInput);
            string feedbackText = $"✔ 교정된 문장:\n{corrected}\n\n📘 Grammar Notes:\n";

            if (enFeedback.Count == 0)
                feedbackText += "- No issues found.\n";
            else
                foreach (var item in enFeedback)
                    feedbackText += $"- {item}\n";

            if (krFeedback.Count > 0)
            {
                feedbackText += "\n🈶 한글 설명:\n";
                foreach (var item in krFeedback)
                    feedbackText += $"- {item}\n";
            }

            feedbackBox.Text = feedbackText;
        }
    }
}
