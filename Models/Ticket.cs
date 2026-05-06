using System;

namespace ITHelpDeskSystem.Models
{
    public class Ticket
    {
        public int Id { get; set; }   

        public string? FullName { get; set; }
        public string? Email { get; set; }
        public string? IssueTitle { get; set; }
        public string? IssueDescription { get; set; }
        public string? PriorityLevel { get; set; }
        public string? Status { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}