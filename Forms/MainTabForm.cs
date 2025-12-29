using _20250520.Tabs;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace _20250520
{
    public partial class MainTabForm : Form
    {
        private TabControl mainTabControl;

        private TranslationTab translationTab;
        private ConversationTab conversationTab;
        private ResultSummaryTab resultSummaryTab;
        private HybridChatTab hybridChatTab;

        public MainTabForm()
        {
            InitializeComponent();
            InitializeUI();
        }

        private void InitializeUI()
        {
            this.Text = "GPT 영어 학습 도우미";
            this.Size = new Size(800, 650);

            mainTabControl = new TabControl { Dock = DockStyle.Fill };

            // 결과 요약 탭 먼저 생성 (참조 전달을 위해)
            resultSummaryTab = new ResultSummaryTab();

            // TranslationTab에 탭 컨트롤과 결과 요약 탭 전달
            translationTab = new TranslationTab(mainTabControl, resultSummaryTab);
            conversationTab = new ConversationTab();

            // 음성 대화 탭 생성
            hybridChatTab = new HybridChatTab();

            // 탭 페이지 생성
            var tab1 = new TabPage("문장 번역 모드");
            tab1.Controls.Add(translationTab);

            var tab2 = new TabPage("실시간 대화 모드");
            tab2.Controls.Add(conversationTab);

            var tab3= new TabPage("실시간 음성 대화 모드");
            tab3.Controls.Add(hybridChatTab);

            // 탭 컨트롤에 추가
            mainTabControl.TabPages.Add(tab1);
            mainTabControl.TabPages.Add(tab2);
            mainTabControl.TabPages.Add(tab3);

            this.Controls.Add(mainTabControl);
        }
    }
}