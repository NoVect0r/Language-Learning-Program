using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace _20250520.Services
{
    public class GPTService
    {
        private readonly HttpClient httpClient;
        private readonly string apiKey;

        public GPTService(string apiKey)
        {
            this.apiKey = apiKey;
            httpClient = new HttpClient();
            httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);
        }

        // ✅ 1. 문장 교정 및 피드백 요청
        public async Task<(string corrected, List<string> enFeedback, List<string> krFeedback, bool isPerfect)> GetGptFeedbackAsync(string input)
        {
            string prompt =
@"Please correct the following English sentence.
Return the corrected sentence on the first line.
Then list all grammar or usage issues as bullet points in English on the following lines, each starting with '-'.
Then provide Korean translations for each feedback line, in the same order, each starting with '*'.
If there is no problem, say 'No issues found.' in the second line.

Input: \""" + input + "\"";

            var requestBody = new
            {
                model = "gpt-3.5-turbo",
                messages = new[]
                {
                    new { role = "system", content = "You are an English grammar assistant." },
                    new { role = "user", content = prompt }
                },
                temperature = 0.2
            };

            var json = JsonConvert.SerializeObject(requestBody);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            try
            {
                var response = await httpClient.PostAsync("https://api.openai.com/v1/chat/completions", content);
                var responseBody = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    return ($"\u274c GPT \uc694\uccad \uc2e4\ud328: {response.StatusCode}", new List<string>(), new List<string>(), false);
                }

                dynamic result = JsonConvert.DeserializeObject(responseBody);
                string reply = result?.choices?[0]?.message?.content;

                if (string.IsNullOrWhiteSpace(reply))
                    return ("\u26a0 GPT \uc751\ub2f5 \uc5c6\uc74c", new List<string>(), new List<string>(), false);

                var lines = reply.Split(new[] { '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);
                string corrected = lines.Length > 0 ? lines[0].Trim() : "\uad50\uc815 \ubb38\uc7a5 \uc5c6\uc74c";

                var enFeedback = new List<string>();
                var krFeedback = new List<string>();

                for (int i = 1; i < lines.Length; i++)
                {
                    string line = lines[i].Trim();

                    if (line.ToLower().Contains("no issues")) continue;

                    if (line.StartsWith("-"))
                        enFeedback.Add(line.TrimStart('-', ' ').Trim());
                    else if (line.StartsWith("*"))
                        krFeedback.Add(line.TrimStart('*', ' ').Trim());
                }

                bool isPerfect = enFeedback.Count == 0 && krFeedback.Count == 0;
                return (corrected, enFeedback, krFeedback, isPerfect);
            }
            catch (Exception ex)
            {
                return ($"\u26a0 \uc608\uc678 \ubc1c\uc0dd: {ex.Message}", new List<string>(), new List<string>(), false);
            }
        }

        // ✅ 2. 일반 대화용 GPT 응답
        public async Task<string> GetResponseAsync(string userInput)
        {
            var requestBody = new
            {
                model = "gpt-3.5-turbo",
                messages = new[]
                {
                    new { role = "system", content = "You are a helpful conversation partner." },
                    new { role = "user", content = userInput }
                },
                temperature = 0.7
            };

            var json = JsonConvert.SerializeObject(requestBody);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            try
            {
                var response = await httpClient.PostAsync("https://api.openai.com/v1/chat/completions", content);
                var responseBody = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                    return $"\u274c GPT \uc694\uccad \uc2e4\ud328: {response.StatusCode}";

                dynamic result = JsonConvert.DeserializeObject(responseBody);
                string reply = result?.choices?[0]?.message?.content;
                return string.IsNullOrWhiteSpace(reply) ? "\u26a0 GPT \uc751\ub2f5 \uc5c6\uc74c" : reply.Trim();
            }
            catch (Exception ex)
            {
                return $"\u26a0 \uc608\uc678 \ubc1c\uc0dd: {ex.Message}";
            }
        }
    }
}
