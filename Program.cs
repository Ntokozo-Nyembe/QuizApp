using Quiz.Services;

namespace Quiz
{
    class Program
    {
        static void Main(string[] args)
        {
            QuizService quizService = new QuizService();
            quizService.StartQuiz();
        }
    }
}
