using _20250520.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _20250520.Services
{
    public class SentenceService
    {
        private readonly List<SentenceSession> _sessions;
        private int _index = 0;

        public SentenceService(List<string> sentenceList)
        {
            _sessions = sentenceList
                .Select(kor => new SentenceSession(kor))
                .ToList();
        }

        public SentenceSession GetCurrent() => _sessions[_index];
        public bool HasNext => _index < _sessions.Count - 1;
        public bool HasPrev => _index > 0;

        public void MoveNext()
        {
            if (HasNext) _index++;
        }

        public void MovePrev()
        {
            if (HasPrev) _index--;
        }

        public void SubmitUserAnswer(string userInput)
        {
            GetCurrent().UserAnswer = userInput;
        }

        public int CurrentIndex => _index;
        public int TotalCount => _sessions.Count;

        public List<SentenceSession> GetAllSessions()
        {
            return _sessions;
        }
    }
}
