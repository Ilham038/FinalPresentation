using AutoMapper;
using BakuElectronicsApp.Data;
using BakuElectronicsApp.Models;
using BakuElectronicsApp.Services.Interfaces;
using BakuElectronicsApp.ViewModels.Installments;
using Microsoft.EntityFrameworkCore;

namespace BakuElectronicsApp.Services
{
    public class InstallmentService : IInstallmentService
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;
        private readonly IFileService _fileService;

        private const string UploadFolder = "uploads/installments";

        public InstallmentService(AppDbContext context, IMapper mapper, IFileService fileService)
        {
            _context = context;
            _mapper = mapper;
            _fileService = fileService;
        }

        public async Task<IReadOnlyList<InstallmentVM>> GetAllAsync()
        {
            var data = await _context.Installments
                .AsNoTracking()
                .OrderByDescending(x => x.Id)
                .ToListAsync();

            return _mapper.Map<List<InstallmentVM>>(data);
        }

        public async Task<InstallmentDetailVM> GetByIdAsync(int id)
        {
            var entity = await _context.Installments
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id);

            if (entity is null)
                throw new KeyNotFoundException("Installment page not found.");

            return _mapper.Map<InstallmentDetailVM>(entity);
        }

        public async Task<InstallmentEditVM> GetEditByIdAsync(int id)
        {
            var entity = await _context.Installments
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id);

            if (entity is null)
                throw new KeyNotFoundException("Installment page not found.");

            return new InstallmentEditVM
            {
                Id = entity.Id,
                Title = entity.Title,
                Description = entity.Description,
                ExistingImagePath = entity.ImagePath
            };
        }

        public async Task CreateAsync(InstallmentCreateVM model)
        {
            if (await _context.Installments.AnyAsync())
                throw new InvalidOperationException("Installment səhifəsi artıq mövcuddur.");

            string fileName = _fileService.GenerateUniqueName(model.Photo.FileName);
            string fullPath = _fileService.GeneratePath(UploadFolder, fileName);

            await _fileService.UploadAsync(model.Photo, fullPath);

            Installment entity = new()
            {
                Title = model.Title.Trim(),
                Description = model.Description.Trim(),
                ImagePath = $"{UploadFolder}/{fileName}"
            };

            await _context.Installments.AddAsync(entity);
            await _context.SaveChangesAsync();
        }

        public async Task EditAsync(InstallmentEditVM model)
        {
            var entity = await _context.Installments
                .FirstOrDefaultAsync(x => x.Id == model.Id);

            if (entity is null)
                throw new KeyNotFoundException("Installment page not found.");

            entity.Title = model.Title.Trim();
            entity.Description = model.Description.Trim();

            if (model.Photo is not null)
            {
                string oldFullPath = _fileService.GeneratePath("", entity.ImagePath.Replace("/", Path.DirectorySeparatorChar.ToString()));
                _fileService.Delete(oldFullPath);

                string fileName = _fileService.GenerateUniqueName(model.Photo.FileName);
                string fullPath = _fileService.GeneratePath(UploadFolder, fileName);

                await _fileService.UploadAsync(model.Photo, fullPath);

                entity.ImagePath = $"{UploadFolder}/{fileName}";
            }

            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _context.Installments
                .FirstOrDefaultAsync(x => x.Id == id);

            if (entity is null)
                throw new KeyNotFoundException("Installment page not found.");

            string fullPath = _fileService.GeneratePath("", entity.ImagePath.Replace("/", Path.DirectorySeparatorChar.ToString()));
            _fileService.Delete(fullPath);

            _context.Installments.Remove(entity);
            await _context.SaveChangesAsync();
        }

        public async Task<InstallmentUIVM?> GetUIDataAsync()
        {
            var entity = await _context.Installments
                .AsNoTracking()
                .OrderByDescending(x => x.Id)
                .FirstOrDefaultAsync();

            if (entity is null)
                return null;

            return _mapper.Map<InstallmentUIVM>(entity);
        }
    }
}
