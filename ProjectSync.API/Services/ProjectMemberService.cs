using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ProjectSync.API.DTOs;
using ProjectSync.API.Models;
using ProjectSync.API.Repositories;

namespace ProjectSync.API.Services
{
    public class ProjectMemberService : IProjectMemberService
    {
        private readonly IProjectMemberRepository _repo;

        public ProjectMemberService(IProjectMemberRepository repo) => _repo = repo;

        public async Task<IEnumerable<ProjectMemberDto>> GetByProjectIdAsync(int projectId)
        {
            var rows = await _repo.GetByProjectIdAsync(projectId);
            return rows.Select(MapToDto);
        }

        public async Task<ProjectMemberDto> CreateAsync(CreateProjectMemberDto dto)
        {
            var role = ParseRole(dto.Role);
            var entity = new ProjectMember
            {
                ProjectId = dto.ProjectId,
                MemberId = dto.MemberId,
                Role = role
            };

            var created = await _repo.CreateAsync(entity);
            var resolved = (await _repo.GetByProjectIdAsync(dto.ProjectId)).First(pm => pm.Id == created.Id);
            return MapToDto(resolved);
        }

        private static ProjectMemberDto MapToDto(ProjectMember pm) => new()
        {
            Id = pm.Id,
            ProjectId = pm.ProjectId,
            MemberId = pm.MemberId,
            MemberName = pm.Member?.Name ?? string.Empty,
            Email = pm.Member?.Email ?? string.Empty,
            Role = pm.Role.ToString()
        };

        private static ProjectMemberRole ParseRole(string? role)
        {
            if (!Enum.TryParse<ProjectMemberRole>(role, true, out var parsed))
                return ProjectMemberRole.Member;
            return parsed;
        }
    }
}
