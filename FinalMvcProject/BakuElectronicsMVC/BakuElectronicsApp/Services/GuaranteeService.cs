using AutoMapper;
using BakuElectronicsApp.Data;
using BakuElectronicsApp.Models;
using BakuElectronicsApp.Services.Interfaces;
using BakuElectronicsApp.ViewModels.Guarantees;
using Microsoft.EntityFrameworkCore;

namespace BakuElectronicsApp.Services
{
    public class GuaranteeService : IGuaranteeService
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public GuaranteeService(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<IReadOnlyList<GuaranteePageVM>> GetAllAsync()
        {
            var data = await _context.GuaranteePages
                .AsNoTracking()
                .OrderByDescending(x => x.Id)
                .ToListAsync();

            return _mapper.Map<List<GuaranteePageVM>>(data);
        }

        public async Task<bool> ExistsAsync()
        {
            return await _context.GuaranteePages.AnyAsync();
        }

        public async Task<GuaranteePageDetailVM> GetByIdAsync(int id)
        {
            var entity = await _context.GuaranteePages
                .AsNoTracking()
                .Include(x => x.Items)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (entity is null)
                throw new KeyNotFoundException("Guarantee page not found.");

            return new GuaranteePageDetailVM
            {
                Id = entity.Id,
                Title = entity.Title,
                CreateDate = entity.CreateDate,
                Items = entity.Items
                    .OrderBy(x => x.Order)
                    .ThenBy(x => x.Id)
                    .Select(x => new GuaranteeItemVM
                    {
                        Id = x.Id,
                        Title = x.Title,
                        Order = x.Order
                    })
                    .ToList()
            };
        }

        public async Task<GuaranteePageEditVM> GetEditByIdAsync(int id)
        {
            var entity = await _context.GuaranteePages
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id);

            if (entity is null)
                throw new KeyNotFoundException("Guarantee page not found.");

            return _mapper.Map<GuaranteePageEditVM>(entity);
        }

        public async Task<GuaranteeUIVM?> GetUIAsync()
        {
            var entity = await _context.GuaranteePages
                .AsNoTracking()
                .Include(x => x.Items)
                .OrderByDescending(x => x.Id)
                .FirstOrDefaultAsync();

            if (entity is null)
                return null;

            return new GuaranteeUIVM
            {
                Title = entity.Title,
                Items = entity.Items
                    .OrderBy(x => x.Order)
                    .ThenBy(x => x.Id)
                    .Select(x => new GuaranteeAccordionItemUIVM
                    {
                        Title = x.Title,
                        Content = x.Content
                    })
                    .ToList()
            };
        }

        public async Task CreateAsync(GuaranteePageCreateVM model)
        {
            bool exists = await _context.GuaranteePages.AnyAsync();
            if (exists)
                throw new InvalidOperationException("Guarantee page already exists.");

            GuaranteePage entity = new()
            {
                Title = model.Title.Trim()
            };

            await _context.GuaranteePages.AddAsync(entity);
            await _context.SaveChangesAsync();
        }

        public async Task EditAsync(GuaranteePageEditVM model)
        {
            var entity = await _context.GuaranteePages
                .FirstOrDefaultAsync(x => x.Id == model.Id);

            if (entity is null)
                throw new KeyNotFoundException("Guarantee page not found.");

            entity.Title = model.Title.Trim();
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _context.GuaranteePages
                .Include(x => x.Items)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (entity is null)
                throw new KeyNotFoundException("Guarantee page not found.");

            _context.GuaranteeItems.RemoveRange(entity.Items);
            _context.GuaranteePages.Remove(entity);

            await _context.SaveChangesAsync();
        }

        public async Task CreateItemAsync(GuaranteeItemCreateVM model)
        {
            bool parentExists = await _context.GuaranteePages
                .AnyAsync(x => x.Id == model.GuaranteePageId);

            if (!parentExists)
                throw new KeyNotFoundException("Guarantee page not found.");

            GuaranteeItem entity = new()
            {
                GuaranteePageId = model.GuaranteePageId,
                Title = model.Title.Trim(),
                Content = model.Content.Trim(),
                Order = model.Order
            };

            await _context.GuaranteeItems.AddAsync(entity);
            await _context.SaveChangesAsync();
        }

        public async Task<GuaranteeItemEditVM> GetItemEditByIdAsync(int id)
        {
            var entity = await _context.GuaranteeItems
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id);

            if (entity is null)
                throw new KeyNotFoundException("Guarantee item not found.");

            return _mapper.Map<GuaranteeItemEditVM>(entity);
        }

        public async Task EditItemAsync(GuaranteeItemEditVM model)
        {
            var entity = await _context.GuaranteeItems
                .FirstOrDefaultAsync(x => x.Id == model.Id);

            if (entity is null)
                throw new KeyNotFoundException("Guarantee item not found.");

            entity.Title = model.Title.Trim();
            entity.Content = model.Content.Trim();
            entity.Order = model.Order;

            await _context.SaveChangesAsync();
        }

        public async Task DeleteItemAsync(int id)
        {
            var entity = await _context.GuaranteeItems
                .FirstOrDefaultAsync(x => x.Id == id);

            if (entity is null)
                throw new KeyNotFoundException("Guarantee item not found.");

            _context.GuaranteeItems.Remove(entity);
            await _context.SaveChangesAsync();
        }
    }
}
