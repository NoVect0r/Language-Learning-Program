using NAudio.Wave;
using System;
using System.IO;
using System.Threading.Tasks;
using Whisper.net;

namespace _20250520.Services
{
    public class WhisperSTTHelper
    {
        private WaveInEvent waveIn;
        private WaveFileWriter writer;
        private readonly string recordedWavPath = Path.Combine("recordings", "recorded.wav");
        private readonly string modelPath = Path.Combine("Models", "Whisper_model_6.bin");

        public WhisperSTTHelper()
        {
            Directory.CreateDirectory("recordings");
        }

        public Task StartRecordingAsync()
        {
            waveIn = new WaveInEvent();
            waveIn.WaveFormat = new WaveFormat(16000, 1);
            writer = new WaveFileWriter(recordedWavPath, waveIn.WaveFormat);

            waveIn.DataAvailable += (s, a) =>
            {
                writer.Write(a.Buffer, 0, a.BytesRecorded);
            };

            waveIn.RecordingStopped += (s, a) =>
            {
                writer?.Dispose();
                writer = null;

                waveIn?.Dispose();
                waveIn = null;
            };

            waveIn.StartRecording();
            return Task.CompletedTask;
        }

        public Task StopRecordingAsync()
        {
            if (waveIn != null)
            {
                TaskCompletionSource<bool> tcs = new TaskCompletionSource<bool>();

                waveIn.RecordingStopped += (s, e) =>
                {
                    writer?.Dispose();
                    writer = null;

                    waveIn?.Dispose();
                    waveIn = null;

                    tcs.SetResult(true);
                };

                waveIn.StopRecording();
                return tcs.Task;  // 녹음 종료와 Dispose까지 기다림
            }

            return Task.CompletedTask;
        }


        public async Task<string> TranscribeWavToTextAsync()
        {
            if (!File.Exists(modelPath))
                return "❌ 모델 파일이 존재하지 않습니다.";

            if (!File.Exists(recordedWavPath))
                return "❌ 녹음된 wav 파일이 존재하지 않습니다.";

            using var factory = WhisperFactory.FromPath(modelPath);
            using var processor = factory.CreateBuilder()
                .WithLanguage("en")
                .Build();

            using var audioStream = File.OpenRead(recordedWavPath);
            string result = "";

            await foreach (var segment in processor.ProcessAsync(audioStream))
            {
                result += segment.Text + " ";
            }

            return result.Trim();
        }
    }
}
