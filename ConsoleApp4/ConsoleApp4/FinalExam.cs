using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp4
{
    public class FinalExam :Exam
    {
        public FinalExam(int time, int numberOfQuestions, Subject subject)
            : base(time, numberOfQuestions, subject) { }

        public override void ShowExam()
        {
            int score = 0;

            for (int i = 0; i < Questions.Length; i++)
            {
                Console.Clear();
                Console.WriteLine($"Question {i + 1} of {Questions.Length}");
                Questions[i].Display();

                Console.Write("Enter your answer (text or number): ");
                string userAnswer = Console.ReadLine()?.Trim();
                StudentAnswers[i] = userAnswer;
                bool correct = false;

                if (Questions[i] is MCQQuestion)
                {
                    if (Questions[i].RightAnswer.AnswerText.Equals(userAnswer, StringComparison.OrdinalIgnoreCase))
                        correct = true;
                    else
                    {
                        if (int.TryParse(userAnswer, out int ansNum))
                        {
                            if (ansNum >= 1 && ansNum <= Questions[i].AnswerList.Length)
                            {
                                if (Questions[i].AnswerList[ansNum - 1].AnswerText.Equals(Questions[i].RightAnswer.AnswerText, StringComparison.OrdinalIgnoreCase))
                                    correct = true;
                            }
                        }
                    }
                }
                else if (Questions[i] is TrueFalseQuestion)
                {
                    if (Questions[i].RightAnswer.AnswerText.Equals(userAnswer, StringComparison.OrdinalIgnoreCase))
                        correct = true;
                    else if (userAnswer == "1" && Questions[i].RightAnswer.AnswerText == "True")
                        correct = true;
                    else if (userAnswer == "2" && Questions[i].RightAnswer.AnswerText == "False")
                        correct = true;
                }
                if (correct)
                    score += Questions[i].Mark;

                Console.WriteLine("Press Enter to continue...");
                Console.ReadLine();
            }
            Console.Clear();
            Console.WriteLine("===== Exam Finished =====");
            Console.WriteLine($"Your total score: {score} out of {Questions.Sum(q => q.Mark)}\n");

            Console.WriteLine("===== Exam Review =====");
            for (int i = 0; i < Questions.Length; i++)
            {
                var q = Questions[i];
                Console.WriteLine($"Q{i + 1}: {q.Body}");
                Console.WriteLine($"Your Answer   : {StudentAnswers[i]}");
                Console.WriteLine($"Right Answer  : {q.RightAnswer.AnswerText}");
                int qScore = q.RightAnswer.AnswerText.Equals(StudentAnswers[i], StringComparison.OrdinalIgnoreCase)
                   || (int.TryParse(StudentAnswers[i], out int num) && q.AnswerList[num - 1].AnswerText == q.RightAnswer.AnswerText)
                   ? q.Mark : 0;

                Console.WriteLine($"Score         : {qScore} / {q.Mark}");
                Console.WriteLine(new string('-', 30));
            }
        }

    }
        }
