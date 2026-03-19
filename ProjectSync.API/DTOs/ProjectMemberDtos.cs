namespace ProjectSync.API.DTOs
{
    public class ProjectMemberDto
    {
        public int Id { get; set; }
        public int ProjectId { get; set; }
        public int MemberId { get; set; }
        public string MemberName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Role { get; set; } = "Member";
    }

    public class CreateProjectMemberDto
    {
        public int ProjectId { get; set; }
        public int MemberId { get; set; }
        public string Role { get; set; } = "Member";
    }
}
