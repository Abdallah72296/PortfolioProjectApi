using global::PortfolioProject.Data.Entities;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using PortfolioProject.core.Responses;
using PortfolioprojectApi.Core.Abstract;
using PortfolioprojectApi.Core.UnitOfWork;
using System.Security.Claims;

namespace PortfolioprojectApi.Core.Features.Portfolios.Commands
{
    #region AddPortfolioCommand 
    public class AddPortfolioCommand : IRequest<ApiResponse<string>>
    {
        public string FullName { get; set; }
        public string Title { get; set; }
        public string Summary { get; set; }
        public string Location { get; set; }
        public string PhoneNumber { get; set; }

        public IFormFile? CvFile { get; set; }
        public IFormFile? ProfileImage { get; set; }

        public List<SkillRequest>? Skills { get; set; }
        public List<ExperienceRequest>? Experiences { get; set; }
        public List<ProjectRequest>? Projects { get; set; }
    }

    public class SkillRequest
    {
        public string SkillName { get; set; }
        public string SkillCategory { get; set; }
        public string Description { get; set; }
        public int Order { get; set; }
    }

    public class ExperienceRequest
    {
        public string JobTitle { get; set; }
        public string CompanyName { get; set; }
        public DateOnly StartDate { get; set; }
        public DateOnly? EndDate { get; set; }
        public bool IsCurrent { get; set; }
        public string Description { get; set; }
        public int Order { get; set; }
    }

    public class ProjectRequest
    {
        public string ProjectName { get; set; }
        public string Summary { get; set; }
        public string ProjectUrl { get; set; }
        public string Category { get; set; }
        public int Order { get; set; }

        public List<IFormFile>? ProjectFiles { get; set; }
        public List<string>? Technologies { get; set; }
        public List<string>? Highlights { get; set; }
    }
    #endregion
    public class AddPortfolioCommandHandler : IRequestHandler<AddPortfolioCommand, ApiResponse<string>>
    {
        private readonly IAttachmentService _attachmentService;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly UserManager<IdentityUser> _userManager;

        public AddPortfolioCommandHandler(
            IAttachmentService attachmentService,
            IUnitOfWork unitOfWork,
            IHttpContextAccessor httpContextAccessor,
            UserManager<IdentityUser> userManager)
        {
            _attachmentService = attachmentService;
            _unitOfWork = unitOfWork;
            _httpContextAccessor = httpContextAccessor;
            _userManager = userManager;
        }
        public async Task<ApiResponse<string>> Handle(AddPortfolioCommand request, CancellationToken cancellationToken)
        {
            try
            {
                // ⬇️ رفع ملفات السيرة الذاتية والصورة الشخصية
                Attachments? cvAttachment = null;
                Attachments? profileAttachment = null;

                var userId = _httpContextAccessor.HttpContext?.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                //var userT = _httpContextAccessor.HttpContext?.User;
                //var userId = userT?.FindFirst(ClaimTypes.NameIdentifier)?.Value
                //          ?? userT?.FindFirst("nameid")?.Value
                //          ?? userT?.FindFirst("sub")?.Value;

                if (string.IsNullOrEmpty(userId))
                    return ApiResponse<string>.Failure("User not logged in", System.Net.HttpStatusCode.Unauthorized);

                var user = await _userManager.FindByIdAsync(userId);
                if (user == null)
                    return ApiResponse<string>.Failure("User not found", System.Net.HttpStatusCode.NotFound);
                if (request.CvFile != null)
                    cvAttachment = await _attachmentService.UploadFileAsync(request.CvFile, "Storage/CV", cancellationToken);

                if (request.ProfileImage != null)
                    profileAttachment = await _attachmentService.UploadFileAsync(request.ProfileImage, "Storage/ProfileImages", cancellationToken);

                // ⬇️ إنشاء كائن الـ Portfolio
                var portfolio = new Portfolio
                {
                    UserId = userId,
                    CustomUsername = user.UserName,
                    FullName = request.FullName,
                    Title = request.Title,
                    Summary = request.Summary,
                    Location = request.Location,
                    PhoneNumber = request.PhoneNumber,
                    CvAttachment = cvAttachment,
                    ProfileImageAttachment = profileAttachment
                };

                // ⬇️ المهارات
                if (request.Skills != null)
                {
                    portfolio.Skills = request.Skills.Select(s => new Skills
                    {
                        SkillName = s.SkillName,
                        SkillCategory = s.SkillCategory,
                        Description = s.Description,
                        Order = s.Order
                    }).ToList();
                }

                // ⬇️ الخبرات
                if (request.Experiences != null)
                {
                    portfolio.Experiences = request.Experiences.Select(e => new Experience
                    {
                        JobTitle = e.JobTitle,
                        CompanyName = e.CompanyName,
                        StartDate = e.StartDate,
                        EndDate = e.EndDate,
                        IsCurrent = e.IsCurrent,
                        Description = e.Description,
                        Order = e.Order
                    }).ToList();
                }

                // ⬇️ المشاريع
                if (request.Projects != null)
                {
                    portfolio.Projects = new List<Project>();

                    foreach (var p in request.Projects)
                    {
                        var project = new Project
                        {
                            ProjectName = p.ProjectName,
                            Summary = p.Summary,
                            ProjectUrl = p.ProjectUrl,
                            Category = p.Category,
                            Order = p.Order,
                        };

                        // التقنيات
                        if (p.Technologies != null)
                        {
                            project.Technologies = p.Technologies.Select(t => new ProjectTechnology
                            {
                                TechnologyName = t
                            }).ToList();
                        }

                        // النقاط البارزة
                        if (p.Highlights != null)
                        {
                            project.Highlights = p.Highlights.Select((h, index) => new ProjectHighlight
                            {
                                Description = h,
                                Order = index + 1
                            }).ToList();
                        }

                        // ملفات المشروع
                        if (p.ProjectFiles != null)
                        {
                            foreach (var file in p.ProjectFiles)
                            {
                                var attachment = await _attachmentService.UploadFileAsync(file, "Storage/Projects", cancellationToken);
                                project.ProjectFiles.Add(attachment);
                            }
                        }

                        portfolio.Projects.Add(project);
                    }
                }
                await _unitOfWork.Repository<Portfolio>().AddAsync(portfolio);
                await _unitOfWork.SaveChangesAsync();
                return ApiResponse<string>.Success(null, "Portfolio created successfully ✅");
            }
            catch (Exception ex)
            {
                return ApiResponse<string>.Failure($"An error occurred while creating the portfolio: {ex.Message}");
            }
        }
    }
}

