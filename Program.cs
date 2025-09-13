using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyHocSinhLINQ
{
    class Student
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }

        public override string ToString()
        {
            return $"ID: {Id}. Name: {Name}. Age: {Age}";
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // Tạo danh sách học sinh
            List<Student> students = new List<Student>()
            {
                new Student { Id = 1, Name = "Tran Van Duy", Age = 16 },
                new Student { Id = 2, Name = "Nguyen Trong Nghia", Age = 18 },
                new Student { Id = 3, Name = "Dinh Quoc Cuong", Age = 20 },
                new Student { Id = 4, Name = "Ho Ngoc Hien", Age = 17 },
                new Student { Id = 5, Name = "Phan Huu Phai", Age = 19 }
            };

            // a. In danh sách toàn bộ học sinh
            Console.WriteLine("a. Danh sach toan bo hoc sinh:");
            students.ForEach(s => Console.WriteLine(s));

            // b. Học sinh có tuổi từ 15 đến 18
            Console.WriteLine("\nb. Hoc sinh co tuoi tu 15 đen 18:");
            var tuoi1518 = students.Where(s => s.Age >= 15 && s.Age <= 18);
            foreach (var s in tuoi1518) Console.WriteLine(s);

            // c. Học sinh có tên bắt đầu bằng chữ "A"
            Console.WriteLine("\nc. Hoc sinh co ten bat đau bang chu 'A':");
            var tenA = students.Where(s => s.Name.StartsWith("A"));
            foreach (var s in tenA) Console.WriteLine(s);

            // d. Tính tổng tuổi
            Console.WriteLine("\nd. Tong tuoi cac hoc sinh:");
            int tongTuoi = students.Sum(s => s.Age);
            Console.WriteLine("Tong tuoi = " + tongTuoi);

            // e. Học sinh có tuổi lớn nhất
            Console.WriteLine("\ne. Hoc sinh co tuoi lon nhat:");
            int maxAge = students.Max(s => s.Age);
            var hsLonNhat = students.Where(s => s.Age == maxAge);
            foreach (var s in hsLonNhat) Console.WriteLine(s);

            // f. Sắp xếp danh sách theo tuổi tăng dần
            Console.WriteLine("\nf. Danh sach sau khi sap xep theo tuoi tang dan:");
            var sapXep = students.OrderBy(s => s.Age);
            foreach (var s in sapXep) Console.WriteLine(s);

            Console.ReadKey();
        }
    }
}
