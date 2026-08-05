using System;
using System.Collections.Generic;
using System.Linq;

namespace CompanyManagementDataLayer
{
    public class DataLayer : IDisposable
    {
        private readonly CMDataClassesDataContext dataContext = new CMDataClassesDataContext();
        private bool isDisposed;

        public List<Project> GetAllProjects()
        {
            return (from project in dataContext.Projects
                    select project).ToList();
        }

        public List<TechnologyMaster> GetAllTechnologies()
        {
            return (from technology in dataContext.TechnologyMasters
                    select technology).ToList();
        }

        public int GetEmployeeCountForProject(int projectID)
        {
            return (from empProject in dataContext.EmployeeProjects
                    where empProject.ProjectId == projectID
                    select empProject).Count();
        }

        public List<Employee> GetAllEmployeesForProjects(int projectID)
        {
            return (from empProject in dataContext.EmployeeProjects
                    where empProject.ProjectId == projectID
                    select empProject.Employee).ToList();
        }

        public List<Project> GetAllDelayedProjects(int delayedStatus)
        {
            return (from project in dataContext.Projects
                    where project.StatusId == delayedStatus
                    select project).ToList();
        }

        public List<Project> GetAllProjectsForEmployees(int employeeID)
        {
            return (from empProject in dataContext.EmployeeProjects
                    where empProject.EmployeeId == employeeID
                    select empProject.Project).ToList();
        }

        public List<Task> GetAllTasksForEmployee(int employeeID)
        {
            return (from empTask in dataContext.EmployeeTasks
                    where empTask.EmployeeId == employeeID
                    select empTask.Task).ToList();
        }

        public List<Task> GetAllTechnologyTasksForEmployee(int technologyID, int employeeID)
        {
            return (from taskTechnology in dataContext.TaskTechnologies
                    where taskTechnology.TechnologyId == technologyID
                          && dataContext.EmployeeTasks.Any(empTask => empTask.EmployeeId == employeeID
                                                                      && empTask.TaskId == taskTechnology.TaskId)
                    select taskTechnology.Task).ToList();
        }

        public List<Project> GetAllTechnologyProjects(int technologyID)
        {
            return (from projectTechnology in dataContext.ProjectTechnologies
                    where projectTechnology.TechnologyId == technologyID
                    select projectTechnology.Project).ToList();
        }

        public List<Task> GetAllTasksForProject(int projectID, int status)
        {
            return (from projectTask in dataContext.ProjectTasks
                    where projectTask.ProjectId == projectID && projectTask.Task.StatusId == status
                    select projectTask.Task).ToList();
        }

        public List<TechnologyMaster> GetAllTechnologiesForEmployee(int employeeID)
        {
            return (from taskTechnology in dataContext.TaskTechnologies
                    where dataContext.EmployeeTasks.Any(empTask => empTask.EmployeeId == employeeID
                                                                   && empTask.TaskId == taskTechnology.TaskId)
                    select taskTechnology.TechnologyMaster).ToList();
        }

        public int GetProjectCountForEmployee(int employeeID)
        {
            return (from empProject in dataContext.EmployeeProjects
                    where empProject.EmployeeId == employeeID
                    select empProject).Count();
        }

        public List<Project> GetAllProjectsOfEmployee(int employeeID, int status, int designationID)
        {
            return (from empProject in dataContext.EmployeeProjects
                    where empProject.EmployeeId == employeeID
                          && empProject.Employee.DesignationId == designationID
                          && empProject.Project.StatusId == status
                    select empProject.Project).ToList();
        }

        public List<Task> GetAllDelayedTasksForEmployee(int employeeID, int delayedStatus)
        {
            return (from empTask in dataContext.EmployeeTasks
                    where empTask.EmployeeId == employeeID && empTask.Task.StatusId == delayedStatus
                    select empTask.Task).ToList();
        }

        public void AddProject(Project project)
        {
            if (project == null)
            {
                throw new ArgumentNullException("project");
            }

            EnsureAllFieldsPresent(DataLayerHelper.CheckCompulsoryProjectColumn(project));

            dataContext.Projects.InsertOnSubmit(project);
            dataContext.SubmitChanges();
        }

