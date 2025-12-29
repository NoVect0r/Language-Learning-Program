using _20250520.Services;
using _20250520.Shared;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _20250520.Tabs
{
    public class ConversationTab : UserControl
    {
        private TextBox conversationInputBox;
        private Button btnSend;
        private RichTextBox conversationBox;
        private RichTextBox correctionBox;

        private GPTService gptService;

        public ConversationTab()
        {
            this.Dock = DockStyle.Fill;
            InitializeComponents();
            gptService = new GPTService(AppSettings.OpenAIApiKey);
            HookEvents();
        }

        private void InitializeComponents()
        {
            conversationInputBox = new TextBox { Location = new Point(20, 20), Width = 600 };
            btnSend = new Button { Text = "보내기", Location = new Point(640, 18), Size = new Size(100, 30) };
            conversationBox = new RichTextBox
            {
                Location = new Point(20, 60),
                Size = new Size(740, 280),
                ReadOnly = true,
                WordWrap = true,
                ScrollBars = RichTextBoxScrollBars.Vertical
            };
            correctionBox = new RichTextBox
            {
                Location = new Point(20, 350),
                Size = new Size(740, 180),
                ReadOnly = true,
                WordWrap = true,
                ScrollBars = RichTextBoxScrollBars.Vertical
            };

            this.Controls.AddRange(new Control[] { conversationInputBox, btnSend, conversationBox, correctionBox });
        }

        private void HookEvents()
        {
            btnSend.Click += async (s, e) => await HandleUserMessage();

            conversationInputBox.KeyDown += async (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    await HandleUserMessage();
                }
            };
        }

        private async Task HandleUserMessage()
        {
            string userInput = conversationInputBox.Text.Trim();
            if (string.IsNullOrEmpty(userInput))
            {
                MessageBox.Show("메시지를 입력해주세요.", "입력 누락", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            conversationBox.AppendText($"🧑‍🎓 {userInput}\n");
            conversationInputBox.Clear();

            string gptResponse = await gptService.GetResponseAsync(userInput);
            conversationBox.AppendText($"🤖 {gptResponse}\n\n");

            var (corrected, enFeedback, krFeedback, _) = await gptService.GetGptFeedbackAsync(userInput);
            string feedbackText = $"✔ 교정된 문장:\n{corrected}\n\n📘 Grammar Notes:\n";

            if (enFeedback.Count == 0)
            {
                feedbackText += "- No issues found.\n";
            }
            else
            {
                foreach (var item in enFeedback)
                    feedbackText += $"- {item}\n";
            }

            if (krFeedback.Count > 0)
            {
                feedbackText += "\n🈶 한글 설명:\n";
                foreach (var item in krFeedback)
                    feedbackText += $"- {item}\n";
            }

            correctionBox.Text = feedbackText;
        }
    }
}