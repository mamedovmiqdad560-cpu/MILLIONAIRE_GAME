using Milyoncu.Models;

namespace Milyoncu.Controllers
{
    public class GameController
    {
        public int trueCount = 0;
        public int wrongCount = 0;

        Random rand=new Random();

        public Question[] CreateQuestions()
        {
            Question[] questions = new Question[10];

            questions[0] = CreateOneQuestion(
                "What type of programming language is C#?",
                "Procedural",
                "Object-oriented",
                "Markup",
                "Query",
                2
            );

            questions[1] = CreateOneQuestion(
                "What is HTML mainly used for?",
                "Design",
                "Structure",
                "Database",
                "Server logic",
                2
            );

            questions[2] = CreateOneQuestion(
                "What does CSS do?",
                "Logic",
                "Styling",
                "Database management",
                "Server processing",
                2
            );

            questions[3] = CreateOneQuestion(
                "How many bytes is an int in C#?",
                "2",
                "4",
                "8",
                "16",
                2
            );

            questions[4] = CreateOneQuestion(
                "Array indexing starts from which number?",
                "0",
                "1",
                "2",
                "10",
                1
            );

            questions[5] = CreateOneQuestion(
                "How many values can a bool type have?",
                "1",
                "2",
                "3",
                "Infinite",
                2
            );

            questions[6] = CreateOneQuestion(
                "What is the purpose of the 'new' keyword?",
                "Delete an object",
                "Create an object",
                "Read input",
                "Write output",
                2
            );

            questions[7] = CreateOneQuestion(
                "What is the Main method in C#?",
                "A class",
                "A variable",
                "The entry point of the program",
                "A loop",
                3
            );

            questions[8] = CreateOneQuestion(
                "Which platform is C# mainly associated with?",
                "Java",
                ".NET",
                "PHP",
                "Python",
                2
            );

            questions[9] = CreateOneQuestion(
                "What does Console.ReadLine() do?",
                "Writes output",
                "Reads user input",
                "Deletes data",
                "Stops the program",
                2
            );

            return questions;
        }

        Question CreateOneQuestion(
            string questionText,
            string ans1,
            string ans2,
            string ans3,
            string ans4,
            int correctAnswerNo)
        {
            Answer[] answers = new Answer[4];

            answers[0] = new Answer(ans1, correctAnswerNo == 1);
            answers[1] = new Answer(ans2, correctAnswerNo == 2);
            answers[2] = new Answer(ans3, correctAnswerNo == 3);
            answers[3] = new Answer(ans4, correctAnswerNo == 4);

            RandomAnswers(answers);

            return new Question(questionText, answers);
        }
        public void RandomQuestions(Question[] questions)
        {
            for(int i = 0; i < questions.Length; i++)
            {
                int rnd=rand.Next(questions.Length);
                Question temp=questions[i];
                questions[i]=questions[rnd];
                questions[rnd]=temp;
            }
        }
        public void RandomAnswers(Answer[] answers)
        {
            for(int i = 0; i < answers.Length; i++)
            {
                int rnd = rand.Next(answers.Length);
                Answer temp = answers[i];
                answers[i]=answers[rnd];
                answers[rnd] = temp;
            }
        }

        public void CountWrong(Answer answer)
        {
            if (!answer.IsTrue)
            {
                wrongCount++;
            }
            else
            {
                trueCount++;
            }
        }
    }
}
