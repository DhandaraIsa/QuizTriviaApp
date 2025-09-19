using Microsoft.AspNetCore.Mvc;
using QuizTriviaApp.Models;
using QuizTriviaApp.Services;
using System.Collections.Generic;

namespace QuizTriviaApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class QuizController : ControllerBase
    {
        private readonly QuizService _quizService;

        public QuizController(QuizService quizService)
        {
            _quizService = quizService;
        }

        [HttpGet("questions")]
        public ActionResult<List<Question>> GetQuestions()
        {
            var questions = _quizService.GetQuestions();
            return Ok(questions);
        }

        [HttpPost("submit")]
        public ActionResult SubmitAnswer([FromBody] Answer answer)
        {
            var result = _quizService.SubmitAnswer(answer);
            if (result)
            {
                return Ok("Answer submitted successfully.");
            }
            return BadRequest("Failed to submit answer.");
        }

        [HttpGet("score/{username}")]
        public ActionResult<int> GetScore(string username)
        {
            var score = _quizService.GetScore(username);
            return Ok(score);
        }
    }
}