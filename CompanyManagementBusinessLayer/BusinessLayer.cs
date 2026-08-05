using CompanyManagementBusinessLayer.Entities;
using CompanyManagementDataLayer;
using System;
using System.Collections.Generic;
using System.Globalization;

namespace CompanyManagementBusinessLayer
{
    public class BusinessLayer : IDisposable
    {
        private static readonly int MaxProjectsPerManager = int.Parse(CMBusinessResources.MaxNumberOfProjectsPM, CultureInfo.InvariantCulture);
        private static readonly int MaxProjectsPerEmployee = int.Parse(CMBusinessResources.MaxNumberOfProjectsEmployee, CultureInfo.InvariantCulture);
        private static readonly int MaxTechnologiesPerTask = int.Parse(CMBusinessResources.MaxNumberOfTechnologies, CultureInfo.InvariantCulture);
        private static readonly int MaxProjectsForDeletableTechnology = int.Parse(CMBusinessResources.MaxNumberOfProjects, CultureInfo.InvariantCulture);

        private readonly DataLayer dataLayer = new DataLayer();
        private bool isDisposed;

        public List<BOProject> GetAllProjects()
        {
            List<Project> projects = dataLayer.GetAllProjects();
            return BusinessLayerHelper.ConvertProjectListToBOProjectList(projects);
        }

        public List<BOTechnology> GetAllTechnologies()
        {
            List<TechnologyMaster> technologies = dataLayer.GetAllTechnologies();
            return BusinessLayerHelper.ConvertTechnologyListToBOTechnologyList(technologies);
        }

        public int GetEmployeeCountForProject(int projectID)
        {
            return dataLayer.GetEmployeeCountForProject(projectID);
        }

        public List<BOEmployee> GetAllEmployeesForProjects(int projectID)
        {
            List<Employee> employees = dataLayer.GetAllEmployeesForProjects(projectID);
            return BusinessLayerHelper.ConvertEmployeeListToBOEmployeeList(employees);
        }

        public List<BOProject> GetAllDelayedProjects()
        {
            List<Project> projects = dataLayer.GetAllDelayedProjects((int)CMEnum.Status.Delayed);
            return BusinessLayerHelper.ConvertProjectListToBOProjectList(projects);
        }

        public List<BOProject> GetAllProjectsForEmployees(int employeeID)
        {
            List<Project> projects = dataLayer.GetAllProjectsForEmployees(employeeID);
            return BusinessLayerHelper.ConvertProjectListToBOProjectList(projects);
        }

        public List<BOTask> GetAllTasksForEmployee(int employeeID)
        {
            List<CompanyManagementDataLayer.Task> tasks = dataLayer.GetAllTasksForEmployee(employeeID);
            return BusinessLayerHelper.ConvertTaskListToBOTaskList(tasks);
        }

        public List<BOTask> GetAllTechnologyTasksForEmployee(int technologyID, int employeeID)
        {
            List<CompanyManagementDataLayer.Task> tasks = dataLayer.GetAllTechnologyTasksForEmployee(technologyID, employeeID);
            return BusinessLayerHelper.ConvertTaskListToBOTaskList(tasks);
        }

        public List<BOProject> GetAllTechnologyProjects(int technologyID)
        {
            List<Project> projects = dataLayer.GetAllTechnologyProjects(technologyID);
            return BusinessLayerHelper.ConvertProjectListToBOProjectList(projects);
        }

        public List<BOTask> GetAllActiveTasksForProject(int projectID)
        {
            List<CompanyManagementDataLayer.Task> tasks = dataLayer.GetAllTasksForProject(projectID, (int)CMEnum.Status.Active);
            return BusinessLayerHelper.ConvertTaskListToBOTaskList(tasks);
        }

        public List<BOTechnology> GetAllTechnologiesForEmployee(int employeeID)
        {
            List<TechnologyMaster> technologies = dataLayer.GetAllTechnologiesForEmployee(employeeID);
            return BusinessLayerHelper.ConvertTechnologyListToBOTechnologyList(technologies);
        }

        public int GetProjectCountForEmployee(int employeeID)
        {
            return dataLayer.GetProjectCountForEmployee(employeeID);
        }

        public List<BOProject> GetAllActiveProjectsManagedByEmployee(int employeeID)
        {
            List<Project> projects = dataLayer.GetAllProjectsOfEmployee(employeeID, (int)CMEnum.Status.Active, (int)CMEnum.Designation.Manager);
            return BusinessLayerHelper.ConvertProjectListToBOProjectList(projects);
        }

        public List<BOTask> GetAllDelayedTasksForEmployee(int employeeID)
        {
            List<CompanyManagementDataLayer.Task> tasks = dataLayer.GetAllDelayedTasksForEmployee(employeeID, (int)CMEnum.Status.Delayed);
            return BusinessLayerHelper.ConvertTaskListToBOTaskList(tasks);
        }

        public void AddProject(BOProject boProject)
        {
            if (boProject == null)
            {
                throw new ArgumentNullException("boProject");
            }

            Project project = BusinessLayerHelper.ConvertBOProjectToProject(boProject);
            dataLayer.AddProject(project);
        }

