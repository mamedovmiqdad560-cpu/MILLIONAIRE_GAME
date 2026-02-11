using System;
using Milyoncu.Controllers;
using Milyoncu.Models;

public static class Program
{
    public static void Main()
    {
        GameController controller = new GameController();
        Question[] questions = controller.CreateQuestions();
        controller.RandomQuestions(questions);

        for (int qIndex = 0; qIndex < questions.Length; qIndex++)
        {
            Question question = questions[qIndex];

            Console.WriteLine($"Question: {qIndex + 1}");
            Console.WriteLine(question.question);

            for (int i = 0; i < question.answers.Length; i++)
            {
                Console.Write($"{i + 1}) ");
                Console.WriteLine(question.answers[i].answer);
            }

            Console.Write("Choose the correct answer: ");
            int choice = int.Parse(Console.ReadLine());

            if (!question.answers[choice - 1].IsTrue)
            {
                Console.WriteLine("OOOPS! Wrong answer ");
            }
            else
            {
                Console.WriteLine("HOORRAY! Correct answer ");
            }

            controller.CountWrong(question.answers[choice - 1]);



            if (controller.wrongCount == 2)
            {
                Console.WriteLine(" You gave 2 wrong answers. Game Over!");
                Console.WriteLine($"Correct Answers' count: {controller.trueCount}");
                break;
            }
        }
        if (controller.wrongCount <= 1)
        {
            Console.WriteLine("--------------------------------");
            Console.WriteLine($"Wrong Answers' count: {controller.wrongCount}");
            Console.WriteLine($"Correct Answers' count: {controller.trueCount}");
        }


    }
}
