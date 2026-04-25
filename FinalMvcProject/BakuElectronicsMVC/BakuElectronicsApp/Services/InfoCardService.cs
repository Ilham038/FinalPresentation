using AutoMapper;
using BakuElectronicsApp.Data;
using BakuElectronicsApp.Models;
using BakuElectronicsApp.Services.Interfaces;
using BakuElectronicsApp.ViewModels.InfoCards;
using Microsoft.EntityFrameworkCore;

namespace BakuElectronicsApp.Services
{
    public class InfoCardService : IInfoCardService
    {
        private const int MaxCards = 4;
        private const string IconFolder = "uploads/infocards";

        private readonly AppDbContext _context;
        private readonly IFileService _fileService;
        private readonly IMapper _mapper;

        public InfoCardService(AppDbContext context, IFileService fileService, IMapper mapper)
        {
            _context = context;
            _fileService = fileService;
            _mapper = mapper;
        }

        public async Task<IReadOnlyList<InfoCardVM>> GetAllAsync()
        {
            var data = await _context.InfoCards
                .AsNoTracking()
                .OrderBy(x => x.CreateDate)
                .ToListAsync();

            return _mapper.Map<List<InfoCardVM>>(data);
        }

        public async Task CreateAsync(InfoCardCreateVM vm)
        {
            var count = await _context.InfoCards.CountAsync();

            if (count >= MaxCards)
                throw new InvalidOperationException("Maximum 4 info cards allowed.");

            var fileName = _fileService.GenerateUniqueName(vm.IconFile.FileName);
            var fullPath = _fileService.GeneratePath(IconFolder, fileName);

            await _fileService.UploadAsync(vm.IconFile, fullPath);

            var entity = new InfoCard
            {
                Title = vm.Title.Trim(),
                Description = vm.Description.Trim(),
                Url = vm.Url.Trim(),
                IconPath = $"{IconFolder}/{fileName}"
            };

            await _context.InfoCards.AddAsync(entity);
            await _context.SaveChangesAsync();
        }

        public async Task<InfoCardEditVM> GetEditAsync(int id)
        {
            var entity = await _context.InfoCards
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id);

            if (entity is null)
                throw new KeyNotFoundException("Info card not found.");

            return _mapper.Map<InfoCardEditVM>(entity);
        }

        public async Task EditAsync(InfoCardEditVM vm)
        {
            var entity = await _context.InfoCards.FirstOrDefaultAsync(x => x.Id == vm.Id);

            if (entity is null)
                throw new KeyNotFoundException("Info card not found.");

            entity.Title = vm.Title.Trim();
            entity.Description = vm.Description.Trim();
            entity.Url = vm.Url.Trim();

            if (vm.IconFile is not null)
            {
                var oldFullPath = _fileService.GeneratePath("", entity.IconPath.Replace("/", Path.DirectorySeparatorChar.ToString()));
                _fileService.Delete(oldFullPath);

                var newName = _fileService.GenerateUniqueName(vm.IconFile.FileName);
                var newFullPath = _fileService.GeneratePath(IconFolder, newName);

                await _fileService.UploadAsync(vm.IconFile, newFullPath);

                entity.IconPath = $"{IconFolder}/{newName}";
            }

            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _context.InfoCards.FirstOrDefaultAsync(x => x.Id == id);

            if (entity is null)
                throw new KeyNotFoundException("Info card not found.");

            var fullPath = _fileService.GeneratePath("", entity.IconPath.Replace("/", Path.DirectorySeparatorChar.ToString()));
            _fileService.Delete(fullPath);

            _context.InfoCards.Remove(entity);
            await _context.SaveChangesAsync();
        }

        public async Task<IReadOnlyList<InfoCardUIVM>> GetAllUIAsync()
        {
            var data = await _context.InfoCards
                .AsNoTracking()
                .OrderBy(x => x.CreateDate)
                .ToListAsync();

            return _mapper.Map<List<InfoCardUIVM>>(data);
        }

        public async Task<InfoCardDetailVM> GetByIdAsync(int id)
        {
            var entity = await _context.InfoCards
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id);

            if (entity is null)
                throw new KeyNotFoundException("Info card not found.");

            return new InfoCardDetailVM
            {
                Id = entity.Id,
                Title = entity.Title,
                Description = entity.Description,
                IconPath = entity.IconPath,
                Url = entity.Url
            };
        }
    }
}
