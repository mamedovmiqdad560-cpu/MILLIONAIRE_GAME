using System;
using System.Collections.Generic;
using System.Text;

namespace Milyoncu.Models
{
    public class Answer
    {
        public string answer;
        public bool IsTrue;

        public Answer(string answer,bool IsTrue) {
            this.answer = answer; 
            this.IsTrue = IsTrue;
        }
    }

}
