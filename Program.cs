using System;
using System.Collections.Generic;
using System.Linq;

namespace Lab01_02
{
    class Program
    {
        static void Main(string[] args)
        {
            List<Student> studentList = new List<Student>();

            bool exit = false;
            while (!exit)
            {
                ShowMenu();
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        AddStudent(studentList);
                        break;
                    case "2":
                        DisplayStudentList(studentList);
                        break;
                    case "3":
                        DisplayStudentsByFaculty(studentList, "CNTT");
                        break;
                    case "4":
                        DisplayStudentsWithHighAverageScore(studentList, 5f);
                        break;
                    case "5":
                        SortStudentsByAverageScore(studentList);
                        break;
                    case "6":
                        DisplayStudentsByFacultyAndScore(studentList, "CNTT", 5f);
                        break;
                    case "7":
                        DisplayStudentsWithHighestAverageScoreByFaculty(studentList, "CNTT");
                        break;
                    case "8":
                        DisplayClassificationCounts(studentList);
                        break;
                    case "0":
                        exit = true;
                        Console.WriteLine("Kết thúc chương trình.");
                        break;
                    default:
                        Console.WriteLine("Tùy chọn không hợp lệ. Vui lòng chọn lại.");
                        break;
                }

                Console.WriteLine();
            }
        }

        static void ShowMenu()
        {
            Console.WriteLine("=== MENU ===");
            Console.WriteLine("1 - Thêm sinh viên");
            Console.WriteLine("2 - Xuất danh sách sinh viên");
            Console.WriteLine("3 - Xuất thông tin SV thuộc khoa \"CNTT\"");
            Console.WriteLine("4 - Xuất SV có Điểm TB >= 5");
            Console.WriteLine("5 - Sắp xếp theo Điểm TB tăng dần và xuất");
            Console.WriteLine("6 - Xuất SV có Điểm TB >=5 và thuộc khoa \"CNTT\"");
            Console.WriteLine("7 - Xuất SV có Điểm TB cao nhất thuộc khoa \"CNTT\"");
            Console.WriteLine("8 - Thống kê số lượng theo xếp loại");
            Console.WriteLine("0 - Thoát");
            Console.Write("Chọn chức năng (0-8): ");
        }

        // Case 1
        static void AddStudent(List<Student> studentList)
        {
            Console.WriteLine("=== Nhập thông tin sinh viên ===");
            Student s = new Student();
            s.Input();
            studentList.Add(s);
            Console.WriteLine("Thêm sinh viên thành công!");
        }

        // Case 2 (general display) - overload to accept a list
        static void DisplayStudentList(List<Student> students)
        {
            Console.WriteLine("=== Danh sách chi tiết thông tin sinh viên ===");
            if (students == null || students.Count == 0)
            {
                Console.WriteLine("Danh sách rỗng.");
                return;
            }

            Console.WriteLine("--------------------------------------------------------------------------------");
            foreach (var st in students)
            {
                st.Show();
            }
            Console.WriteLine("--------------------------------------------------------------------------------");
            Console.WriteLine("Tổng số sinh viên: {0}", students.Count);
        }

        // Case 3
        static void DisplayStudentsByFaculty(List<Student> studentList, string faculty)
        {
            Console.WriteLine($"=== Danh sách sinh viên thuộc khoa {faculty} ===");
            var students = studentList
                .Where(s => !string.IsNullOrWhiteSpace(s.Faculty) &&
                            s.Faculty.Equals(faculty, StringComparison.OrdinalIgnoreCase))
                .ToList();

            DisplayStudentList(students);
        }

        // Case 4
        static void DisplayStudentsWithHighAverageScore(List<Student> studentList, float minDTB)
        {
            Console.WriteLine($"=== Danh sách sinh viên có điểm TB >= {minDTB} ===");
            var students = studentList.Where(s => s.AverageScore >= minDTB).ToList();
            DisplayStudentList(students);
        }

