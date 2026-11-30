using System;
using System.Collections.Generic;
using System.Text;
using TaskManagement.Domain.ValueObjects;

namespace TaskManagement.Application.DTOs
{
    public class TaskResponse
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public bool IsCompleted { get; set; }
        public DateOnly CreatedAt { get; set; }
        public TaskState State { get; set; }
    }
}