        public void AddTechnology(TechnologyMaster technology)
        {
            if (technology == null)
            {
                throw new ArgumentNullException("technology");
            }

            EnsureAllFieldsPresent(DataLayerHelper.CheckCompulsoryTechnologyColumn(technology));

            dataContext.TechnologyMasters.InsertOnSubmit(technology);
            dataContext.SubmitChanges();
        }

        public void AddEmployee(Employee employee)
        {
            if (employee == null)
            {
                throw new ArgumentNullException("employee");
            }

            EnsureAllFieldsPresent(DataLayerHelper.CheckCompulsoryEmployeeColumn(employee));

            dataContext.Employees.InsertOnSubmit(employee);
            dataContext.SubmitChanges();
        }

        public void AssignEmployeeToProject(int employeeID, int projectID)
        {
            EnsureAllFieldsPresent(DataLayerHelper.CheckCompulsoryEmployeeProjectColumn(employeeID, projectID));

            if (!IsEmployeeExist(employeeID))
            {
                throw new DataValidationException(CMResources.EmployeeIDNotExist);
            }

            if (!IsProjectExist(projectID))
            {
                throw new DataValidationException(CMResources.ProjectIDNotExist);
            }

            if (IsEmployeeProjectExist(projectID, employeeID))
            {
                throw new DataValidationException(CMResources.EmployeeAlreadyExistProject);
            }

            EmployeeProject employeeProject = new EmployeeProject
            {
                EmployeeId = employeeID,
                ProjectId = projectID
            };

            dataContext.EmployeeProjects.InsertOnSubmit(employeeProject);
            dataContext.SubmitChanges();
        }

        public void CreateTaskInProject(Task task, int projectID)
        {
            if (task == null)
            {
                throw new ArgumentNullException("task");
            }

            EnsureAllFieldsPresent(DataLayerHelper.CheckCompulsoryProjectTaskColumn(task));

            if (!IsProjectExist(projectID))
            {
                throw new DataValidationException(CMResources.ProjectIDNotExist);
            }

            dataContext.Tasks.InsertOnSubmit(task);
            dataContext.SubmitChanges();

            ProjectTask projectTask = new ProjectTask
            {
                TaskId = task.TaskId,
                ProjectId = projectID
            };

            dataContext.ProjectTasks.InsertOnSubmit(projectTask);
            dataContext.SubmitChanges();
        }

        public void AssignTechnologyToTask(int technologyID, int taskID)
        {
            EnsureAllFieldsPresent(DataLayerHelper.CheckCompulsoryTechnologyTaskColumn(technologyID, taskID));

            if (!IsTechnologyExist(technologyID))
            {
                throw new DataValidationException(CMResources.TechnologyIDNotExist);
            }

            if (!IsTaskExist(taskID))
            {
                throw new DataValidationException(CMResources.TaskIDNotExist);
            }

            if (IsTechnologyTaskExist(technologyID, taskID))
            {
                throw new DataValidationException(CMResources.TechnologyAlreadyExistTask);
            }

            TaskTechnology taskTechnology = new TaskTechnology
            {
                TaskId = taskID,
                TechnologyId = technologyID
            };

            dataContext.TaskTechnologies.InsertOnSubmit(taskTechnology);
            dataContext.SubmitChanges();
        }

        public void UpdateTechnologiesForTask(List<int> technologyIDs, int taskID)
        {
            if (technologyIDs == null)
            {
                throw new ArgumentNullException("technologyIDs");
            }

            EnsureAllFieldsPresent(DataLayerHelper.CheckCompulsoryTechnologyTaskUpdateColumn(technologyIDs, taskID));

            if (!IsTaskExist(taskID))
            {
                throw new DataValidationException(CMResources.TaskIDNotExist);
            }

            foreach (int technologyID in technologyIDs)
            {
                if (!IsTechnologyExist(technologyID))
                {
                    throw new DataValidationException(CMResources.TechnologyIDNotExist);
                }
            }

            List<TaskTechnology> existingTaskTechnologies = (from taskTechnology in dataContext.TaskTechnologies
                                                             where taskTechnology.TaskId == taskID
                                                             select taskTechnology).ToList();

            dataContext.TaskTechnologies.DeleteAllOnSubmit(existingTaskTechnologies);

            foreach (int technologyID in technologyIDs.Distinct())
            {
                dataContext.TaskTechnologies.InsertOnSubmit(new TaskTechnology
                {
                    TaskId = taskID,
                    TechnologyId = technologyID
                });
            }

            dataContext.SubmitChanges();
        }

