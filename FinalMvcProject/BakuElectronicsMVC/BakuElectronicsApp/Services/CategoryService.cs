using AutoMapper;
using BakuElectronicsApp.Data;
using BakuElectronicsApp.Helpers.Extensions;
using BakuElectronicsApp.Models;
using BakuElectronicsApp.Services.Interfaces;
using BakuElectronicsApp.ViewModels.Categories;
using Microsoft.EntityFrameworkCore;

namespace BakuElectronicsApp.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public CategoryService(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<IReadOnlyList<CategoryVM>> GetAllAsync()
        {
            var entities = await _context.Categories
                .AsNoTracking()
                .Include(x => x.SubCategories)
                .OrderByDescending(x => x.CreateDate)
                .ToListAsync();

            return _mapper.Map<IReadOnlyList<CategoryVM>>(entities);
        }

        public async Task<IReadOnlyList<CategoryUIVM>> GetAllForMenuAsync()
        {
            var entities = await _context.Categories
                .AsNoTracking()
                .Include(x => x.SubCategories.OrderBy(s => s.Name))
                .OrderBy(x => x.Name)
                .ToListAsync();

            return _mapper.Map<IReadOnlyList<CategoryUIVM>>(entities);
        }

        public async Task<CategoryDetailVM> GetByIdAsync(int id)
        {
            var entity = await _context.Categories
                .AsNoTracking()
                .Include(x => x.SubCategories)
                .FirstOrDefaultAsync(x => x.Id == id)
                ?? throw new KeyNotFoundException("Category not found.");

            return _mapper.Map<CategoryDetailVM>(entity);
        }

        public async Task<CategoryEditVM> GetEditModelAsync(int id)
        {
            var entity = await _context.Categories
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id)
                ?? throw new KeyNotFoundException("Category not found.");

            return _mapper.Map<CategoryEditVM>(entity);
        }

        public async Task CreateAsync(CategoryCreateVM vm)
        {
            bool exists = await _context.Categories
                .AnyAsync(x => x.Name.ToLower() == vm.Name.Trim().ToLower());

            if (exists)
                throw new InvalidOperationException("Category name already exists.");

            string slug = vm.Name.GenerateSlug();

            bool slugExists = await _context.Categories
                .AnyAsync(x => x.Slug == slug);

            if (slugExists)
                slug = $"{slug}-{Guid.NewGuid().ToString()[..8]}";

            Category entity = new()
            {
                Name = vm.Name.Trim(),
                Icon = string.IsNullOrWhiteSpace(vm.Icon) ? null : vm.Icon.Trim(),
                Slug = slug
            };

            await _context.Categories.AddAsync(entity);
            await _context.SaveChangesAsync();
        }

        public async Task EditAsync(CategoryEditVM vm)
        {
            var entity = await _context.Categories
                .FirstOrDefaultAsync(x => x.Id == vm.Id)
                ?? throw new KeyNotFoundException("Category not found.");

            bool exists = await _context.Categories
                .AnyAsync(x => x.Id != vm.Id && x.Name.ToLower() == vm.Name.Trim().ToLower());

            if (exists)
                throw new InvalidOperationException("Category name already exists.");

            string slug = vm.Name.GenerateSlug();

            bool slugExists = await _context.Categories
                .AnyAsync(x => x.Id != vm.Id && x.Slug == slug);

            if (slugExists)
                slug = $"{slug}-{Guid.NewGuid().ToString()[..8]}";

            entity.Name = vm.Name.Trim();
            entity.Icon = string.IsNullOrWhiteSpace(vm.Icon) ? null : vm.Icon.Trim();
            entity.Slug = slug;

            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _context.Categories
                .Include(x => x.SubCategories)
                .FirstOrDefaultAsync(x => x.Id == id)
                ?? throw new KeyNotFoundException("Category not found.");

            if (entity.SubCategories.Any())
                throw new InvalidOperationException("This category cannot be deleted because it has subcategories.");

            _context.Categories.Remove(entity);
            await _context.SaveChangesAsync();
        }
    }
}
