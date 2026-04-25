using AutoMapper;
using BakuElectronicsApp.Data;
using BakuElectronicsApp.Models;
using BakuElectronicsApp.Services.Interfaces;
using BakuElectronicsApp.ViewModels.CustomerCards;
using Microsoft.EntityFrameworkCore;

namespace BakuElectronicsApp.Services
{
    public class CustomerCardService : ICustomerCardService
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;
        private readonly IFileService _fileService;

        private const string UploadFolder = "uploads/customercard";

        public CustomerCardService(AppDbContext context,
                                   IMapper mapper,
                                   IFileService fileService)
        {
            _context = context;
            _mapper = mapper;
            _fileService = fileService;
        }

        public async Task<IReadOnlyList<CustomerCardVM>> GetAllAsync()
        {
            var data = await _context.CustomerCards
                .AsNoTracking()
                .OrderByDescending(x => x.Id)
                .ToListAsync();

            return _mapper.Map<List<CustomerCardVM>>(data);
        }

        public async Task<bool> ExistsAsync()
        {
            return await _context.CustomerCards.AnyAsync();
        }

        public async Task<CustomerCardDetailVM> GetByIdAsync(int id)
        {
            var entity = await _context.CustomerCards
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id);

            if (entity is null)
                throw new KeyNotFoundException("Customer card content not found.");

            return _mapper.Map<CustomerCardDetailVM>(entity);
        }

        public async Task<CustomerCardEditVM> GetEditByIdAsync(int id)
        {
            var entity = await _context.CustomerCards
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id);

            if (entity is null)
                throw new KeyNotFoundException("Customer card content not found.");

            return _mapper.Map<CustomerCardEditVM>(entity);
        }

        public async Task<CustomerCardUIVM?> GetUIAsync()
        {
            var entity = await _context.CustomerCards
                .AsNoTracking()
                .OrderByDescending(x => x.Id)
                .FirstOrDefaultAsync();

            if (entity is null)
                return null;

            return new CustomerCardUIVM
            {
                Title = entity.Title,
                TermsTabTitle = entity.TermsTabTitle,
                GeneralTabTitle = entity.GeneralTabTitle,
                FeatureIcon = entity.FeatureIcon,
                FeatureText = entity.FeatureText,
                TermsContentTitle = entity.TermsContentTitle,
                TermsItems = SplitLines(entity.TermsItems),
                GeneralContentTitle = entity.GeneralContentTitle,
                GeneralItems = SplitLines(entity.GeneralItems)
            };
        }

        public async Task CreateAsync(CustomerCardCreateVM model)
        {
            bool exists = await _context.CustomerCards.AnyAsync();
            if (exists)
                throw new InvalidOperationException("Customer card content already exists.");

            string fileName = _fileService.GenerateUniqueName(model.Photo.FileName);
            string fullPath = _fileService.GeneratePath(UploadFolder, fileName);

            await _fileService.UploadAsync(model.Photo, fullPath);

            CustomerCard entity = new()
            {
                Title = model.Title.Trim(),
                TermsTabTitle = model.TermsTabTitle.Trim(),
                GeneralTabTitle = model.GeneralTabTitle.Trim(),
                FeatureIcon = $"{UploadFolder}/{fileName}",
                FeatureText = model.FeatureText.Trim(),
                TermsContentTitle = model.TermsContentTitle.Trim(),
                TermsItems = NormalizeMultiline(model.TermsItems),
                GeneralContentTitle = model.GeneralContentTitle.Trim(),
                GeneralItems = NormalizeMultiline(model.GeneralItems)
            };

            await _context.CustomerCards.AddAsync(entity);
            await _context.SaveChangesAsync();
        }

        public async Task EditAsync(CustomerCardEditVM model)
        {
            var entity = await _context.CustomerCards
                .FirstOrDefaultAsync(x => x.Id == model.Id);

            if (entity is null)
                throw new KeyNotFoundException("Customer card content not found.");

            entity.Title = model.Title.Trim();
            entity.TermsTabTitle = model.TermsTabTitle.Trim();
            entity.GeneralTabTitle = model.GeneralTabTitle.Trim();
            entity.FeatureText = model.FeatureText.Trim();
            entity.TermsContentTitle = model.TermsContentTitle.Trim();
            entity.TermsItems = NormalizeMultiline(model.TermsItems);
            entity.GeneralContentTitle = model.GeneralContentTitle.Trim();
            entity.GeneralItems = NormalizeMultiline(model.GeneralItems);

            if (model.Photo is not null)
            {
                string oldFullPath = _fileService.GeneratePath("", entity.FeatureIcon.Replace("/", Path.DirectorySeparatorChar.ToString()));
                _fileService.Delete(oldFullPath);

                string fileName = _fileService.GenerateUniqueName(model.Photo.FileName);
                string fullPath = _fileService.GeneratePath(UploadFolder, fileName);

                await _fileService.UploadAsync(model.Photo, fullPath);

                entity.FeatureIcon = $"{UploadFolder}/{fileName}";
            }

            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _context.CustomerCards
                .FirstOrDefaultAsync(x => x.Id == id);

            if (entity is null)
                throw new KeyNotFoundException("Customer card content not found.");

            string fullPath = _fileService.GeneratePath("", entity.FeatureIcon.Replace("/", Path.DirectorySeparatorChar.ToString()));
            _fileService.Delete(fullPath);

            _context.CustomerCards.Remove(entity);
            await _context.SaveChangesAsync();
        }

        private static string NormalizeMultiline(string text)
        {
            return string.Join(Environment.NewLine,
                text.Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(x => x.Trim())
                    .Where(x => !string.IsNullOrWhiteSpace(x)));
        }

        private static IReadOnlyList<string> SplitLines(string text)
        {
            return text.Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries)
                       .Select(x => x.Trim())
                       .Where(x => !string.IsNullOrWhiteSpace(x))
                       .ToList();
        }
    }
}
