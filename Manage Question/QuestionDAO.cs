using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MultipleChoise.Entity;
using MultipleChoise.Utils;

namespace MultipleChoise.DAO
{
    public class QuestionDAO
    {

        List<Question> questions;

        public QuestionDAO()
        {
            questions = new List<Question>();

        }
        public List<Question> GetAll()
        {
            questions.Clear();
            string fileName = Application.StartupPath + @"\\question.csv";
            StreamReader dr = new StreamReader(fileName);
            while (!dr.EndOfStream)
            {
                string st = dr.ReadLine();
                string[] p;
                if (st != null)
                {
                    p =st.Split(';');
                    if (p.Length >= 0)
                    {
                        Question q = new Question()
                        {
                            Id = p[0].ToString(),
                            Title = p[1].ToString(),
                            A = p[2].ToString(),
                            B = p[3].ToString(),
                            C = p[4].ToString(),
                            D = p[5].ToString(),
                            Result = p[6].ToString()
                        };
                        questions.Add(q);
                    }
                }
            }
            dr.Close();
            return questions;
        }

        public void AddQuestion(Question q)
        {
            q.Title = ManageUltimate.NomalizationString(q.Title);
            questions.Add(q);
        }

        public void RemoveQuestion(Question q)
        {
            questions.Remove(q);
        }


        public void SaveToFile()
        {
            string fileName = Application.StartupPath + @"\\Question.csv";
            StreamWriter wr = new StreamWriter(fileName);
            foreach (Question q in questions)
            {
                wr.WriteLine(q.Id + "," + q.Title + "," + q.Answer1 + "," + q.Answer2 + "," + q.Answer3 + "," + q.Answer4 + "," + q.Result);
            }
            wr.Close();
        }

        public void EditQuestion(string oldTitle, Question q)
        {
            Question que = GetQuestionByTitle(oldTitle);
            if (que != null)
            {
                que.Title = q.Title;
                que.A = q.A;
                que.B = q.B;
                que.C = q.C;
                que.D = q.D;
                que.Result = q.Result;
            }
        }

        public void Edit(Question q)
        {
            Question que = GetQuestionById(q.Id);
            if (que != null)
            {
                que.Title = q.Title;
                que.A = q.A;
                que.B = q.B;
                que.C = q.C;
                que.D = q.D;
                que.Result = q.Result;
            }
        }

        public Question GetQuestionById(string id)
        {
            return (Question)questions.Where(q => q.Id.Trim().ToLower() == id.ToLower());
        }

        public Question GetQuestionByTitle(string title)
        {
            return (Question)questions.Where(q => q.Title.Trim().ToLower() == title.ToLower());
        }
    }
}
