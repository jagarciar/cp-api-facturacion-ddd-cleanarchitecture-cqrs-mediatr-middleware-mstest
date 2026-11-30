using System;
using System.Collections.Generic;
using System.Text;
using TaskManagement.Domain.ValueObjects;

namespace TaskManagement.Test.Domain
{
    [TestClass]
    public class TaskTest
    {
        [TestMethod]
        public void task_creation_correct()
        {
            var title = "Titulo";
            var description = "Descripcion";
            var taskTitle = new TaskTitle(title);
            var task = new TaskManagement.Domain.Entities.Task(taskTitle, description);
            Assert.AreEqual(taskTitle, task.Title);
            Assert.AreEqual(description, task.Description);
            Assert.AreEqual(false, task.IsCompleted);
            Assert.AreEqual(TaskState.Pending, task.State);
        }
    }
}
