using _20250520.Services;
using _20250520.Shared;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _20250520.Tabs
{
    public class TranslationTab : UserControl
    {
        private Label koreanSentenceLabel;
        private TextBox translationInputBox;
        private Button btnPrev, btnNext, btnSubmit, btnShowSummary;
        private RichTextBox gptFeedbackBox;

        private SentenceService sentenceService;
        private TabControl mainTabs;
        private ResultSummaryTab resultSummaryTab;
        private GPTService gptService;

        public TranslationTab(TabControl parentTabs, ResultSummaryTab resultTab)
        {
            this.Dock = DockStyle.Fill;
            this.BackColor = Color.WhiteSmoke;

            mainTabs = parentTabs;
            resultSummaryTab = resultTab;

            InitializeComponents();
            InitializeState();
            HookEvents();
            UpdateUI();
        }

        private void InitializeComponents()
        {
            koreanSentenceLabel = new Label { Location = new Point(20, 20), Size = new Size(740, 30) };
            translationInputBox = new TextBox { Location = new Point(20, 60), Width = 740 };
            btnPrev = new Button { Text = "이전", Location = new Point(20, 100), Size = new Size(80, 30) };
            btnNext = new Button { Text = "다음", Location = new Point(100, 100), Size = new Size(80, 30) };
            btnSubmit = new Button { Text = "제출", Location = new Point(180, 100), Size = new Size(80, 30) };
            btnShowSummary = new Button { Text = "결과 요약 보기", Location = new Point(280, 100), Size = new Size(120, 30), Enabled = false };
            gptFeedbackBox = new RichTextBox { Location = new Point(20, 140), Size = new Size(740, 360), ReadOnly = true };

            this.Controls.AddRange(new Control[]
            {
                koreanSentenceLabel, translationInputBox, btnPrev, btnNext,
                btnSubmit, btnShowSummary, gptFeedbackBox
            });
        }

        private void InitializeState()
        {
            gptService = new GPTService(AppSettings.OpenAIApiKey); // 실제 API 키로 교체

            var path = Path.Combine(Application.StartupPath, "sentences.txt");
            var all = LoadSentencesFromFile(path);
            var selected = all.OrderBy(_ => Guid.NewGuid()).Take(5).ToList();
            sentenceService = new SentenceService(selected);
        }

        private List<string> LoadSentencesFromFile(string path)
        {
            if (!File.Exists(path))
            {
                MessageBox.Show($"문장 파일을 찾을 수 없습니다: {path}", "에러", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return new List<string>();
            }

            return File.ReadAllLines(path)
                       .Where(line => !string.IsNullOrWhiteSpace(line))
                       .ToList();
        }

        private void HookEvents()
        {
            btnPrev.Click += (s, e) => { sentenceService.MovePrev(); UpdateUI(); };
            btnNext.Click += (s, e) => { sentenceService.MoveNext(); UpdateUI(); };
            btnShowSummary.Click += (s, e) =>
            {
                resultSummaryTab.LoadSummary(sentenceService.GetAllSessions());
                var resultTabPage = FindTabPageOf(resultSummaryTab);
                if (resultTabPage != null) mainTabs.SelectedTab = resultTabPage;
            };

            translationInputBox.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    btnSubmit.PerformClick();
                }
            };

            btnSubmit.Click += async (s, e) =>
            {
                var userInput = translationInputBox.Text.Trim();
                if (string.IsNullOrEmpty(userInput))
                {
                    MessageBox.Show("번역을 입력해주세요.", "입력 누락", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                sentenceService.SubmitUserAnswer(userInput);
                var (corrected, enFeedback, krFeedback, isPerfect) = await gptService.GetGptFeedbackAsync(userInput);
                var session = sentenceService.GetCurrent();

                var feedbackText = $"✔ 교정된 문장:\n{corrected}\n\n📘 Grammar Notes:\n";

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

                session.CorrectedAnswer = feedbackText;
                session.Corrections = krFeedback;

                UpdateUI();

                if (isPerfect && sentenceService.HasNext)
                {
                    await Task.Delay(1000);
                    sentenceService.MoveNext();
                    UpdateUI();
                }
                else if (!sentenceService.HasNext && isPerfect)
                {
                    resultSummaryTab.LoadSummary(sentenceService.GetAllSessions());
                    var resultTabPage = FindTabPageOf(resultSummaryTab);
                    if (resultTabPage != null) mainTabs.SelectedTab = resultTabPage;
                }
                else if (!sentenceService.HasNext && !isPerfect)
                {
                    btnShowSummary.Enabled = true;
                }
            };
        }

        private void UpdateUI()
        {
            var session = sentenceService.GetCurrent();
            koreanSentenceLabel.Text = session.Korean;
            translationInputBox.Text = session.UserAnswer ?? "";
            gptFeedbackBox.Text = session.CorrectedAnswer ?? "";

            btnPrev.Enabled = sentenceService.HasPrev;
            btnNext.Enabled = sentenceService.HasNext;
            btnShowSummary.Enabled = false;
        }

        private TabPage FindTabPageOf(UserControl control)
        {
            foreach (TabPage tab in mainTabs.TabPages)
            {
                if (tab.Controls.Contains(control))
                    return tab;
            }
            return null;
        }
    }
}
