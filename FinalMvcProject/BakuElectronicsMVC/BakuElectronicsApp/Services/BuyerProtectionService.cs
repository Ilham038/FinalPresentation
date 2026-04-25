using AutoMapper;
using BakuElectronicsApp.Data;
using BakuElectronicsApp.Models;
using BakuElectronicsApp.Services.Interfaces;
using BakuElectronicsApp.ViewModels.BuyerProtections;
using Microsoft.EntityFrameworkCore;

namespace BakuElectronicsApp.Services
{
    public class BuyerProtectionService : IBuyerProtectionService
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;
        private readonly IFileService _fileService;

        private const string UploadFolder = "uploads/buyerprotection";

        public BuyerProtectionService(AppDbContext context,
                                      IMapper mapper,
                                      IFileService fileService)
        {
            _context = context;
            _mapper = mapper;
            _fileService = fileService;
        }

        public async Task<IReadOnlyList<BuyerProtectionVM>> GetAllAsync()
        {
            var data = await _context.BuyerProtections
                .AsNoTracking()
                .OrderByDescending(x => x.Id)
                .ToListAsync();

            return _mapper.Map<List<BuyerProtectionVM>>(data);
        }

        public async Task<bool> ExistsAsync()
        {
            return await _context.BuyerProtections.AnyAsync();
        }

        public async Task<BuyerProtectionDetailVM> GetByIdAsync(int id)
        {
            var entity = await _context.BuyerProtections
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id);

            if (entity is null)
                throw new KeyNotFoundException("Buyer protection content not found.");

            return _mapper.Map<BuyerProtectionDetailVM>(entity);
        }

        public async Task<BuyerProtectionEditVM> GetEditByIdAsync(int id)
        {
            var entity = await _context.BuyerProtections
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id);

            if (entity is null)
                throw new KeyNotFoundException("Buyer protection content not found.");

            return _mapper.Map<BuyerProtectionEditVM>(entity);
        }

        public async Task<BuyerProtectionUIVM?> GetUIAsync()
        {
            var entity = await _context.BuyerProtections
                .AsNoTracking()
                .OrderByDescending(x => x.Id)
                .FirstOrDefaultAsync();

            if (entity is null)
                return null;

            return _mapper.Map<BuyerProtectionUIVM>(entity);
        }

        public async Task CreateAsync(BuyerProtectionCreateVM model)
        {
            bool exists = await _context.BuyerProtections.AnyAsync();
            if (exists)
                throw new InvalidOperationException("Buyer protection content already exists.");

            string fileName = _fileService.GenerateUniqueName(model.Photo.FileName);
            string fullPath = _fileService.GeneratePath(UploadFolder, fileName);

            await _fileService.UploadAsync(model.Photo, fullPath);

            BuyerProtection entity = new()
            {
                BannerImage = $"{UploadFolder}/{fileName}",
                Title = model.Title.Trim(),
                ContentHtml = model.ContentHtml.Trim()
            };

            await _context.BuyerProtections.AddAsync(entity);
            await _context.SaveChangesAsync();
        }

        public async Task EditAsync(BuyerProtectionEditVM model)
        {
            var entity = await _context.BuyerProtections
                .FirstOrDefaultAsync(x => x.Id == model.Id);

            if (entity is null)
                throw new KeyNotFoundException("Buyer protection content not found.");

            entity.Title = model.Title.Trim();
            entity.ContentHtml = model.ContentHtml.Trim();

            if (model.Photo is not null)
            {
                string oldFullPath = _fileService.GeneratePath("", entity.BannerImage.Replace("/", Path.DirectorySeparatorChar.ToString()));
                _fileService.Delete(oldFullPath);

                string fileName = _fileService.GenerateUniqueName(model.Photo.FileName);
                string fullPath = _fileService.GeneratePath(UploadFolder, fileName);

                await _fileService.UploadAsync(model.Photo, fullPath);

                entity.BannerImage = $"{UploadFolder}/{fileName}";
            }

            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _context.BuyerProtections
                .FirstOrDefaultAsync(x => x.Id == id);

            if (entity is null)
                throw new KeyNotFoundException("Buyer protection content not found.");

            string fullPath = _fileService.GeneratePath("", entity.BannerImage.Replace("/", Path.DirectorySeparatorChar.ToString()));
            _fileService.Delete(fullPath);

            _context.BuyerProtections.Remove(entity);
            await _context.SaveChangesAsync();
        }
    }
}
