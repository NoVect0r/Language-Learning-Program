using _20250520.Models;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace _20250520.Tabs
{
    public class ResultSummaryTab : UserControl
    {
        private DataGridView summaryGrid;

        public ResultSummaryTab()
        {
            this.Dock = DockStyle.Fill;
            InitializeComponents();
        }

        private void InitializeComponents()
        {
            summaryGrid = new DataGridView
            {
                Location = new Point(10, 10),
                Size = new Size(760, 500),
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells,
                RowHeadersVisible = false,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    WrapMode = DataGridViewTriState.True,
                    Font = new Font("맑은 고딕", 10)
                },
                ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
                {
                    Font = new Font("맑은 고딕", 10, FontStyle.Bold)
                }
            };

            summaryGrid.Columns.Add("Korean", "한글 문장");
            summaryGrid.Columns.Add("UserAnswer", "사용자 번역");
            summaryGrid.Columns.Add("CorrectedAnswer", "교정 문장");
            summaryGrid.Columns.Add("Corrections", "피드백 요약");

            this.Controls.Add(summaryGrid);
        }

        public void LoadSummary(List<SentenceSession> sessions)
        {
            summaryGrid.Rows.Clear();

            foreach (var session in sessions)
            {
                summaryGrid.Rows.Add(
                    session.Korean,
                    session.UserAnswer,
                    session.CorrectedAnswer,
                    session.Corrections != null && session.Corrections.Any()
                        ? string.Join("\n", session.Corrections)
                        : "✔ 문제 없음"
                );
            }
        }
    }
}
