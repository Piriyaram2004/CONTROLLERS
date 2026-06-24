namespace TASK_MANAGEMENT_SYSTEM.DTOs
{
    public class CreateTaskItemDto
    {
        public string ? Title { get; set; }

        public string ? Description { get; set; }
        public string ? Status { get; set; } = "Todo";
        public int UserId { get; set; }
    }
}
