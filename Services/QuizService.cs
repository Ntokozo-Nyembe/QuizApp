using Quiz.Models;

namespace Quiz.Services
{
    public class QuizService
    {
        private List<Question> _questions;
        private int _score;
        private int _timeLimit = 10; // seconds per question

        public QuizService()
        {
            _questions = new List<Question>
            {
                new Question("Geography", "What is the capital of France?", "Paris"),
                new Question("Programming", "What does OOP stand for?", "Object Oriented Programming"),
                new Question("Programming", "What keyword defines a class in C#?", "class"),
                new Question("Geography", "Which continent is Kenya in?", "Africa")
            };
        }

        public void StartQuiz()
        {
            Console.Clear();
            Console.WriteLine("Select Topic:");
            var topics = _questions.Select(q => q.Topic).Distinct().ToList();

            for (int i = 0; i < topics.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {topics[i]}");
            }

            Console.Write("Choice: ");
            int choice = int.Parse(Console.ReadLine() ?? "1");

            string selectedTopic = topics[choice - 1];

            var selectedQuestions = _questions
                .Where(q => q.Topic == selectedTopic)
                .OrderBy(q => Guid.NewGuid()) // random order
                .ToList();

            foreach (var question in selectedQuestions)
            {
                AskQuestion(question);
            }

            ShowResults(selectedQuestions.Count);
        }

        private void AskQuestion(Question question)
        {
            Console.WriteLine($"\n{question.Text}");
            Console.WriteLine($"You have {_timeLimit} seconds...");

            string userAnswer = ReadLineWithTimeout(_timeLimit);

            if (userAnswer == null)
            {
                Console.WriteLine(" Time's up!");
                return;
            }

            if (userAnswer.Trim().Equals(question.Answer, StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine("Correct!");
                _score++;
            }
            else
            {
                Console.WriteLine($"Incorrect. Answer: {question.Answer}");
            }
        }

        private string? ReadLineWithTimeout(int seconds)
        {
            var task = Task.Run(() => Console.ReadLine());
            bool success = task.Wait(TimeSpan.FromSeconds(seconds));
            return success ? task.Result : null;
        }

        private void ShowResults(int totalQuestions)
        {
            double percentage = (double)_score / totalQuestions * 100;

            Console.WriteLine("\n===== RESULTS =====");
            Console.WriteLine($"Score: {_score}/{totalQuestions}");
            Console.WriteLine($"Percentage: {percentage:F2}%");

            ScoreService.SaveScore(percentage);
        }
    }
}
