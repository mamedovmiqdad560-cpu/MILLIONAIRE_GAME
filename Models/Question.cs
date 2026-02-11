using System;
using System.Collections.Generic;
using System.Text;

namespace Milyoncu.Models
{
    public class Question
    {
        public string question;
        public Answer[] answers;

        public Question(string question, Answer[] answers) {
            this.answers = answers;
            this.question = question;
        }
    }
}
