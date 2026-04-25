using AutoMapper;
using BakuElectronicsApp.Data;
using BakuElectronicsApp.Models;
using BakuElectronicsApp.Services.Interfaces;
using BakuElectronicsApp.ViewModels.About;
using Microsoft.EntityFrameworkCore;

namespace BakuElectronicsApp.Services
{
    public class AboutService : IAboutService
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;
        private readonly IFileService _fileService;

        public AboutService(AppDbContext context, IMapper mapper, IFileService fileService)
        {
            _context = context;
            _mapper = mapper;
            _fileService = fileService;
        }

        public async Task<AboutUIVM> GetAsync()
        {
            var about = await EnsureExistsAsync();

            return _mapper.Map<AboutUIVM>(about);
        }

        public async Task<AboutEditVM> GetForEditAsync()
        {
            var about = await EnsureExistsAsync();

            return _mapper.Map<AboutEditVM>(about);
        }

        public async Task UpdateAsync(AboutEditVM vm)
        {
            var about = await _context.Abouts
                .FirstOrDefaultAsync(x => x.Id == vm.Id)
                ?? await EnsureExistsAsync();

            if (vm.Photo is not null)
            {
                if (!string.IsNullOrWhiteSpace(about.BannerImage))
                {
                    string oldFilePath = _fileService.GeneratePath(string.Empty, about.BannerImage);
                    _fileService.Delete(oldFilePath);
                }

                string fileName = _fileService.GenerateUniqueName(vm.Photo.FileName);
                string folder = "uploads/about";
                string fullPath = _fileService.GeneratePath(folder, fileName);

                await _fileService.UploadAsync(vm.Photo, fullPath);

                about.BannerImage = Path.Combine(folder, fileName).Replace("\\", "/");
            }

            about.Paragraph1 = vm.Paragraph1.Trim();
            about.Paragraph2 = vm.Paragraph2.Trim();
            about.Paragraph3 = vm.Paragraph3.Trim();

            await _context.SaveChangesAsync();
        }

        private async Task<About> EnsureExistsAsync()
        {
            var about = await _context.Abouts.FirstOrDefaultAsync();

            if (about is not null)
                return about;

            about = new About
            {
                BannerImage = "uploads/about/default-about.jpg",
                Paragraph1 = "Şirkətimiz haqqında məlumat buradan idarə olunur.",
                Paragraph2 = "Admin paneldən bu mətni istədiyiniz kimi dəyişə bilərsiniz.",
                Paragraph3 = "Bu səhifə minimalist və CMS tipli idarəetmə üçün hazırlanıb."
            };

            await _context.Abouts.AddAsync(about);
            await _context.SaveChangesAsync();

            return about;
        }
    }
}
