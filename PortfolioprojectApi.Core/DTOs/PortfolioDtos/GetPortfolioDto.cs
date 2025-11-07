namespace PortfolioprojectApi.Core.DTOs.PortfolioDtos
{
    public class GetPortfolioDto
    {
        public string FullName { get; set; }
        public string Title { get; set; }
        public string Summary { get; set; }
        public string Location { get; set; }
        public string PhoneNumber { get; set; }
        public string CvFileUrl { get; set; }
        public string ProfileImageUrl { get; set; }

        public List<SkillDto> Skills { get; set; }
        public List<ExperienceDto> Experiences { get; set; }
        public List<ProjectDto> Projects { get; set; }
    }

    public class SkillDto
    {
        public string SkillName { get; set; }
        public string SkillCategory { get; set; }
        public string Description { get; set; }
        public int Order { get; set; }
    }

    public class ExperienceDto
    {
        public string JobTitle { get; set; }
        public string CompanyName { get; set; }
        public DateOnly StartDate { get; set; }
        public DateOnly? EndDate { get; set; }
        public bool IsCurrent { get; set; }
        public string Description { get; set; }
        public int Order { get; set; }
    }

    public class ProjectDto
    {
        public string ProjectName { get; set; }
        public string Summary { get; set; }
        public string ProjectUrl { get; set; }
        public string Category { get; set; }
        public int Order { get; set; }
        public List<string> Files { get; set; }
        public List<string> Technologies { get; set; }
        public List<string> Highlights { get; set; }
    }
}
