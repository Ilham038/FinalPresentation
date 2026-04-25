using AutoMapper;
using BakuElectronicsApp.Data;
using BakuElectronicsApp.Models;
using BakuElectronicsApp.Services.Interfaces;
using BakuElectronicsApp.ViewModels.Campaigns;
using Microsoft.EntityFrameworkCore;

namespace BakuElectronicsApp.Services
{
    public class CampaignService : ICampaignService
    {
        private readonly AppDbContext _context;
        private readonly IFileService _fileService;
        private readonly IMapper _mapper;

        private const string CampaignUploadFolder = "uploads/campaigns";

        public CampaignService(AppDbContext context, IFileService fileService, IMapper mapper)
        {
            _context = context;
            _fileService = fileService;
            _mapper = mapper;
        }

        public async Task<IReadOnlyList<CampaignVM>> GetAllAsync()
        {
            var campaigns = await _context.Campaigns
                .OrderByDescending(x => x.CreateDate)
                .ToListAsync();

            var data = _mapper.Map<List<CampaignVM>>(campaigns);

            return data;
        }

        public async Task<IReadOnlyList<CampaignVM>> GetActiveAsync()
        {
            DateTime now = DateTime.Now;

            var campaigns = await _context.Campaigns
                .Where(x => x.StartDate <= now && x.EndDate > now)
                .OrderBy(x => x.EndDate)
                .ToListAsync();

            var data = _mapper.Map<List<CampaignVM>>(campaigns);

            return data;
        }

        public async Task<IReadOnlyList<CampaignVM>> GetExpiredAsync()
        {
            DateTime now = DateTime.Now;

            var campaigns = await _context.Campaigns
                .Where(x => x.EndDate <= now)
                .OrderByDescending(x => x.EndDate)
                .ToListAsync();

            var data = _mapper.Map<List<CampaignVM>>(campaigns);

            return data;
        }

        public async Task<IReadOnlyList<CampaignUIVM>> GetAllActiveUIAsync()
        {
            DateTime now = DateTime.Now;

            var campaigns = await _context.Campaigns
                .Where(x => x.StartDate <= now && x.EndDate > now)
                .OrderBy(x => x.EndDate)
                .ToListAsync();

            var data = _mapper.Map<List<CampaignUIVM>>(campaigns);

            return data;
        }

        public async Task<CampaignDetailVM> GetByIdAsync(int id)
        {
            var campaign = await _context.Campaigns.FirstOrDefaultAsync(x => x.Id == id);
            if (campaign is null) throw new KeyNotFoundException("Campaign not found.");

            return _mapper.Map<CampaignDetailVM>(campaign);
        }

        public async Task<CampaignEditVM> GetEditByIdAsync(int id)
        {
            var campaign = await _context.Campaigns.FirstOrDefaultAsync(x => x.Id == id);
            if (campaign is null) throw new KeyNotFoundException("Campaign not found.");

            return _mapper.Map<CampaignEditVM>(campaign);
        }

        public async Task CreateAsync(CampaignCreateVM vm)
        {
            if (vm.EndDate <= vm.StartDate)
                throw new InvalidOperationException("End date must be greater than start date.");

            string fileName = _fileService.GenerateUniqueName(vm.Photo.FileName);
            string fullPath = _fileService.GeneratePath(CampaignUploadFolder, fileName);

            await _fileService.UploadAsync(vm.Photo, fullPath);

            Campaign campaign = new()
            {
                Title = vm.Title,
                RedirectUrl = vm.RedirectUrl,
                StartDate = vm.StartDate,
                EndDate = vm.EndDate,
                ShowInSlider = vm.ShowInSlider,
                Image = $"{CampaignUploadFolder}/{fileName}"
            };

            await _context.Campaigns.AddAsync(campaign);
            await _context.SaveChangesAsync();
        }

        public async Task EditAsync(CampaignEditVM vm)
        {
            if (vm.EndDate <= vm.StartDate)
                throw new InvalidOperationException("End date must be greater than start date.");

            var campaign = await _context.Campaigns.FirstOrDefaultAsync(x => x.Id == vm.Id);
            if (campaign is null) throw new KeyNotFoundException("Campaign not found.");

            campaign.Title = vm.Title;
            campaign.RedirectUrl = vm.RedirectUrl;
            campaign.StartDate = vm.StartDate;
            campaign.EndDate = vm.EndDate;
            campaign.ShowInSlider = vm.ShowInSlider;

            if (vm.Photo is not null)
            {
                string oldFullPath = _fileService.GeneratePath("", campaign.Image.Replace("/", Path.DirectorySeparatorChar.ToString()));
                _fileService.Delete(oldFullPath);

                string newFileName = _fileService.GenerateUniqueName(vm.Photo.FileName);
                string newFullPath = _fileService.GeneratePath(CampaignUploadFolder, newFileName);

                await _fileService.UploadAsync(vm.Photo, newFullPath);

                campaign.Image = $"{CampaignUploadFolder}/{newFileName}";
            }

            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var campaign = await _context.Campaigns.FirstOrDefaultAsync(x => x.Id == id);
            if (campaign is null) throw new KeyNotFoundException("Campaign not found.");

            string fullPath = _fileService.GeneratePath("", campaign.Image.Replace("/", Path.DirectorySeparatorChar.ToString()));
            _fileService.Delete(fullPath);

            _context.Campaigns.Remove(campaign);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAllExpiredAsync()
        {
            DateTime now = DateTime.Now;

            var expiredCampaigns = await _context.Campaigns
                .Where(x => x.EndDate <= now)
                .ToListAsync();

            foreach (var campaign in expiredCampaigns)
            {
                string fullPath = _fileService.GeneratePath("", campaign.Image.Replace("/", Path.DirectorySeparatorChar.ToString()));
                _fileService.Delete(fullPath);
            }

            _context.Campaigns.RemoveRange(expiredCampaigns);
            await _context.SaveChangesAsync();
        }

        public async Task<IReadOnlyList<CampaignVM>> GetScheduledAsync()
        {
            DateTime now = DateTime.Now;

            var campaigns = await _context.Campaigns
                .Where(x => x.StartDate > now)
                .OrderBy(x => x.StartDate)
                .ToListAsync();

            var data = _mapper.Map<List<CampaignVM>>(campaigns);

            return data;
        }
    }
}
