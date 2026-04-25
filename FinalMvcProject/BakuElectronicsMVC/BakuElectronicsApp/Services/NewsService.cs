using AutoMapper;
using AutoMapper.QueryableExtensions;
using BakuElectronicsApp.Data;
using BakuElectronicsApp.Helpers.Extensions;
using BakuElectronicsApp.Models;
using BakuElectronicsApp.Services.Interfaces;
using BakuElectronicsApp.ViewModels.News;
using Microsoft.EntityFrameworkCore;

namespace BakuElectronicsApp.Services
{
    public class NewsService : INewsService
    {
        private readonly AppDbContext _context;
        private readonly IFileService _fileService;
        private readonly IMapper _mapper;

        public NewsService(AppDbContext context, IFileService fileService, IMapper mapper)
        {
            _context = context;
            _fileService = fileService;
            _mapper = mapper;
        }

        public async Task<IReadOnlyList<NewsVM>> GetAllAsync()
        {
            return await _context.News
                .AsNoTracking()
                .OrderByDescending(x => x.PublishedDate)
                .ThenByDescending(x => x.CreateDate)
                .ProjectTo<NewsVM>(_mapper.ConfigurationProvider)
                .ToListAsync();
        }

        public async Task<NewsDetailVM> GetByIdAsync(int id)
        {
            var data = await _context.News
                .AsNoTracking()
                .ProjectTo<NewsDetailVM>(_mapper.ConfigurationProvider)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (data is null)
                throw new KeyNotFoundException("News not found.");

            return data;
        }

        public async Task CreateAsync(NewsCreateVM vm)
        {
            if (await _context.News.AnyAsync(x => x.Title == vm.Title))
                throw new InvalidOperationException("News title already exists.");

            string slug = vm.Title.Slugify();
            slug = await MakeSlugUniqueAsync(slug);

            string fileName = _fileService.GenerateUniqueName(vm.Photo.FileName);
            string folder = Path.Combine("uploads", "news");
            string relativePath = Path.Combine(folder, fileName).Replace("\\", "/");
            string fullPath = _fileService.GeneratePath(folder, fileName);

            await _fileService.UploadAsync(vm.Photo, fullPath);

            News news = new()
            {
                Title = vm.Title.Trim(),
                Subtitle = vm.Subtitle.Trim(),
                Description = vm.Description.Trim(),
                CoverImage = relativePath,
                PublishedDate = vm.PublishedDate,
                IsPublished = vm.IsPublished,
                Slug = slug,
                CreateDate = DateTime.Now
            };

            await _context.News.AddAsync(news);
            await _context.SaveChangesAsync();
        }

        public async Task<NewsEditVM> GetEditByIdAsync(int id)
        {
            var data = await _context.News
                .AsNoTracking()
                .ProjectTo<NewsEditVM>(_mapper.ConfigurationProvider)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (data is null)
                throw new KeyNotFoundException("News not found.");

            return data;
        }

        public async Task EditAsync(NewsEditVM vm)
        {
            var entity = await _context.News.FirstOrDefaultAsync(x => x.Id == vm.Id);

            if (entity is null)
                throw new KeyNotFoundException("News not found.");

            if (await _context.News.AnyAsync(x => x.Title == vm.Title && x.Id != vm.Id))
                throw new InvalidOperationException("News title already exists.");

            entity.Title = vm.Title.Trim();
            entity.Subtitle = vm.Subtitle.Trim();
            entity.Description = vm.Description.Trim();
            entity.PublishedDate = vm.PublishedDate;
            entity.IsPublished = vm.IsPublished;

            string newSlug = vm.Title.Slugify();
            if (!string.Equals(entity.Slug, newSlug, StringComparison.OrdinalIgnoreCase))
            {
                entity.Slug = await MakeSlugUniqueAsync(newSlug, entity.Id);
            }

            if (vm.Photo is not null)
            {
                string oldFullPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", entity.CoverImage);

                if (File.Exists(oldFullPath))
                    _fileService.Delete(oldFullPath);

                string fileName = _fileService.GenerateUniqueName(vm.Photo.FileName);
                string folder = Path.Combine("uploads", "news");
                string relativePath = Path.Combine(folder, fileName).Replace("\\", "/");
                string fullPath = _fileService.GeneratePath(folder, fileName);

                await _fileService.UploadAsync(vm.Photo, fullPath);
                entity.CoverImage = relativePath;
            }

            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _context.News.FirstOrDefaultAsync(x => x.Id == id);

            if (entity is null)
                throw new KeyNotFoundException("News not found.");

            string fullPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", entity.CoverImage);
            if (File.Exists(fullPath))
                _fileService.Delete(fullPath);

            _context.News.Remove(entity);
            await _context.SaveChangesAsync();
        }

        public async Task<IReadOnlyList<NewsCardVM>> GetPublishedAsync()
        {
            return await _context.News
                .AsNoTracking()
                .Where(x => x.IsPublished)
                .OrderByDescending(x => x.PublishedDate)
                .ThenByDescending(x => x.CreateDate)
                .ProjectTo<NewsCardVM>(_mapper.ConfigurationProvider)
                .ToListAsync();
        }

        public async Task<IReadOnlyList<NewsCardVM>> GetLatestPublishedAsync(int count)
        {
            return await _context.News
                .AsNoTracking()
                .Where(x => x.IsPublished)
                .OrderByDescending(x => x.PublishedDate)
                .ThenByDescending(x => x.CreateDate)
                .Take(count)
                .ProjectTo<NewsCardVM>(_mapper.ConfigurationProvider)
                .ToListAsync();
        }

        public async Task<NewsClientDetailVM> GetPublishedDetailBySlugAsync(string slug)
        {
            var data = await _context.News
                .AsNoTracking()
                .Where(x => x.IsPublished && x.Slug == slug)
                .ProjectTo<NewsClientDetailVM>(_mapper.ConfigurationProvider)
                .FirstOrDefaultAsync();

            if (data is null)
                throw new KeyNotFoundException("News detail not found.");

            return data;
        }

        private async Task<string> MakeSlugUniqueAsync(string slug, int? excludeId = null)
        {
            string baseSlug = slug;
            int counter = 1;

            while (await _context.News.AnyAsync(x => x.Slug == slug && (!excludeId.HasValue || x.Id != excludeId.Value)))
            {
                slug = $"{baseSlug}-{counter}";
                counter++;
            }

            return slug;
        }

        public async Task<NewsPageVM> GetPublishedPaginatedAsync(int page, int take)
        {
            if (page < 1)
                page = 1;

            var query = _context.News
                .AsNoTracking()
                .Where(x => x.IsPublished)
                .OrderByDescending(x => x.PublishedDate)
                .ThenByDescending(x => x.CreateDate);

            int totalCount = await query.CountAsync();
            int totalPages = (int)Math.Ceiling(totalCount / (double)take);

            if (totalPages == 0)
                totalPages = 1;

            if (page > totalPages)
                page = totalPages;

            var items = await query
                .Skip((page - 1) * take)
                .Take(take)
                .ProjectTo<NewsCardVM>(_mapper.ConfigurationProvider)
                .ToListAsync();

            return new NewsPageVM
            {
                Items = items,
                CurrentPage = page,
                TotalPages = totalPages
            };
        }
    }
}
