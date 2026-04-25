using AutoMapper;
using BakuElectronicsApp.Data;
using BakuElectronicsApp.Helpers.Constants;
using BakuElectronicsApp.Models;
using BakuElectronicsApp.Services.Interfaces;
using BakuElectronicsApp.ViewModels.DeliveryPayments;
using Microsoft.EntityFrameworkCore;

namespace BakuElectronicsApp.Services
{
    public class DeliveryPaymentService : IDeliveryPaymentService
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;
        private readonly IFileService _fileService;

        public DeliveryPaymentService(AppDbContext context, IMapper mapper, IFileService fileService)
        {
            _context = context;
            _mapper = mapper;
            _fileService = fileService;
        }

        public async Task<DeliveryPaymentPageUIVM> GetPageAsync()
        {
            var page = await EnsurePageExistsAsync();

            var items = await _context.DeliveryPaymentItems
                .AsNoTracking()
                .Where(x => x.DeliveryPaymentPageId == page.Id)
                .OrderBy(x => x.CreateDate)
                .ToListAsync();

            return new DeliveryPaymentPageUIVM
            {
                Title = page.Title,
                DeliveryItems = items
                    .Where(x => x.Tab == DeliveryPaymentTab.Delivery)
                    .Select(MapToUIItem)
                    .ToList(),
                PaymentItems = items
                    .Where(x => x.Tab == DeliveryPaymentTab.Payment)
                    .Select(MapToUIItem)
                    .ToList()
            };
        }

        public async Task<DeliveryPaymentPageEditVM> GetPageForEditAsync()
        {
            var page = await EnsurePageExistsAsync();
            return _mapper.Map<DeliveryPaymentPageEditVM>(page);
        }

        public async Task UpdatePageAsync(DeliveryPaymentPageEditVM vm)
        {
            var page = await _context.DeliveryPaymentPages
                .FirstOrDefaultAsync(x => x.Id == vm.Id)
                ?? throw new KeyNotFoundException("Delivery payment page not found.");

            page.Title = vm.Title.Trim();

            await _context.SaveChangesAsync();
        }

        public async Task<IReadOnlyList<DeliveryPaymentItemVM>> GetAllItemsAsync()
        {
            return await _context.DeliveryPaymentItems
                .AsNoTracking()
                .OrderBy(x => x.Tab)
                .ThenBy(x => x.CreateDate)
                .Select(x => new DeliveryPaymentItemVM
                {
                    Id = x.Id,
                    Title = x.Title,
                    TabName = x.Tab == DeliveryPaymentTab.Delivery ? "Delivery" : "Payment",
                    IsImageLeft = x.IsImageLeft,
                    ShowReadMore = x.ShowReadMore,
                    CreateDate = x.CreateDate
                })
                .ToListAsync();
        }

        public async Task<DeliveryPaymentItemDetailVM> GetItemByIdAsync(int id)
        {
            var item = await _context.DeliveryPaymentItems
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id)
                ?? throw new KeyNotFoundException("Delivery payment item not found.");

