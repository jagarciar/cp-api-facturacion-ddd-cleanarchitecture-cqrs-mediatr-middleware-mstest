
using TaskManagement.Domain.Exceptions;

namespace TaskManagement.Domain.ValueObjects
{
    public record TaskTitle
    {
        public string Value { get; private set; }

        public TaskTitle(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ExceptionDomain("Task title cannot be empty.");
            }
            if(value.Length > 100)
            {
                throw new ExceptionDomain("Task title cannot exceed 100 characters.");
            }
            Value = value;
        }
    }
}
