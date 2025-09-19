using System.Collections.Generic;
using System.Linq;
using QuizTriviaApp.Models;

namespace QuizTriviaApp.Services
{
    public class QuizService
    {
        private readonly QuizContext _context;

        public QuizService(QuizContext context)
        {
            _context = context;
        }

        public List<Question> GetQuestions()
        {
            return _context.Questions.Include(q => q.Answers).ToList();
        }

        public bool SubmitAnswer(int questionId, int answerId)
        {
            var question = _context.Questions.Include(q => q.Answers).FirstOrDefault(q => q.Id == questionId);
            if (question == null)
            {
                return false;
            }

            var answer = question.Answers.FirstOrDefault(a => a.Id == answerId);
            return answer != null && answer.IsCorrect;
        }

        public int CalculateScore(List<int> correctAnswers)
        {
            return correctAnswers.Count;
        }
    }
}