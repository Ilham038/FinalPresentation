using AutoMapper;
using BakuElectronicsApp.Data;
using BakuElectronicsApp.Models;
using BakuElectronicsApp.Services.Interfaces;
using BakuElectronicsApp.ViewModels.Partners;
using Microsoft.EntityFrameworkCore;

namespace BakuElectronicsApp.Services
{
    public class PartnerService : IPartnerService
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;
        private readonly IFileService _fileService;

        private const string UploadFolder = "uploads/partners";

        public PartnerService(AppDbContext context, IMapper mapper, IFileService fileService)
        {
            _context = context;
            _mapper = mapper;
            _fileService = fileService;
        }

        public async Task<IReadOnlyList<PartnerVM>> GetAllAsync()
        {
            var data = await _context.Partners
                .AsNoTracking()
                .OrderByDescending(x => x.Id)
                .ToListAsync();

            return _mapper.Map<List<PartnerVM>>(data);
        }

        public async Task<IReadOnlyList<PartnerUIVM>> GetAllUIAsync()
        {
            var data = await _context.Partners
                .AsNoTracking()
                .OrderByDescending(x => x.Id)
                .ToListAsync();

            return _mapper.Map<List<PartnerUIVM>>(data);
        }

        public async Task<PartnerDetailVM> GetByIdAsync(int id)
        {
            var entity = await _context.Partners
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id);

            if (entity is null)
                throw new KeyNotFoundException("Partner not found.");

            return _mapper.Map<PartnerDetailVM>(entity);
        }

        public async Task<PartnerEditVM> GetEditByIdAsync(int id)
        {
            var entity = await _context.Partners
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id);

            if (entity is null)
                throw new KeyNotFoundException("Partner not found.");

            return _mapper.Map<PartnerEditVM>(entity);
        }

        public async Task CreateAsync(PartnerCreateVM model)
        {
            string fileName = _fileService.GenerateUniqueName(model.Photo.FileName);
            string fullPath = _fileService.GeneratePath(UploadFolder, fileName);

            await _fileService.UploadAsync(model.Photo, fullPath);

            Partner entity = new()
            {
                Logo = $"{UploadFolder}/{fileName}",
                Title = model.Title.Trim(),
                Description = model.Description.Trim(),
                Details = model.Details.Trim()
            };

            await _context.Partners.AddAsync(entity);
            await _context.SaveChangesAsync();
        }

        public async Task EditAsync(PartnerEditVM model)
        {
            var entity = await _context.Partners
                .FirstOrDefaultAsync(x => x.Id == model.Id);

            if (entity is null)
                throw new KeyNotFoundException("Partner not found.");

            entity.Title = model.Title.Trim();
            entity.Description = model.Description.Trim();
            entity.Details = model.Details.Trim();

            if (model.Photo is not null)
            {
                string oldFullPath = _fileService.GeneratePath("", entity.Logo.Replace("/", Path.DirectorySeparatorChar.ToString()));
                _fileService.Delete(oldFullPath);

                string fileName = _fileService.GenerateUniqueName(model.Photo.FileName);
                string fullPath = _fileService.GeneratePath(UploadFolder, fileName);

                await _fileService.UploadAsync(model.Photo, fullPath);

                entity.Logo = $"{UploadFolder}/{fileName}";
            }

            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _context.Partners
                .FirstOrDefaultAsync(x => x.Id == id);

            if (entity is null)
                throw new KeyNotFoundException("Partner not found.");

            string fullPath = _fileService.GeneratePath("", entity.Logo.Replace("/", Path.DirectorySeparatorChar.ToString()));
            _fileService.Delete(fullPath);

            _context.Partners.Remove(entity);
            await _context.SaveChangesAsync();
        }
    }
}
