using MediatR;
using Microsoft.EntityFrameworkCore;
using PortfolioProject.core.Responses;
using PortfolioProject.Data.Entities;
using PortfolioprojectApi.Core.DTOs.PortfolioDtos;
using PortfolioprojectApi.Core.UnitOfWork;

namespace PortfolioprojectApi.Core.Features.Portfolios.Queries
{
    public class GetPortfolioByUsernameQuery : IRequest<ApiResponse<GetPortfolioDto>>
    {
        public string Username { get; set; }
    }
    public class GetPortfolioByUsernameQueryHandler : IRequestHandler<GetPortfolioByUsernameQuery, ApiResponse<GetPortfolioDto>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetPortfolioByUsernameQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ApiResponse<GetPortfolioDto>> Handle(GetPortfolioByUsernameQuery request, CancellationToken cancellationToken)
        {
            var portfolio = await _unitOfWork.Repository<Portfolio>()
                .GetQueryable()
                .Include(p => p.Skills)
                .Include(p => p.Experiences)
                .Include(p => p.Projects)
                    .ThenInclude(pr => pr.ProjectFiles)
                .Include(p => p.Projects)
                    .ThenInclude(pr => pr.Technologies)
                .Include(p => p.Projects)
                    .ThenInclude(pr => pr.Highlights)
                .FirstOrDefaultAsync(p => p.CustomUsername == request.Username, cancellationToken);

            if (portfolio == null)
                return ApiResponse<GetPortfolioDto>.Failure("Portfolio not found", System.Net.HttpStatusCode.NotFound);

            var viewModel = new GetPortfolioDto
            {
                FullName = portfolio.FullName,
                Title = portfolio.Title,
                Summary = portfolio.Summary,
                Location = portfolio.Location,
                PhoneNumber = portfolio.PhoneNumber,
                CvFileUrl = portfolio.CvAttachment?.FilePath,
                ProfileImageUrl = portfolio.ProfileImageAttachment?.FilePath,
                Skills = portfolio.Skills.Select(s => new SkillDto
                {
                    SkillName = s.SkillName,
                    SkillCategory = s.SkillCategory,
                    Description = s.Description,
                    Order = s.Order
                }).ToList(),
                Experiences = portfolio.Experiences.Select(e => new ExperienceDto
                {
                    JobTitle = e.JobTitle,
                    CompanyName = e.CompanyName,
                    StartDate = e.StartDate,
                    EndDate = e.EndDate,
                    IsCurrent = e.IsCurrent,
                    Description = e.Description,
                    Order = e.Order
                }).ToList(),
                Projects = portfolio.Projects.Select(p => new ProjectDto
                {
                    ProjectName = p.ProjectName,
                    Summary = p.Summary,
                    ProjectUrl = p.ProjectUrl,
                    Category = p.Category,
                    Order = p.Order,
                    Files = p.ProjectFiles.Select(f => f.FilePath).ToList(),
                    Technologies = p.Technologies.Select(t => t.TechnologyName).ToList(),
                    Highlights = p.Highlights.Select(h => h.Description).ToList()
                }).ToList()
            };

            return ApiResponse<GetPortfolioDto>.Success(viewModel, "Portfolio loaded successfully ✅");
        }
    }
}