            return new DeliveryPaymentItemDetailVM
            {
                Title = item.Title,
                Description = item.Description,
                ImagePath = item.ImagePath,
                TabName = item.Tab == DeliveryPaymentTab.Delivery ? "Delivery" : "Payment",
                IsImageLeft = item.IsImageLeft,
                ShowReadMore = item.ShowReadMore,
                LinkText = item.LinkText,
                LinkUrl = item.LinkUrl,
                CreateDate = item.CreateDate
            };
        }

        public async Task<DeliveryPaymentItemEditVM> GetItemForEditAsync(int id)
        {
            var item = await _context.DeliveryPaymentItems
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id)
                ?? throw new KeyNotFoundException("Delivery payment item not found.");

            return _mapper.Map<DeliveryPaymentItemEditVM>(item);
        }

        public async Task CreateItemAsync(DeliveryPaymentItemCreateVM vm)
        {
            var page = await EnsurePageExistsAsync();

            string fileName = _fileService.GenerateUniqueName(vm.Photo.FileName);
            string folder = "uploads/deliverypayment";
            string fullPath = _fileService.GeneratePath(folder, fileName);

            await _fileService.UploadAsync(vm.Photo, fullPath);

            DeliveryPaymentItem item = new()
            {
                Title = vm.Title.Trim(),
                Description = vm.Description.Trim(),
                ImagePath = Path.Combine(folder, fileName).Replace("\\", "/"),
                Tab = vm.Tab,
                IsImageLeft = vm.IsImageLeft,
                ShowReadMore = vm.ShowReadMore,
                LinkText = string.IsNullOrWhiteSpace(vm.LinkText) ? null : vm.LinkText.Trim(),
                LinkUrl = string.IsNullOrWhiteSpace(vm.LinkUrl) ? null : vm.LinkUrl.Trim(),
                DeliveryPaymentPageId = page.Id
            };

            await _context.DeliveryPaymentItems.AddAsync(item);
            await _context.SaveChangesAsync();
        }

        public async Task EditItemAsync(DeliveryPaymentItemEditVM vm)
        {
            var item = await _context.DeliveryPaymentItems
                .FirstOrDefaultAsync(x => x.Id == vm.Id)
                ?? throw new KeyNotFoundException("Delivery payment item not found.");

            if (vm.Photo is not null)
            {
                if (!string.IsNullOrWhiteSpace(item.ImagePath))
                {
                    string oldPath = _fileService.GeneratePath(string.Empty, item.ImagePath);
                    _fileService.Delete(oldPath);
                }

                string fileName = _fileService.GenerateUniqueName(vm.Photo.FileName);
                string folder = "uploads/deliverypayment";
                string fullPath = _fileService.GeneratePath(folder, fileName);

                await _fileService.UploadAsync(vm.Photo, fullPath);

                item.ImagePath = Path.Combine(folder, fileName).Replace("\\", "/");
            }

            item.Title = vm.Title.Trim();
            item.Description = vm.Description.Trim();
            item.Tab = vm.Tab;
            item.IsImageLeft = vm.IsImageLeft;
            item.ShowReadMore = vm.ShowReadMore;
            item.LinkText = string.IsNullOrWhiteSpace(vm.LinkText) ? null : vm.LinkText.Trim();
            item.LinkUrl = string.IsNullOrWhiteSpace(vm.LinkUrl) ? null : vm.LinkUrl.Trim();

            await _context.SaveChangesAsync();
        }

        public async Task DeleteItemAsync(int id)
        {
            var item = await _context.DeliveryPaymentItems
                .FirstOrDefaultAsync(x => x.Id == id)
                ?? throw new KeyNotFoundException("Delivery payment item not found.");

            if (!string.IsNullOrWhiteSpace(item.ImagePath))
            {
                string oldPath = _fileService.GeneratePath(string.Empty, item.ImagePath);
                _fileService.Delete(oldPath);
            }

            _context.DeliveryPaymentItems.Remove(item);
            await _context.SaveChangesAsync();
        }

        private async Task<DeliveryPaymentPage> EnsurePageExistsAsync()
        {
            var page = await _context.DeliveryPaymentPages.FirstOrDefaultAsync();

            if (page is not null)
                return page;

            page = new DeliveryPaymentPage
            {
                Title = "Çatdırılma və ödəniş"
            };

            await _context.DeliveryPaymentPages.AddAsync(page);
            await _context.SaveChangesAsync();

            return page;
        }

        private static DeliveryPaymentItemUIVM MapToUIItem(DeliveryPaymentItem item)
        {
            return new DeliveryPaymentItemUIVM
            {
                Title = item.Title,
                Description = item.Description,
                ImagePath = item.ImagePath,
                IsImageLeft = item.IsImageLeft,
                ShowReadMore = item.ShowReadMore,
                LinkText = item.LinkText,
                LinkUrl = item.LinkUrl
            };
        }
    }
}
