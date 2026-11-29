namespace CourseHub.Lab26.DTOs.Assignments
{
    public class BulkAssignmentRequestDto
    {
        public List<AssignmentCreateDto> Assignments { get; set; } = new();
    }
}
