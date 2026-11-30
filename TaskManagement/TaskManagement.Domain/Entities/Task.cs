using TaskManagement.Domain.Exceptions;
using TaskManagement.Domain.ValueObjects;

namespace TaskManagement.Domain.Entities
{
    public class Task : Base
    {
        public TaskTitle Title { get; private set; }
        public string Description { get; private set; }
        public bool IsCompleted { get; private set; }
        public DateOnly CreatedAt { get; private set; }
        public TaskState State { get; private set; }

        private Task() { }

        public Task(TaskTitle title, string description)
        {
            Validate(title, TaskState.Pending);
            Title = title;
            Description = description;
            IsCompleted = false;
            State = TaskState.Pending;
            CreatedAt = DateOnly.FromDateTime(DateTime.Now);
        }

        public void Update(TaskTitle title, string description, bool isCompleted, TaskState state)
        {
            Validate(title, state);
            Title = title;
            Description = description;
            IsCompleted = isCompleted;
            if(isCompleted)
            {
                State = TaskState.Completed;
            }
            else
            {
                State = state;
            }
        }

        private void Validate(TaskTitle title, TaskState state)
        {
            if (title == null)
            {
                throw new ExceptionDomain("Task title cannot be null.");
            }
            if (!Enum.IsDefined(typeof(TaskState), state))
            {
                throw new ExceptionDomain("Task state is not valid.");
            }
        }
    }
}
