using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _20250520.Models
{
    public class SentenceSession
    {
        public string Korean { get; set; }               // 제시된 한글 문장
        public string UserAnswer { get; set; }           // 사용자가 입력한 번역
        public string CorrectedAnswer { get; set; }      // GPT가 교정한 문장
        public List<string> Corrections { get; set; }    // GPT 피드백

        public SentenceSession(string korean)
        {
            Korean = korean;
            UserAnswer = string.Empty;
            CorrectedAnswer = string.Empty;
            Corrections = new List<string>();
        }
    }
}
