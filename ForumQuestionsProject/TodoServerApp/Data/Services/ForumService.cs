using TodoServerApp.Data.Models;

namespace TodoServerApp.Data.Services
{
    // Простой сервис форума. Данные хранятся в памяти во время работы приложения.
    public class ForumService
    {
        private readonly List<ForumUser> users;
        private readonly List<Question> questions;
        private int nextQuestionId;
        private int nextAnswerId;

        public ForumUser CurrentUser { get; private set; }

        public ForumService()
        {
            users = new List<ForumUser>
            {
                new ForumUser { Id = 1, Name = "Студент", IsModerator = false },
                new ForumUser { Id = 2, Name = "Модератор", IsModerator = true }
            };

            CurrentUser = users[0];

            questions = new List<Question>
            {
                new Question
                {
                    Id = 1,
                    Title = "Как начать изучать C#?",
                    Text = "Посоветуйте, с чего лучше начать изучение языка C#.",
                    CreatedAt = DateTime.Now.AddDays(-1),
                    Author = users[0],
                    Rating = 2,
                    Answers = new List<Answer>
                    {
                        new Answer
                        {
                            Id = 1,
                            QuestionId = 1,
                            Text = "Можно начать с основ: переменные, условия, циклы и методы.",
                            CreatedAt = DateTime.Now.AddHours(-12),
                            Author = users[1],
                            Rating = 1
                        }
                    }
                },
                new Question
                {
                    Id = 2,
                    Title = "Что такое Blazor?",
                    Text = "Для чего используется Blazor и на каком языке пишется приложение?",
                    CreatedAt = DateTime.Now.AddHours(-5),
                    Author = users[1],
                    Rating = 1
                }
            };

            nextQuestionId = 3;
            nextAnswerId = 2;
        }

        // Получить все вопросы, которые не скрыты модератором.
        public List<Question> GetQuestions()
        {
            return questions
                .Where(question => !question.IsHidden)
                .OrderByDescending(question => question.CreatedAt)
                .ToList();
        }

        // Получить вопрос по его номеру.
        public Question? GetQuestion(int id)
        {
            return questions.FirstOrDefault(question => question.Id == id && !question.IsHidden);
        }

        // Получить все вопросы для страницы модерации.
        public List<Question> GetAllQuestions()
        {
            return questions.OrderByDescending(question => question.CreatedAt).ToList();
        }

        // Добавить новый вопрос.
        public void AddQuestion(string title, string text)
        {
            Question question = new Question
            {
                Id = nextQuestionId,
                Title = title,
                Text = text,
                CreatedAt = DateTime.Now,
                Author = CurrentUser
            };

            questions.Add(question);
            nextQuestionId++;
        }

        // Добавить ответ к вопросу.
        public void AddAnswer(int questionId, string text)
        {
            Question? question = questions.FirstOrDefault(item => item.Id == questionId);

            if (question == null)
            {
                return;
            }

            Answer answer = new Answer
            {
                Id = nextAnswerId,
                QuestionId = questionId,
                Text = text,
                CreatedAt = DateTime.Now,
                Author = CurrentUser
            };

            question.Answers.Add(answer);
            nextAnswerId++;
        }

        // Изменить рейтинг вопроса.
        public void VoteQuestion(int id, int value)
        {
            Question? question = questions.FirstOrDefault(item => item.Id == id);

            if (question != null)
            {
                question.Rating += value;
            }
        }

        // Изменить рейтинг ответа.
        public void VoteAnswer(int id, int value)
        {
            foreach (Question question in questions)
            {
                Answer? answer = question.Answers.FirstOrDefault(item => item.Id == id);

                if (answer != null)
                {
                    answer.Rating += value;
                    return;
                }
            }
        }

        // Скрыть или вернуть вопрос.
        public void SetQuestionHidden(int id, bool isHidden)
        {
            Question? question = questions.FirstOrDefault(item => item.Id == id);

            if (question != null) 
            {
                question.IsHidden = isHidden;
            }
        }

        // Скрыть или вернуть ответ.
        public void SetAnswerHidden(int id, bool isHidden)
        {
            foreach (Question question in questions)
            {
                Answer? answer = question.Answers.FirstOrDefault(item => item.Id == id);

                if (answer != null)
                {
                    answer.IsHidden = isHidden;
                    return;
                }
            }
        }
    }
}
