using AutoMapper;
using BakuElectronicsApp.Data;
using BakuElectronicsApp.Helpers.Extensions;
using BakuElectronicsApp.Models;
using BakuElectronicsApp.Services.Interfaces;
using BakuElectronicsApp.ViewModels.SubCategories;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace BakuElectronicsApp.Services
{
    public class SubCategoryService : ISubCategoryService
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public SubCategoryService(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<IReadOnlyList<SubCategoryVM>> GetAllAsync()
        {
            var entities = await _context.SubCategories
                .AsNoTracking()
                .Include(x => x.Category)
                .Include(x => x.Products)
                .OrderByDescending(x => x.CreateDate)
                .ToListAsync();

            return _mapper.Map<IReadOnlyList<SubCategoryVM>>(entities);
        }

        public async Task<SubCategoryDetailVM> GetByIdAsync(int id)
        {
            var entity = await _context.SubCategories
                .AsNoTracking()
                .Include(x => x.Category)
                .FirstOrDefaultAsync(x => x.Id == id)
                ?? throw new KeyNotFoundException("Subcategory not found.");

            return _mapper.Map<SubCategoryDetailVM>(entity);
        }

        public async Task<SubCategoryEditVM> GetEditModelAsync(int id)
        {
            var entity = await _context.SubCategories
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id)
                ?? throw new KeyNotFoundException("Subcategory not found.");

            SubCategoryEditVM vm = _mapper.Map<SubCategoryEditVM>(entity);
            vm.Categories = await GetCategorySelectItemsAsync();

            return vm;
        }

        public async Task CreateAsync(SubCategoryCreateVM vm)
        {
            bool categoryExists = await _context.Categories
                .AnyAsync(x => x.Id == vm.CategoryId);

            if (!categoryExists)
                throw new KeyNotFoundException("Category not found.");

            bool exists = await _context.SubCategories
                .AnyAsync(x => x.CategoryId == vm.CategoryId && x.Name.ToLower() == vm.Name.Trim().ToLower());

            if (exists)
                throw new InvalidOperationException("Subcategory name already exists in this category.");

            string slug = vm.Name.GenerateSlug();

            bool slugExists = await _context.SubCategories
                .AnyAsync(x => x.Slug == slug);

            if (slugExists)
                slug = $"{slug}-{Guid.NewGuid().ToString()[..8]}";

            SubCategory entity = new()
            {
                Name = vm.Name.Trim(),
                CategoryId = vm.CategoryId,
                Slug = slug
            };

            await _context.SubCategories.AddAsync(entity);
            await _context.SaveChangesAsync();
        }

        public async Task EditAsync(SubCategoryEditVM vm)
        {
            var entity = await _context.SubCategories
                .FirstOrDefaultAsync(x => x.Id == vm.Id)
                ?? throw new KeyNotFoundException("Subcategory not found.");

            bool categoryExists = await _context.Categories
                .AnyAsync(x => x.Id == vm.CategoryId);

            if (!categoryExists)
                throw new KeyNotFoundException("Category not found.");

            bool exists = await _context.SubCategories
                .AnyAsync(x =>
                    x.Id != vm.Id &&
                    x.CategoryId == vm.CategoryId &&
                    x.Name.ToLower() == vm.Name.Trim().ToLower());

            if (exists)
                throw new InvalidOperationException("Subcategory name already exists in this category.");

            string slug = vm.Name.GenerateSlug();

            bool slugExists = await _context.SubCategories
                .AnyAsync(x => x.Id != vm.Id && x.Slug == slug);

            if (slugExists)
                slug = $"{slug}-{Guid.NewGuid().ToString()[..8]}";

            entity.Name = vm.Name.Trim();
            entity.CategoryId = vm.CategoryId;
            entity.Slug = slug;

            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _context.SubCategories
                .Include(x => x.Products)
                .FirstOrDefaultAsync(x => x.Id == id)
                ?? throw new KeyNotFoundException("Subcategory not found.");

            if (entity.Products.Any())
                throw new InvalidOperationException("This subcategory cannot be deleted because it has products.");

            _context.SubCategories.Remove(entity);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<SelectListItem>> GetCategorySelectItemsAsync()
        {
            return await _context.Categories
                .AsNoTracking()
                .OrderBy(x => x.Name)
                .Select(x => new SelectListItem
                {
                    Value = x.Id.ToString(),
                    Text = x.Name
                })
                .ToListAsync();
        }

        public async Task<IEnumerable<SelectListItem>> GetSubCategorySelectItemsAsync(int? categoryId = null)
        {
            IQueryable<SubCategory> query = _context.SubCategories.AsNoTracking();

            if (categoryId.HasValue)
                query = query.Where(x => x.CategoryId == categoryId.Value);

            return await query
                .OrderBy(x => x.Name)
                .Select(x => new SelectListItem
                {
                    Value = x.Id.ToString(),
                    Text = x.Name
                })
                .ToListAsync();
        }
    }
}
