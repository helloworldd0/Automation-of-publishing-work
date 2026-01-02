using Automation_of_publishing_work.Server.Data;
using Automation_of_publishing_work.Server.Models;
using Automation_of_publishing_work.Server.DTO.Work;
using Microsoft.EntityFrameworkCore;

namespace Automation_of_publishing_work.Server.Services
{
    public class WorkService
    {
        private readonly PublishingDBContext context;
        private readonly IWebHostEnvironment env;

        public WorkService(PublishingDBContext context, IWebHostEnvironment env)
        {
            this.context = context;
            this.env = env;
        }

        public async Task<string> SaveFileAsync(IFormFile file)
        {
            var folder = Path.Combine(env.WebRootPath, "files");
            if (!Directory.Exists(folder))
                Directory.CreateDirectory(folder);

            var uniqueName = Guid.NewGuid() + Path.GetExtension(file.FileName);
            var path = Path.Combine(folder, uniqueName);

            using (var stream = new FileStream(path, FileMode.Create))
                await file.CopyToAsync(stream);

            return "/files/" + uniqueName;
        }

        public async Task<AuthorWork> AddAsync(WorkUploadDto dto)
        {
            var filePath = await SaveFileAsync(dto.File);

            var work = new AuthorWork
            {
                Title = dto.Title,
                Description = dto.Description,
                AuthorId = dto.AuthorId,
                FilePath = filePath,
                Status = "На проверке"
            };

            context.AuthorWorks.Add(work);
            await context.SaveChangesAsync();

            return work;
        }

        public async Task<List<WorkListItemDto>> GetAllWithAuthorsAsync()
        {
            return await context.AuthorWorks
                .Join(context.Users,
                      w => w.AuthorId,
                      u => u.UserId,
                      (w, u) => new WorkListItemDto
                      {
                          WorkId = w.AuthorWorkId,
                          Title = w.Title,
                          Description = w.Description,
                          Status = w.Status,
                          RejectReason = w.RejectReason,
                          AuthorName = u.FirstName + " " + u.LastName,
                          FilePath = w.FilePath
                      })
                .ToListAsync();
        }

        public async Task<AuthorWork?> GetByIdAsync(int id)
        {
            return await context.AuthorWorks.FindAsync(id);
        }

        public async Task<bool> ApproveAsync(int id, ApproveWorkDto dto)
        {
            var work = await context.AuthorWorks.FindAsync(id);
            if (work == null) return false;

            work.Status = "Одобрена";
            await context.SaveChangesAsync();

            var book = new Book
            {
                Title = dto.Title,
                Author = dto.Author,
                Description = dto.Description,
                Price = dto.Price,
                Count = dto.Count
            };

            context.Books.Add(book);
            await context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> RejectAsync(int id, string reason)
        {
            var work = await context.AuthorWorks.FindAsync(id);
            if (work == null) return false;

            work.Status = "Отклонена";
            work.RejectReason = reason;

            await context.SaveChangesAsync();
            return true;
        }
    }
}
