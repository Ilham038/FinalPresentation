using AutoMapper;
using BakuElectronicsApp.Data;
using BakuElectronicsApp.Models;
using BakuElectronicsApp.Services.Interfaces;
using BakuElectronicsApp.ViewModels.Brands;
using Microsoft.EntityFrameworkCore;

namespace BakuElectronicsApp.Services
{
    public class BrandService : IBrandService
    {
        private const string BrandFolder = "uploads/brands";

        private readonly AppDbContext _context;
        private readonly IFileService _fileService;
        private readonly IMapper _mapper;

        public BrandService(AppDbContext context, IFileService fileService, IMapper mapper)
        {
            _context = context;
            _fileService = fileService;
            _mapper = mapper;
        }

        public async Task<IReadOnlyList<BrandVM>> GetAllAsync()
        {
            var data = await _context.Brands
                .AsNoTracking()
                .OrderByDescending(x => x.Id)
                .ToListAsync();

            return _mapper.Map<List<BrandVM>>(data);
        }

        public async Task<IReadOnlyList<BrandUIVM>> GetAllUIAsync()
        {
            var data = await _context.Brands
                .AsNoTracking()
                .OrderByDescending(x => x.Id)
                .ToListAsync();

            return _mapper.Map<List<BrandUIVM>>(data);
        }

        public async Task CreateAsync(BrandCreateVM vm)
        {
            var fileName = _fileService.GenerateUniqueName(vm.Logo.FileName);
            var fullPath = _fileService.GeneratePath(BrandFolder, fileName);
            await _fileService.UploadAsync(vm.Logo, fullPath);

            var entity = new Brand
            {
                Name = string.IsNullOrWhiteSpace(vm.Name) ? null : vm.Name.Trim(),
                LogoPath = $"{BrandFolder}/{fileName}"
            };

            await _context.Brands.AddAsync(entity);
            await _context.SaveChangesAsync();
        }

        public async Task<BrandEditVM> GetEditAsync(int id)
        {
            var entity = await _context.Brands.FirstOrDefaultAsync(x => x.Id == id);
            if (entity is null) throw new KeyNotFoundException("Brand not found.");

            return _mapper.Map<BrandEditVM>(entity);
        }

        public async Task EditAsync(BrandEditVM vm)
        {
            var entity = await _context.Brands.FirstOrDefaultAsync(x => x.Id == vm.Id);
            if (entity is null) throw new KeyNotFoundException("Brand not found.");

            entity.Name = string.IsNullOrWhiteSpace(vm.Name) ? null : vm.Name.Trim();

            if (vm.Logo is not null)
            {
                var oldFullPath = _fileService.GeneratePath("", entity.LogoPath.Replace("/", Path.DirectorySeparatorChar.ToString()));
                _fileService.Delete(oldFullPath);

                var fileName = _fileService.GenerateUniqueName(vm.Logo.FileName);
                var fullPath = _fileService.GeneratePath(BrandFolder, fileName);
                await _fileService.UploadAsync(vm.Logo, fullPath);

                entity.LogoPath = $"{BrandFolder}/{fileName}";
            }

            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _context.Brands.FirstOrDefaultAsync(x => x.Id == id);
            if (entity is null) throw new KeyNotFoundException("Brand not found.");

            var fullPath = _fileService.GeneratePath("", entity.LogoPath.Replace("/", Path.DirectorySeparatorChar.ToString()));
            _fileService.Delete(fullPath);

            _context.Brands.Remove(entity);
            await _context.SaveChangesAsync();
        }

        public async Task<BrandDetailVM> GetByIdAsync(int id)
        {
            var entity = await _context.Brands.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
            if (entity is null) throw new KeyNotFoundException("Brand not found.");

            return new BrandDetailVM
            {
                Id = entity.Id,
                Name = entity.Name,
                LogoPath = entity.LogoPath,
                CreateDate = entity.CreateDate
            };
        }
    }
}