        public void DeleteEmployeeFromSystem(int employeeID)
        {
            List<EmployeeProject> employeeProjects = (from employeeProject in dataContext.EmployeeProjects
                                                      where employeeProject.EmployeeId == employeeID
                                                      select employeeProject).ToList();
            dataContext.EmployeeProjects.DeleteAllOnSubmit(employeeProjects);

            List<EmployeeTask> employeeTasks = (from employeeTask in dataContext.EmployeeTasks
                                                where employeeTask.EmployeeId == employeeID
                                                select employeeTask).ToList();
            dataContext.EmployeeTasks.DeleteAllOnSubmit(employeeTasks);

            Employee employee = (from employer in dataContext.Employees
                                 where employer.EmployeeId == employeeID
                                 select employer).FirstOrDefault();
            if (employee != null)
            {
                dataContext.Employees.DeleteOnSubmit(employee);
            }

            dataContext.SubmitChanges();
        }

        public void DeleteTechnology(int technologyID)
        {
            List<ProjectTechnology> projectTechnologies = (from projectTech in dataContext.ProjectTechnologies
                                                           where projectTech.TechnologyId == technologyID
                                                           select projectTech).ToList();
            dataContext.ProjectTechnologies.DeleteAllOnSubmit(projectTechnologies);

            List<TaskTechnology> taskTechnologies = (from taskTech in dataContext.TaskTechnologies
                                                     where taskTech.TechnologyId == technologyID
                                                     select taskTech).ToList();
            dataContext.TaskTechnologies.DeleteAllOnSubmit(taskTechnologies);

            TechnologyMaster technology = (from tech in dataContext.TechnologyMasters
                                           where tech.TechnologyId == technologyID
                                           select tech).FirstOrDefault();
            if (technology != null)
            {
                dataContext.TechnologyMasters.DeleteOnSubmit(technology);
            }

            dataContext.SubmitChanges();
        }

        public void DeleteTask(int taskID)
        {
            List<EmployeeTask> employeeTasks = (from employeeTask in dataContext.EmployeeTasks
                                                where employeeTask.TaskId == taskID
                                                select employeeTask).ToList();
            dataContext.EmployeeTasks.DeleteAllOnSubmit(employeeTasks);

            List<ProjectTask> projectTasks = (from projectTask in dataContext.ProjectTasks
                                              where projectTask.TaskId == taskID
                                              select projectTask).ToList();
            dataContext.ProjectTasks.DeleteAllOnSubmit(projectTasks);

            List<TaskTechnology> taskTechnologies = (from taskTechnology in dataContext.TaskTechnologies
                                                     where taskTechnology.TaskId == taskID
                                                     select taskTechnology).ToList();
            dataContext.TaskTechnologies.DeleteAllOnSubmit(taskTechnologies);

            Task task = (from tsk in dataContext.Tasks
                         where tsk.TaskId == taskID
                         select tsk).FirstOrDefault();
            if (task != null)
            {
                dataContext.Tasks.DeleteOnSubmit(task);
            }

            dataContext.SubmitChanges();
        }

