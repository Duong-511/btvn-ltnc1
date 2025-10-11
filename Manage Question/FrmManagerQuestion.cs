using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MultipleChoise.Entity;
using MultipleChoise.Interface;
using MultipleChoise.BUS;

namespace MultipleChoise.Views
{
    public partial class FrmManagerQuestion : Form
    {
        IQuestionBus questionBus = new QuestionBus();
        public FrmManagerQuestion()
        {
            InitializeComponent();
            questionBus = new QuestionBus();
        }

        private void FrmManagerQuestion_Load(object sender, EventArgs e)
        {
            dgvQuestion.DataSource = questionBus.GetAllQuestions();
        }

        private void dgvQuestion_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            int curRow = dgvQuestion.CurrentCell.RowIndex;
            Question oldQuest = new Question();
            oldQuest.Title = dgvQuestion.Rows[curRow].Cells["Title"].Value.ToString();
            oldQuest.A = dgvQuestion.Rows[curRow].Cells["A"].Value.ToString();
            oldQuest.B = dgvQuestion.Rows[curRow].Cells["B"].Value.ToString();
            oldQuest.C = dgvQuestion.Rows[curRow].Cells["C"].Value.ToString();
            oldQuest.D = dgvQuestion.Rows[curRow].Cells["D"].Value.ToString();
            oldQuest.Result = dgvQuestion.Rows[curRow].Cells["Result"].Value.ToString();

            txtTitle.Text = oldQuest.Title;
            txtA.Text = oldQuest.A;
            txtB.Text = oldQuest.B;
            txtC.Text= oldQuest.C;
            txtD.Text = oldQuest.D;

            if (oldQuest.Result.Equals(oldQuest.A))
            {
                rdoA1.Checked = true;
            }
            if (oldQuest.Result.Equals(oldQuest.B))
            {
                rdoA2.Checked = true;
            }
            if (oldQuest.Result.Equals(oldQuest.C))
            {
                rdoA3.Checked = true;
            }
            if (oldQuest.Result.Equals(oldQuest.D))
            {
                rdoA4.Checked = true;
            }

            btnAdd.Enabled = false;
            btnEdit.Enabled = true;
            btnDelete.Enabled = true;
        }

        private Question CreateQuestion()
        {
            Question question = new Question();
            question.Title = txtTitle.Text;
            question.A = txtA.Text;
            question.B = txtB.Text;
            question.C = txtC.Text;
            question.D = txtD.Text;

            if (rdoA1.Checked) question.Result = txtA.Text;
            if (rdoA2.Checked) question.Result = txtB.Text;
            if (rdoA3.Checked) question.Result = txtC.Text;
            if (rdoA4.Checked) question.Result = txtD.Text;
            return question;
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            Question question = CreateQuestion();

            try
            {
                questionBusiness.EditQuestion(question.Title, question);
                Question qo = question.Find(q <= q.Title.Equals(question.Title));
                if (qo != null) {
                    qo.Title = question.Title;
                }
                dgvQuestion.DataSource = null;
                dgvQuestion.DataSource = question;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }
    }
}
