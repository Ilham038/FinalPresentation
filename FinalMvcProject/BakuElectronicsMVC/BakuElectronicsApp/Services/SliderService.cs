using AutoMapper;
using BakuElectronicsApp.Data;
using BakuElectronicsApp.Models;
using BakuElectronicsApp.Services.Interfaces;
using BakuElectronicsApp.ViewModels.Sliders;
using Microsoft.EntityFrameworkCore;

namespace BakuElectronicsApp.Services
{
    public class SliderService : ISliderService
    {
        private readonly AppDbContext _context;
        private readonly IFileService _fileService;
        private readonly IMapper _mapper;

        private const string SliderUploadFolder = "uploads/sliders";

        public SliderService(AppDbContext context, IFileService fileService, IMapper mapper)
        {
            _context = context;
            _fileService = fileService;
            _mapper = mapper;
        }

        public async Task<IReadOnlyList<SliderVM>> GetAllAsync()
        {
            var sliders = await _context.Sliders
                .OrderByDescending(x => x.Id)
                .ToListAsync();

            return _mapper.Map<List<SliderVM>>(sliders);
        }

        public async Task<SliderDetailVM> GetByIdAsync(int id)
        {
            var slider = await _context.Sliders.FirstOrDefaultAsync(x => x.Id == id);
            if (slider is null) throw new KeyNotFoundException("Slider NotFound.");

            return _mapper.Map<SliderDetailVM>(slider);
        }

        public async Task CreateAsync(SliderCreateVM vm)
        {
            if (vm.Photos is null || vm.Photos.Count == 0)
                throw new ArgumentException("At least one image is required.");

            foreach (var file in vm.Photos)
            {
                var fileName = _fileService.GenerateUniqueName(file.FileName);
                var fullPath = _fileService.GeneratePath(SliderUploadFolder, fileName);

                await _fileService.UploadAsync(file, fullPath);

                var slider = new Slider
                {
                    Img = $"{SliderUploadFolder}/{fileName}"
                };

                await _context.Sliders.AddAsync(slider);
            }

            await _context.SaveChangesAsync();
        }

        public async Task<SliderEditVM> GetEditAsync(int id)
        {
            var slider = await _context.Sliders.FirstOrDefaultAsync(x => x.Id == id);
            if (slider is null) throw new KeyNotFoundException("Slider NotFound.");

            return _mapper.Map<SliderEditVM>(slider);
        }

        public async Task EditAsync(SliderEditVM vm)
        {
            var slider = await _context.Sliders.FirstOrDefaultAsync(x => x.Id == vm.Id);
            if (slider is null) throw new KeyNotFoundException("Slider NotFound.");

            if (vm.Photo is not null)
            {
                var oldFullPath = _fileService.GeneratePath("", slider.Img.Replace("/", Path.DirectorySeparatorChar.ToString()));
                _fileService.Delete(oldFullPath);

                var newFileName = _fileService.GenerateUniqueName(vm.Photo.FileName);
                var newFullPath = _fileService.GeneratePath(SliderUploadFolder, newFileName);
                await _fileService.UploadAsync(vm.Photo, newFullPath);

                slider.Img = $"{SliderUploadFolder}/{newFileName}";
            }

            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var slider = await _context.Sliders.FirstOrDefaultAsync(x => x.Id == id);
            if (slider is null) throw new KeyNotFoundException("Slider NotFound.");

            var fullPath = _fileService.GeneratePath("", slider.Img.Replace("/", Path.DirectorySeparatorChar.ToString()));
            _fileService.Delete(fullPath);

            _context.Sliders.Remove(slider);
            await _context.SaveChangesAsync();
        }

        public async Task<IReadOnlyList<SliderUIVM>> GetAllUIAsync()
        {
            DateTime now = DateTime.Now;

            var manualSliders = await _context.Sliders
                .OrderByDescending(x => x.Id)
                .Select(x => new SliderUIVM
                {
                    Img = x.Img,
                    RedirectUrl = null,
                    Title = null
                })
                .ToListAsync();

            var campaignSliders = await _context.Campaigns
                .Where(x => x.ShowInSlider && x.StartDate <= now && x.EndDate > now)
                .OrderBy(x => x.EndDate)
                .Select(x => new SliderUIVM
                {
                    Img = x.Image,
                    RedirectUrl = x.RedirectUrl,
                    Title = x.Title
                })
                .ToListAsync();

            return manualSliders
                .Concat(campaignSliders)
                .ToList();
        }
    }
}