        public void AddTechnology(BOTechnology boTechnology)
        {
            if (boTechnology == null)
            {
                throw new ArgumentNullException("boTechnology");
            }

            TechnologyMaster technology = BusinessLayerHelper.ConvertBOTechnologyToTechnology(boTechnology);
            dataLayer.AddTechnology(technology);
        }

        public void AddEmployee(BOEmployee boEmployee)
        {
            if (boEmployee == null)
            {
                throw new ArgumentNullException("boEmployee");
            }

            Employee employee = BusinessLayerHelper.ConvertBOEmployeeToEmployee(boEmployee);
            dataLayer.AddEmployee(employee);
        }

        public void AssignEmployeeToProject(int employeeID, int projectID)
        {
            int designationID = dataLayer.GetDesignationIDForEmployee(employeeID);
            int projectCountForEmployee = dataLayer.GetProjectCountForEmployee(employeeID);

            if (designationID == (int)CMEnum.Designation.Manager)
            {
                if (projectCountForEmployee >= MaxProjectsPerManager)
                {
                    throw new BusinessRuleException(string.Format(CultureInfo.CurrentCulture, CMBusinessResources.MaxNumberOfProjectsPMErrorMessage, MaxProjectsPerManager));
                }
            }
            else if (projectCountForEmployee >= MaxProjectsPerEmployee)
            {
                throw new BusinessRuleException(string.Format(CultureInfo.CurrentCulture, CMBusinessResources.MaxNumberOfProjectsEmployeeErrorMessage, MaxProjectsPerEmployee));
            }

            dataLayer.AssignEmployeeToProject(employeeID, projectID);
        }

        public void CreateTaskInProject(BOTask boTask, int projectID)
        {
            if (boTask == null)
            {
                throw new ArgumentNullException("boTask");
            }

            if (dataLayer.GetProjectStatus(projectID) == (int)CMEnum.Status.Completed)
            {
                throw new BusinessRuleException(CMBusinessResources.TaskNotCreatedCompletedProject);
            }

            CompanyManagementDataLayer.Task task = BusinessLayerHelper.ConvertBOTaskToTask(boTask);
            dataLayer.CreateTaskInProject(task, projectID);
        }

        public void AssignTechnologyToTask(int technologyID, int taskID)
        {
            if (!dataLayer.IsTechnologyExistInTasksProject(technologyID, taskID))
            {
                throw new BusinessRuleException(CMBusinessResources.TechnologyNotAssignedErrorMessage);
            }

            if (dataLayer.GetTechnologyCountForTask(taskID) >= MaxTechnologiesPerTask)
            {
                throw new BusinessRuleException(string.Format(CultureInfo.CurrentCulture, CMBusinessResources.MaxNumberOfTechnologiesErrorMessage, MaxTechnologiesPerTask));
            }

            dataLayer.AssignTechnologyToTask(technologyID, taskID);
        }

        public void UpdateTechnologiesForTask(List<int> technologyIDs, int taskID)
        {
            if (technologyIDs == null)
            {
                throw new ArgumentNullException("technologyIDs");
            }

            if (technologyIDs.Count > MaxTechnologiesPerTask)
            {
                throw new BusinessRuleException(string.Format(CultureInfo.CurrentCulture, CMBusinessResources.MaxNumberOfTechnologiesErrorMessage, MaxTechnologiesPerTask));
            }

            foreach (int technologyID in technologyIDs)
            {
                if (!dataLayer.IsTechnologyExistInTasksProject(technologyID, taskID))
                {
                    throw new BusinessRuleException(CMBusinessResources.TechnologyNotAssignedErrorMessage);
                }
            }

            dataLayer.UpdateTechnologiesForTask(technologyIDs, taskID);
        }

        public void DeleteEmployeeFromSystem(int employeeID)
        {
            dataLayer.DeleteEmployeeFromSystem(employeeID);
        }

        public void DeleteTechnology(int technologyID)
        {
            int projectCountForTechnology = dataLayer.GetProjectCountForTechnology(technologyID);
            if (projectCountForTechnology > MaxProjectsForDeletableTechnology)
            {
                throw new BusinessRuleException(string.Format(CultureInfo.CurrentCulture, CMBusinessResources.DeleteTechnologyErrorMessage, MaxProjectsForDeletableTechnology));
            }

            dataLayer.DeleteTechnology(technologyID);
        }

        public void DeleteTask(int taskID)
        {
            if (dataLayer.GetTaskStatus(taskID) != (int)CMEnum.Status.NotStarted)
            {
                throw new BusinessRuleException(CMBusinessResources.AlreadyStartedTaskNotDeletedErrorMessage);
            }

            dataLayer.DeleteTask(taskID);
        }

        public void DeleteProject(int projectID)
        {
            if (dataLayer.GetProjectStatus(projectID) != (int)CMEnum.Status.NotStarted)
            {
                throw new BusinessRuleException(CMBusinessResources.AlreadyStartedProjectNotDeletedErrorMessage);
            }

            dataLayer.DeleteProject(projectID);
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
                dataLayer.Dispose();
            }

            isDisposed = true;
        }
    }
}
