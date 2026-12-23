using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1.Exercises
{
    internal class Exercise_4
    {
        Dictionary<string, HashSet<string>> courses =
          new Dictionary<string, HashSet<string>>()
      {
            { "C#", new HashSet<string>() { "Rahul", "Priya", "Amit" } },
            { "Angular", new HashSet<string>() { "Priya", "Sneha", "Rahul" } },
            { "SQL", new HashSet<string>() { "Amit", "Kiran", "Sneha" } }
      };

        // 1 and 2. Register participant and prevent duplicates
        public void RegisterParticipant(string course, string name)
        {
            if (courses.ContainsKey(course))
            {
                bool added = courses[course].Add(name);

                if (added)
                {
                    Console.WriteLine("Participant registered successfully");
                }
                else
                {
                    Console.WriteLine("Participant already registered");
                }
            }
            else
            {
                Console.WriteLine("Course not found");
            }
        }

        // 3. Remove participant from a course
        public void RemoveParticipant(string course, string name)
        {
            if (courses.ContainsKey(course))
            {
                bool removed = courses[course].Remove(name);

                if (removed)
                {
                    Console.WriteLine("Participant removed successfully");
                }
                else
                {
                    Console.WriteLine("Participant not found in this course");
                }
            }
            else
            {
                Console.WriteLine("Course not found");
            }
        }

        // 4. Display all unique participants
        public void DisplayUniqueParticipants()
        {
            HashSet<string> participants = new HashSet<string>();

            foreach (var course in courses)
            {
                foreach (string name in course.Value)
                {
                    participants.Add(name);
                }
            }

            Console.WriteLine("All Unique Participants:");

            foreach (string name in participants)
            {
                Console.WriteLine(name);
            }
        }

        // 5. Participants attending both C# and Angular
        public void CommonParticipants()
        {
            Console.WriteLine("Participants attending both C# and Angular:");

            foreach (string name in courses["C#"])
            {
                if (courses["Angular"].Contains(name))
                {
                    Console.WriteLine(name);
                }
            }
        }

        // 6. Participants attending all three courses
        public void AllCoursesParticipants()
        {
            Console.WriteLine("Participants attending all three courses:");

            foreach (string name in courses["C#"])
            {
                if (courses["Angular"].Contains(name) &&
                    courses["SQL"].Contains(name))
                {
                    Console.WriteLine(name);
                }
            }
        }

        // 7. Display course-wise participant count
        public void DisplayCourseCount()
        {
            foreach (var course in courses)
            {
                Console.WriteLine(course.Key + ": " + course.Value.Count);
            }
        }

        // 8. Calculate total unique participants
        public void TotalUniqueParticipants()
        {
            HashSet<string> participants = new HashSet<string>();

            foreach (var course in courses)
            {
                foreach (string name in course.Value)
                {
                    participants.Add(name);
                }
            }

            Console.WriteLine("Total Unique Participants: " + participants.Count);
        }
    }
}