        public void DeleteProject(int projectID)
        {
            List<EmployeeProject> employeeProjects = (from employeeProject in dataContext.EmployeeProjects
                                                      where employeeProject.ProjectId == projectID
                                                      select employeeProject).ToList();
            dataContext.EmployeeProjects.DeleteAllOnSubmit(employeeProjects);

            List<ProjectTask> projectTasks = (from projectTask in dataContext.ProjectTasks
                                              where projectTask.ProjectId == projectID
                                              select projectTask).ToList();
            dataContext.ProjectTasks.DeleteAllOnSubmit(projectTasks);

            List<ProjectTechnology> projectTechnologies = (from projectTechnology in dataContext.ProjectTechnologies
                                                           where projectTechnology.ProjectId == projectID
                                                           select projectTechnology).ToList();
            dataContext.ProjectTechnologies.DeleteAllOnSubmit(projectTechnologies);

            Project project = (from pro in dataContext.Projects
                               where pro.ProjectId == projectID
                               select pro).FirstOrDefault();
            if (project != null)
            {
                dataContext.Projects.DeleteOnSubmit(project);
            }

            dataContext.SubmitChanges();
        }

        public int GetProjectCountForTechnology(int technologyID)
        {
            return (from proTech in dataContext.ProjectTechnologies
                    where proTech.TechnologyId == technologyID
                    select proTech).Count();
        }

        public int GetTaskStatus(int taskID)
        {
            return (from task in dataContext.Tasks
                    where task.TaskId == taskID
                    select task.StatusId).FirstOrDefault();
        }

        public bool IsTechnologyExistInTasksProject(int technologyID, int taskID)
        {
            List<int> projectIds = (from proTask in dataContext.ProjectTasks
                                    where proTask.TaskId == taskID
                                    select proTask.ProjectId).ToList();

            if (projectIds.Count == 0)
            {
                return false;
            }

            foreach (int projectId in projectIds)
            {
                bool isTechnologyExist = (from proTechnology in dataContext.ProjectTechnologies
                                          where proTechnology.TechnologyId == technologyID
                                                && proTechnology.ProjectId == projectId
                                          select proTechnology).Any();
                if (!isTechnologyExist)
                {
                    return false;
                }
            }

            return true;
        }

        public int GetTechnologyCountForTask(int taskID)
        {
            return (from taskTechnology in dataContext.TaskTechnologies
                    where taskTechnology.TaskId == taskID
                    select taskTechnology).Count();
        }

        public int GetDesignationIDForEmployee(int employeeID)
        {
            return (from employee in dataContext.Employees
                    where employee.EmployeeId == employeeID
                    select employee.DesignationId).FirstOrDefault();
        }

        public int GetProjectStatus(int projectID)
        {
            return (from project in dataContext.Projects
                    where project.ProjectId == projectID
                    select project.StatusId).FirstOrDefault();
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (isDisposed)
            {
                return;
            }

            if (disposing)
            {
                dataContext.Dispose();
            }

            isDisposed = true;
        }

        private static void EnsureAllFieldsPresent(string validationResult)
        {
            if (validationResult != CMResources.AllFieldsPresent)
            {
                throw new DataValidationException(validationResult);
            }
        }

        private bool IsEmployeeExist(int employeeId)
        {
            return (from employee in dataContext.Employees
                    where employee.EmployeeId == employeeId
                    select employee).Any();
        }

        private bool IsProjectExist(int projectID)
        {
            return (from project in dataContext.Projects
                    where project.ProjectId == projectID
                    select project).Any();
        }

        private bool IsTechnologyExist(int technologyID)
        {
            return (from technology in dataContext.TechnologyMasters
                    where technology.TechnologyId == technologyID
                    select technology).Any();
        }

        private bool IsTaskExist(int taskID)
        {
            return (from task in dataContext.Tasks
                    where task.TaskId == taskID
                    select task).Any();
        }

        private bool IsEmployeeProjectExist(int projectID, int employeeID)
        {
            return (from empProject in dataContext.EmployeeProjects
                    where empProject.ProjectId == projectID && empProject.EmployeeId == employeeID
                    select empProject).Any();
        }

        private bool IsTechnologyTaskExist(int technologyID, int taskID)
        {
            return (from taskTechnology in dataContext.TaskTechnologies
                    where taskTechnology.TechnologyId == technologyID && taskTechnology.TaskId == taskID
                    select taskTechnology).Any();
        }
    }
}
