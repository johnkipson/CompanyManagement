using CompanyManagementBusinessLayer;
using CompanyManagementBusinessLayer.Entities;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace CMConsole
{
    internal class Program
    {
        private readonly BusinessLayer businessLayer;

        private Program(BusinessLayer businessLayer)
        {
            this.businessLayer = businessLayer;
        }

        private static void Main()
        {
            using (BusinessLayer businessLayer = new BusinessLayer())
            {
                new Program(businessLayer).Run();
            }
        }

        private void Run()
        {
            List<MenuOption> menu = BuildMenu();

            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("Company Management");
                for (int index = 0; index < menu.Count; index++)
                {
                    Console.WriteLine("{0,2}. {1}", index + 1, menu[index].Title);
                }
                Console.WriteLine(" 0. Exit");
                Console.Write("Choose an option: ");

                string input = Console.ReadLine();
                int choice;
                if (!int.TryParse(input, NumberStyles.Integer, CultureInfo.CurrentCulture, out choice)
                    || choice < 0
                    || choice > menu.Count)
                {
                    Console.WriteLine("Unknown option.");
                    continue;
                }

                if (choice == 0)
                {
                    return;
                }

                try
                {
                    menu[choice - 1].Execute();
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }
        }

        private List<MenuOption> BuildMenu()
        {
            return new List<MenuOption>
            {
                new MenuOption("List all projects", GetAllProjects),
                new MenuOption("List all technologies", GetAllTechnologies),
                new MenuOption("List all delayed projects", GetAllDelayedProjects),
                new MenuOption("Count employees on a project", GetEmployeeCountForProject),
                new MenuOption("List employees on a project", GetAllEmployeesForProject),
                new MenuOption("List active tasks of a project", GetAllActiveTasksForProject),
                new MenuOption("List projects of an employee", GetAllProjectsForEmployee),
                new MenuOption("Count projects of an employee", GetProjectCountForEmployee),
                new MenuOption("List active projects managed by an employee", GetAllActiveProjectsManagedByEmployee),
                new MenuOption("List tasks of an employee", GetAllTasksForEmployee),
                new MenuOption("List delayed tasks of an employee", GetAllDelayedTasksForEmployee),
                new MenuOption("List technologies of an employee", GetAllTechnologiesForEmployee),
                new MenuOption("List tasks of an employee for a technology", GetAllTechnologyTasksForEmployee),
                new MenuOption("List projects using a technology", GetAllTechnologyProjects),
                new MenuOption("Add a project", AddProject),
                new MenuOption("Add a technology", AddTechnology),
                new MenuOption("Add an employee", AddEmployee),
                new MenuOption("Assign an employee to a project", AssignEmployeeToProject),
                new MenuOption("Create a task in a project", CreateTaskInProject),
                new MenuOption("Assign a technology to a task", AssignTechnologyToTask),
                new MenuOption("Replace the technologies of a task", UpdateTechnologiesForTask),
                new MenuOption("Delete an employee", DeleteEmployeeFromSystem),
                new MenuOption("Delete a technology", DeleteTechnology),
                new MenuOption("Delete a task", DeleteTask),
                new MenuOption("Delete a project", DeleteProject)
            };
        }

        private void GetAllProjects()
        {
            PrintProjects(businessLayer.GetAllProjects());
        }

        private void GetAllTechnologies()
        {
            PrintTechnologies(businessLayer.GetAllTechnologies());
        }

        private void GetAllDelayedProjects()
        {
            PrintProjects(businessLayer.GetAllDelayedProjects());
        }

        private void GetEmployeeCountForProject()
        {
            int projectID = ReadInt("Project ID: ");
            Console.WriteLine("Employee count: {0}", businessLayer.GetEmployeeCountForProject(projectID));
        }

        private void GetAllEmployeesForProject()
        {
            int projectID = ReadInt("Project ID: ");
            foreach (BOEmployee employee in businessLayer.GetAllEmployeesForProjects(projectID))
            {
                Console.WriteLine("{0} {1} {2}", employee.EmployeeId, employee.FirstName, employee.LastName);
            }
        }

        private void GetAllActiveTasksForProject()
        {
            int projectID = ReadInt("Project ID: ");
            PrintTasks(businessLayer.GetAllActiveTasksForProject(projectID));
        }

        private void GetAllProjectsForEmployee()
        {
            int employeeID = ReadInt("Employee ID: ");
            PrintProjects(businessLayer.GetAllProjectsForEmployees(employeeID));
        }

        private void GetProjectCountForEmployee()
        {
            int employeeID = ReadInt("Employee ID: ");
            Console.WriteLine("Project count: {0}", businessLayer.GetProjectCountForEmployee(employeeID));
        }

        private void GetAllActiveProjectsManagedByEmployee()
        {
            int employeeID = ReadInt("Employee ID: ");
            PrintProjects(businessLayer.GetAllActiveProjectsManagedByEmployee(employeeID));
        }

        private void GetAllTasksForEmployee()
        {
            int employeeID = ReadInt("Employee ID: ");
            PrintTasks(businessLayer.GetAllTasksForEmployee(employeeID));
        }

        private void GetAllDelayedTasksForEmployee()
        {
            int employeeID = ReadInt("Employee ID: ");
            PrintTasks(businessLayer.GetAllDelayedTasksForEmployee(employeeID));
        }

        private void GetAllTechnologiesForEmployee()
        {
            int employeeID = ReadInt("Employee ID: ");
            PrintTechnologies(businessLayer.GetAllTechnologiesForEmployee(employeeID));
        }

        private void GetAllTechnologyTasksForEmployee()
        {
            int technologyID = ReadInt("Technology ID: ");
            int employeeID = ReadInt("Employee ID: ");
            PrintTasks(businessLayer.GetAllTechnologyTasksForEmployee(technologyID, employeeID));
        }

        private void GetAllTechnologyProjects()
        {
            int technologyID = ReadInt("Technology ID: ");
            PrintProjects(businessLayer.GetAllTechnologyProjects(technologyID));
        }

        private void AddProject()
        {
            BOProject boProject = new BOProject
            {
                ProjectName = ReadText("Project name: "),
                ClientId = ReadInt("Client ID: "),
                DepartmentId = ReadInt("Department ID: "),
                StatusId = ReadInt("Status ID (1=NotStarted, 2=Active, 3=Completed, 4=Delayed): "),
                StartDate = DateTime.Now
            };

            businessLayer.AddProject(boProject);
            Console.WriteLine("Project added.");
        }

        private void AddTechnology()
        {
            BOTechnology boTechnology = new BOTechnology
            {
                TechnologyName = ReadText("Technology name: ")
            };

            businessLayer.AddTechnology(boTechnology);
            Console.WriteLine("Technology added.");
        }

        private void AddEmployee()
        {
            BOEmployee boEmployee = new BOEmployee
            {
                FirstName = ReadText("First name: "),
                LastName = ReadText("Last name: "),
                DepartmentId = ReadInt("Department ID: "),
                DesignationId = ReadInt("Designation ID (1=DepartmentHead, 2=Manager, 3=Engineer): "),
                AddressId = ReadInt("Address ID: "),
                JoinDate = DateTime.Now
            };

            businessLayer.AddEmployee(boEmployee);
            Console.WriteLine("Employee added.");
        }

        private void AssignEmployeeToProject()
        {
            int employeeID = ReadInt("Employee ID: ");
            int projectID = ReadInt("Project ID: ");
            businessLayer.AssignEmployeeToProject(employeeID, projectID);
            Console.WriteLine("Employee assigned to project.");
        }

        private void CreateTaskInProject()
        {
            BOTask boTask = new BOTask
            {
                TaskTittle = ReadText("Task title: "),
                StatusId = ReadInt("Status ID (1=NotStarted, 2=Active, 3=Completed, 4=Delayed): ")
            };
            int projectID = ReadInt("Project ID: ");

            businessLayer.CreateTaskInProject(boTask, projectID);
            Console.WriteLine("Task created.");
        }

        private void AssignTechnologyToTask()
        {
            int technologyID = ReadInt("Technology ID: ");
            int taskID = ReadInt("Task ID: ");
            businessLayer.AssignTechnologyToTask(technologyID, taskID);
            Console.WriteLine("Technology assigned to task.");
        }

        private void UpdateTechnologiesForTask()
        {
            int taskID = ReadInt("Task ID: ");
            List<int> technologyIDs = ReadIntList("Technology IDs (comma separated): ");
            businessLayer.UpdateTechnologiesForTask(technologyIDs, taskID);
            Console.WriteLine("Technologies updated.");
        }

        private void DeleteEmployeeFromSystem()
        {
            businessLayer.DeleteEmployeeFromSystem(ReadInt("Employee ID: "));
            Console.WriteLine("Employee deleted.");
        }

        private void DeleteTechnology()
        {
            businessLayer.DeleteTechnology(ReadInt("Technology ID: "));
            Console.WriteLine("Technology deleted.");
        }

        private void DeleteTask()
        {
            businessLayer.DeleteTask(ReadInt("Task ID: "));
            Console.WriteLine("Task deleted.");
        }

        private void DeleteProject()
        {
            businessLayer.DeleteProject(ReadInt("Project ID: "));
            Console.WriteLine("Project deleted.");
        }

        private static void PrintProjects(List<BOProject> projects)
        {
            foreach (BOProject project in projects)
            {
                Console.WriteLine("{0} {1}", project.ProjectId, project.ProjectName);
            }
        }

        private static void PrintTasks(List<BOTask> tasks)
        {
            foreach (BOTask task in tasks)
            {
                Console.WriteLine("{0} {1}", task.TaskId, task.TaskTittle);
            }
        }

        private static void PrintTechnologies(List<BOTechnology> technologies)
        {
            foreach (BOTechnology technology in technologies)
            {
                Console.WriteLine("{0} {1}", technology.TechnologyId, technology.TechnologyName);
            }
        }

        private static string ReadText(string prompt)
        {
            Console.Write(prompt);
            return Console.ReadLine();
        }

        private static int ReadInt(string prompt)
        {
            while (true)
            {
                int value;
                if (int.TryParse(ReadText(prompt), NumberStyles.Integer, CultureInfo.CurrentCulture, out value))
                {
                    return value;
                }

                Console.WriteLine("Please enter a whole number.");
            }
        }

        private static List<int> ReadIntList(string prompt)
        {
            while (true)
            {
                string[] parts = (ReadText(prompt) ?? string.Empty)
                    .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);

                List<int> values = new List<int>();
                bool isValid = parts.Length > 0;

                foreach (string part in parts.Select(part => part.Trim()))
                {
                    int value;
                    if (!int.TryParse(part, NumberStyles.Integer, CultureInfo.CurrentCulture, out value))
                    {
                        isValid = false;
                        break;
                    }

                    values.Add(value);
                }

                if (isValid)
                {
                    return values;
                }

                Console.WriteLine("Please enter a comma separated list of whole numbers.");
            }
        }

        private sealed class MenuOption
        {
            public MenuOption(string title, Action execute)
            {
                Title = title;
                Execute = execute;
            }

            public string Title { get; private set; }

            public Action Execute { get; private set; }
        }
    }
}
