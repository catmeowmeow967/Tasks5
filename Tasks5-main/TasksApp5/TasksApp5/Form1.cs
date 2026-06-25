using System;
using System.Text;
using System.Windows.Forms;

namespace TasksApp5
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void buttonRun_Click(object sender, EventArgs e)
        {
            StringBuilder sb = new StringBuilder();

            // ЗАДАЧА 1
            Book book = new Book();
            book.title = "Мастер и Маргарита";
            book.author = "Михаил Булгаков";
            book.year = 1967;

            sb.AppendLine("Задача 1. Книга");
            sb.AppendLine(book.DisplayInfo());
            sb.AppendLine($"Название отдельно: {book.title}");
            sb.AppendLine($"Автор отдельно: {book.author}");
            sb.AppendLine($"Год отдельно: {book.year}");
            sb.AppendLine();

            // ЗАДАЧА 2
            BankAccount acc = new BankAccount();
            acc.accountNumber = "123456";

            sb.AppendLine("Задача 2. Банк");
            sb.AppendLine(acc.Deposit(500));
            sb.AppendLine(acc.Withdraw(200));
            sb.AppendLine(acc.Withdraw(400));
            sb.AppendLine();

            // ЗАДАЧА 3
            sb.AppendLine("Задача 3. Точки");

            Point p1 = new Point();
            p1.X = 10;
            p1.Y = 20;

            Point p2;
            p2.X = 5;
            p2.Y = 7;

            sb.AppendLine("p1: " + p1.PrintCoordinates());
            sb.AppendLine("p2: " + p2.PrintCoordinates());

            p1.Move(5, -3);
            sb.AppendLine("p1 после Move: " + p1.PrintCoordinates());

            textBoxOutput.Text = sb.ToString();
        }
    }
}