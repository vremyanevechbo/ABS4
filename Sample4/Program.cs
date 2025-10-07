using System;
using System.Collections.Generic;
namespace LibraryManagement
{
    public interface ILibraryItem
    {
        bool CanBorrow();
        void Checkout(string borrowerName);
    }
        public class Novel : ILibraryItem
    {
        private string title;
        private string writer;
        private bool isAvailable;
        public Novel(string title, string writer)
        {
            this.title = title;
            this.writer = writer;
            this.isAvailable = true;
        }
        public bool CanBorrow()
        {
            return isAvailable;
        }
        public void Checkout(string borrowerName)
        {
            if (isAvailable)
            {
                isAvailable = false;
                Console.WriteLine($"Роман \"{title}\" автора {writer} выдан читателю {borrowerName}");
            }
            else
            {
                Console.WriteLine($"Роман \"{title}\" уже выдана");
            }
        }
    }
    public class ResearchBook : ILibraryItem
    {
        private string title;
        private string subjectArea;
        private bool isAvailable;
        public ResearchBook(string title, string subjectArea)
        {
            this.title = title;
            this.subjectArea = subjectArea;
            this.isAvailable = true;
        }
        public bool CanBorrow()
        {
            return isAvailable;
        }
        public void Checkout(string borrowerName)
        {
            if (isAvailable)
            {
                isAvailable = false;
                Console.WriteLine($"Научная книга \"{title}\" (область: {subjectArea}) выдана читателю {borrowerName}");
            }
            else
            {
                Console.WriteLine($"Научная книга \"{title}\" уже выдана");
            }
        }
    }
    public class CourseMaterial : ILibraryItem
    {
        private string title;
        private string courseName;
        private bool isAvailable;
        public CourseMaterial(string title, string courseName)
        {
            this.title = title;
            this.courseName = courseName;
            this.isAvailable = true;
        }
        public bool CanBorrow()
        {
            return isAvailable;
        }
        public void Checkout(string borrowerName)
        {
            if (isAvailable)
            {
                isAvailable = false;
                Console.WriteLine($"Учебное пособие \"{title}\" (курс: {courseName}) выдано читателю {borrowerName}");
            }
            else
            {
                Console.WriteLine($"Учебное пособие \"{title}\" уже выдано");
            }
        }
    }
    class Program
    {
        static void Main()
        {
            List<ILibraryItem> libraryItems = new List<ILibraryItem>
            {
                new Novel("1984", "Джордж Оруэлл"),
                new ResearchBook("Теория относительности", "Физика"),
                new CourseMaterial("Введение в искусственный интеллект", "Компьютерные науки"),
                new Novel("Убить пересмешника", "Харпер Ли")
            };
            // Выводим информацию о наличии книг
            Console.WriteLine("Библиотека:");
            Console.WriteLine("===========");
            for (int i = 0; i < libraryItems.Count; i++)
            {
                string status = libraryItems[i].CanBorrow() ? "Доступна" : "Выдана";
                Console.WriteLine($"{i + 1}. {libraryItems[i].GetType().Name}: {status}");
            }
            // Процесс выдачи книг
            Console.WriteLine("\nВыдача книги:");
            Console.WriteLine("==============");
            Console.Write("Введите имя читателя: ");
            string borrowerName = Console.ReadLine();
            Console.WriteLine("Выберите номер книги для выдачи:");
            int selectedBookIndex = int.Parse(Console.ReadLine()) - 1;
            if (selectedBookIndex >= 0 && selectedBookIndex < libraryItems.Count)
            {
                libraryItems[selectedBookIndex].Checkout(borrowerName);
            }
            else
            {
                Console.WriteLine("Некорректный номер книги.");
            }
            // Обновленная информация о книгах
            Console.WriteLine("\nОбновленная информация о книгах:");
            Console.WriteLine("=================================");
            for (int i = 0; i < libraryItems.Count; i++)
            {
                string status = libraryItems[i].CanBorrow() ? "Доступна" : "Выдана";
                Console.WriteLine($"{i + 1}. {libraryItems[i].GetType().Name}: {status}");
            }
            // Статистика библиотеки
            Console.WriteLine("\nСтатистика:");
            Console.WriteLine("===========");
            int availableCount = 0;
            foreach (ILibraryItem item in libraryItems)
            {
                if (item.CanBorrow())
                    availableCount++;
            }
            Console.WriteLine($"Доступно книг: {availableCount} из {libraryItems.Count}");
        }
    }
}