        // Case 5
        static void SortStudentsByAverageScore(List<Student> studentList)
        {
            Console.WriteLine("=== Danh sách SV sắp xếp theo điểm trung bình tăng dần ===");
            var sorted = studentList.OrderBy(s => s.AverageScore).ThenBy(s => s.FullName).ToList();
            DisplayStudentList(sorted);
        }

        // Case 6
        static void DisplayStudentsByFacultyAndScore(List<Student> studentList, string faculty, float minDTB)
        {
            Console.WriteLine($"=== Danh sách SV có điểm TB >= {minDTB} và thuộc khoa {faculty} ===");
            var students = studentList
                .Where(s => s.AverageScore >= minDTB &&
                            !string.IsNullOrWhiteSpace(s.Faculty) &&
                            s.Faculty.Equals(faculty, StringComparison.OrdinalIgnoreCase))
                .ToList();

            DisplayStudentList(students);
        }

        // Case 7
        static void DisplayStudentsWithHighestAverageScoreByFaculty(List<Student> studentList, string faculty)
        {
            Console.WriteLine($"=== Sinh viên có điểm TB cao nhất thuộc khoa {faculty} ===");
            var studentsOfFaculty = studentList
                .Where(s => !string.IsNullOrWhiteSpace(s.Faculty) &&
                            s.Faculty.Equals(faculty, StringComparison.OrdinalIgnoreCase))
                .ToList();

            if (!studentsOfFaculty.Any())
            {
                Console.WriteLine($"Không có sinh viên thuộc khoa {faculty} trong danh sách.");
                return;
            }

            float maxScore = studentsOfFaculty.Max(s => s.AverageScore);
            var topStudents = studentsOfFaculty.Where(s => Math.Abs(s.AverageScore - maxScore) < 0.0001f).ToList();

            Console.WriteLine("Điểm TB cao nhất: {0:0.00}", maxScore);
            DisplayStudentList(topStudents);
        }

        // Case 8: classification counts
        static void DisplayClassificationCounts(List<Student> studentList)
        {
            Console.WriteLine("=== Thống kê số lượng theo xếp loại ===");
            if (studentList == null || studentList.Count == 0)
            {
                Console.WriteLine("Danh sách rỗng.");
                return;
            }

            // classify each student
            var groups = studentList.GroupBy(s => Classify(s.AverageScore))
                                    .Select(g => new { Classification = g.Key, Count = g.Count() })
                                    .OrderBy(g => g.Classification) // alphabetical; you can reorder if want
                                    .ToList();

            foreach (var g in groups)
            {
                Console.WriteLine("{0,-10} : {1}", g.Classification, g.Count);
            }

            // Additionally show full breakdown if user wants
            Console.WriteLine();
            Console.Write("Bạn có muốn xem danh sách theo từng xếp loại không? (y/n): ");
            string ans = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(ans) && ans.Trim().ToLower() == "y")
            {
                var byClass = studentList.GroupBy(s => Classify(s.AverageScore));
                foreach (var group in byClass)
                {
                    Console.WriteLine($"\n=== Xếp loại: {group.Key} (Số lượng: {group.Count()}) ===");
                    DisplayStudentList(group.ToList());
                }
            }
        }

        // Helper: classification rules per assignment
        // Từ 9.0 đến 10.0: Xuất sắc
        // Từ 8.0 đến cận 9.0: Giỏi
        // Từ 7.0 đến cận 8.0: Khá
        // Từ 5.0 đến cận 7.0: Trung bình
        // Từ 4.0 đến cận 5.0: Yếu
        // Dưới 4.0: Kém
        static string Classify(float score)
        {
            if (score >= 9.0f && score <= 10.0f) return "Xuất sắc";
            if (score >= 8.0f && score < 9.0f) return "Giỏi";
            if (score >= 7.0f && score < 8.0f) return "Khá";
            if (score >= 5.0f && score < 7.0f) return "Trung bình";
            if (score >= 4.0f && score < 5.0f) return "Yếu";
            return "Kém";
        }
    }
}
