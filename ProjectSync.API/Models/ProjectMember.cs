using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProjectSync.API.Models
{
    public enum ProjectMemberRole
    {
        Lead = 0,
        Member = 1
    }

    public class ProjectMember
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int ProjectId { get; set; }

        [Required]
        public int MemberId { get; set; }

        public ProjectMemberRole Role { get; set; } = ProjectMemberRole.Member;

        [ForeignKey(nameof(ProjectId))]
        public Project? Project { get; set; }

        [ForeignKey(nameof(MemberId))]
        public Member? Member { get; set; }
    }
}
