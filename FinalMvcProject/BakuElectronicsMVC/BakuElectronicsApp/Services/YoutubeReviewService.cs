using AutoMapper;
using BakuElectronicsApp.Data;
using BakuElectronicsApp.Models;
using BakuElectronicsApp.Services.Interfaces;
using BakuElectronicsApp.ViewModels.YoutubeReviews;
using Microsoft.EntityFrameworkCore;

namespace BakuElectronicsApp.Services
{
    public class YoutubeReviewService : IYoutubeReviewService
    {
        private const int MaxVideos = 3;
        private const string ThumbnailFolder = "uploads/youtube";

        private readonly AppDbContext _context;
        private readonly IFileService _fileService;
        private readonly IMapper _mapper;

        public YoutubeReviewService(AppDbContext context, IFileService fileService, IMapper mapper)
        {
            _context = context;
            _fileService = fileService;
            _mapper = mapper;
        }

        public async Task<IReadOnlyList<YoutubeReviewUIVM>> GetAllUIAsync()
        {
            var data = await _context.YoutubeReviews
                .AsNoTracking()
                .OrderByDescending(x => x.Id)
                .ToListAsync();

            return _mapper.Map<List<YoutubeReviewUIVM>>(data);
        }

        public async Task<IReadOnlyList<YoutubeReviewVM>> GetAllAsync()
        {
            var data = await _context.YoutubeReviews
                .AsNoTracking()
                .OrderByDescending(x => x.Id)
                .ToListAsync();

            return _mapper.Map<List<YoutubeReviewVM>>(data);
        }

        public async Task CreateAsync(YoutubeReviewCreateVM vm)
        {
            var count = await _context.YoutubeReviews.CountAsync();

            if (count >= MaxVideos)
                throw new InvalidOperationException("Maximum 3 youtube reviews allowed.");

            var fileName = _fileService.GenerateUniqueName(vm.Thumbnail.FileName);
            var fullPath = _fileService.GeneratePath(ThumbnailFolder, fileName);

            await _fileService.UploadAsync(vm.Thumbnail, fullPath);

            var entity = new YoutubeReview
            {
                Title = vm.Title.Trim(),
                VideoUrl = vm.VideoUrl.Trim(),
                ThumbnailPath = $"{ThumbnailFolder}/{fileName}"
            };

            await _context.YoutubeReviews.AddAsync(entity);
            await _context.SaveChangesAsync();
        }

        public async Task<YoutubeReviewDetailVM> GetByIdAsync(int id)
        {
            var entity = await _context.YoutubeReviews
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id);

            if (entity is null)
                throw new KeyNotFoundException("Youtube review not found.");

            return _mapper.Map<YoutubeReviewDetailVM>(entity);
        }

        public async Task<YoutubeReviewEditVM> GetEditAsync(int id)
        {
            var entity = await _context.YoutubeReviews
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id);

            if (entity is null)
                throw new KeyNotFoundException("Youtube review not found.");

            return _mapper.Map<YoutubeReviewEditVM>(entity);
        }

        public async Task EditAsync(YoutubeReviewEditVM vm)
        {
            var entity = await _context.YoutubeReviews.FirstOrDefaultAsync(x => x.Id == vm.Id);

            if (entity is null)
                throw new KeyNotFoundException("Youtube review not found.");

            entity.Title = vm.Title.Trim();
            entity.VideoUrl = vm.VideoUrl.Trim();

            if (vm.Thumbnail is not null)
            {
                var oldThumbFullPath = _fileService.GeneratePath("", entity.ThumbnailPath.Replace("/", Path.DirectorySeparatorChar.ToString()));
                _fileService.Delete(oldThumbFullPath);

                var fileName = _fileService.GenerateUniqueName(vm.Thumbnail.FileName);
                var fullPath = _fileService.GeneratePath(ThumbnailFolder, fileName);

                await _fileService.UploadAsync(vm.Thumbnail, fullPath);

                entity.ThumbnailPath = $"{ThumbnailFolder}/{fileName}";
            }

            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _context.YoutubeReviews.FirstOrDefaultAsync(x => x.Id == id);

            if (entity is null)
                throw new KeyNotFoundException("Youtube review not found.");

            var thumbnailFullPath = _fileService.GeneratePath("", entity.ThumbnailPath.Replace("/", Path.DirectorySeparatorChar.ToString()));
            _fileService.Delete(thumbnailFullPath);

            _context.YoutubeReviews.Remove(entity);
            await _context.SaveChangesAsync();
        }
    }
}
