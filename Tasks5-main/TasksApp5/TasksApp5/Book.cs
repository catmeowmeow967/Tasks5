using System;

namespace TasksApp5
{
    public class Book
    {
        public string title = "Неизвестно";
        public string author;
        public int year;    

        public string DisplayInfo()
        {
            return $"Название: {title}, Автор: {author}, Год: {year}";
        }
    }
}