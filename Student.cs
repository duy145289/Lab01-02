using System;

namespace Lab01_02
{
    class Student
    {
        // Fields
        private string studentID;
        private string fullName;
        private float averageScore;
        private string faculty;

        // Properties
        public string StudentID { get => studentID; set => studentID = value; }
        public string FullName { get => fullName; set => fullName = value; }
        public float AverageScore { get => averageScore; set => averageScore = value; }
        public string Faculty { get => faculty; set => faculty = value; }

        // Constructors
        public Student() { }

        public Student(string studentID, string fullName, float averageScore, string faculty)
        {
            this.studentID = studentID;
            this.fullName = fullName;
            this.averageScore = averageScore;
            this.faculty = faculty;
        }

        // Input method (interactive)
        public void Input()
        {
            Console.Write("Nhập MSSV: ");
            StudentID = Console.ReadLine()?.Trim() ?? "";

            Console.Write("Nhập Họ tên Sinh viên: ");
            FullName = Console.ReadLine()?.Trim() ?? "";

            AverageScore = ReadFloatFromConsole("Nhập Điểm TB: ");

            Console.Write("Nhập Khoa: ");
            Faculty = Console.ReadLine()?.Trim() ?? "";
        }

        // Show method
        public void Show()
        {
            Console.WriteLine("MSSV: {0,-10} | Họ Tên: {1,-25} | Khoa: {2,-10} | Điểm TB: {3,4:0.00}",
                this.StudentID, this.FullName, this.Faculty, this.AverageScore);
        }

        // Helper to read float robustly
        private static float ReadFloatFromConsole(string prompt)
        {
            float value;
            while (true)
            {
                Console.Write(prompt);
                string line = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(line))
                {
                    Console.WriteLine("Giá trị không hợp lệ. Vui lòng nhập lại.");
                    continue;
                }

                // Try parse with invariant and current culture
                if (float.TryParse(line.Trim(), System.Globalization.NumberStyles.Float,
                    System.Globalization.CultureInfo.InvariantCulture, out value) ||
                    float.TryParse(line.Trim(), System.Globalization.NumberStyles.Float,
                    System.Globalization.CultureInfo.CurrentCulture, out value))
                {
                    return value;
                }

                Console.WriteLine("Không thể chuyển thành số thực. Vui lòng nhập lại (ví dụ: 7.5 hoặc 7,5).");
            }
        }
    }
}
