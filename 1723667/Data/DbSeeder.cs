using _1723667.Models;
using _1723667.Models;
using System.Collections.Generic;
using System.Linq;

namespace  _1723667.Data;

public static class DbSeeder
{
    public static void Seed(AppDbContext context)
    {
        // If there's already data, don't seed it again
        if (context.Students.Any()) return;

        // 1. Seed Majors (تم تغيير المسميات والأوصاف عشوائياً)
        var softwareEng = new Major { Name = "Software Systems", Description = "Advanced systems analysis, architecture, and cloud development paths" };
        var cyberNet = new Major { Name = "Cyber Networks", Description = "Network protocols, security frameworks, and defensive programming" };
        var dataSci = new Major { Name = "Data Science", Description = "Statistical learning, big data analysis, and predictive models" };
        var techHist = new Major { Name = "Information Culture", Description = "Evolution of technology and digital human societies" };
        var bioInfo = new Major { Name = "Bioinformatics", Description = "Algorithmic processing of genetic structures and medical data" };

        context.Majors.AddRange(softwareEng, cyberNet, dataSci, techHist, bioInfo);
        context.SaveChanges();

        // 2. Seed IT Department Sample Courses (تم تعديل العناوين، الساعات، والأنواع)
        var introProg = new Course { Title = "Programming Fundamentals", Description = "Core concepts of structured and object-oriented syntax.", Credits = 3, Type = "Fundamental" };
        var dataStruct = new Course { Title = "Advanced Structures", Description = "In-depth look into complexity analysis, graphs, and trees.", Credits = 3, Type = "Core" };
        var aiFund = new Course { Title = "Applied Intelligence Systems", Description = "Practical training on search algorithms and neural networks.", Credits = 4, Type = "Core" };
        var calculus = new Course { Title = "Applied Calculus", Description = "Differential and integral calculus with computational models.", Credits = 3, Type = "Elective" };

        context.Courses.AddRange(introProg, dataStruct, aiFund, calculus);
        context.SaveChanges();

        // 3. Seed Layer 1 Students (تم تغيير الأسماء وتوزيعها على التخصصات الجديدة)
        var khaled = new Student { Name = "Khaled Al-Mansouri", MajorId = softwareEng.MajorId };
        var sami = new Student { Name = "Sami Al-Zoubi", MajorId = cyberNet.MajorId };
        var sarah = new Student { Name = "Sarah Al-Fitouri", MajorId = dataSci.MajorId };
        var nour = new Student { Name = "Nour Al-Tajouri", MajorId = techHist.MajorId };

        context.Students.AddRange(khaled, sami, sarah, nour);
        context.SaveChanges();

        // 4. Seed Layer 2 Students (تغيير الأسماء وتغيير المشرفين "Mentors" لتمويه الهيكل تماماً)
        var hassan = new Student { Name = "Hassan Al-Werfelli", MajorId = softwareEng.MajorId, MentorId = khaled.StudentId };
        var marwa = new Student { Name = "Marwa Al-Ghadamsi", MajorId = bioInfo.MajorId, MentorId = khaled.StudentId };
        var youssef = new Student { Name = "Youssef Al-Tarhouni", MajorId = dataSci.MajorId, MentorId = sami.StudentId };
        var hanaa = new Student { Name = "Hanaa Al-Badri", MajorId = techHist.MajorId, MentorId = sami.StudentId };
        var tarek = new Student { Name = "Tarek Al-Maghribi", MajorId = cyberNet.MajorId, MentorId = sarah.StudentId };
        var arwa = new Student { Name = "Arwa Al-Darsi", MajorId = softwareEng.MajorId, MentorId = sarah.StudentId };

        context.Students.AddRange(hassan, marwa, youssef, hanaa, tarek, arwa);
        context.SaveChanges();

      
context.StudentDetails.AddRange(
new StudentDetails { StudentId = khaled.StudentId, PhoneNumber = "+218915551234", Address = "Tripoli, Al-Siyahiya" },
new StudentDetails { StudentId = sami.StudentId, PhoneNumber = "+218924445678", Address = "Benghazi, Al-Sabri" },
new StudentDetails { StudentId = sarah.StudentId, PhoneNumber = "+218917779876", Address = "Misrata, Al-Ghirat" },
new StudentDetails { StudentId = nour.StudentId, PhoneNumber = "+218923331122", Address = "Tripoli, Ben Ashour" },
new StudentDetails { StudentId = hassan.StudentId, PhoneNumber = "+218916663344", Address = "Khoms, Coast Road" },
new StudentDetails { StudentId = marwa.StudentId, PhoneNumber = "+218928885566", Address = "Tripoli, Ain Zara" },
new StudentDetails { StudentId = youssef.StudentId, PhoneNumber = "+218912227788", Address = "Benghazi, Venicia" },
new StudentDetails { StudentId = hanaa.StudentId, PhoneNumber = "+218929990011", Address = "Zliten, Center" },
new StudentDetails { StudentId = tarek.StudentId, PhoneNumber = "+218914442233", Address = "Al-Bayda, Al-Khadra" },
new StudentDetails { StudentId = arwa.StudentId, PhoneNumber = "+218921115566", Address = "Tobruk, Al-Manara" }
);
        context.SaveChanges();

        // 6. Seed Course Enrolments (تغيير كامل في توزيع تسجيل المواد)
        khaled.Courses = new List<Course>();
        khaled.Courses.Add(introProg);
        khaled.Courses.Add(aiFund);

        hassan.Courses = new List<Course>();
        hassan.Courses.Add(introProg);
        hassan.Courses.Add(dataStruct);
        hassan.Courses.Add(aiFund);

        context.SaveChanges();
    }
}