using AutoMapper;
using BakuElectronicsApp.Data;
using BakuElectronicsApp.Models;
using BakuElectronicsApp.Services.Interfaces;
using BakuElectronicsApp.ViewModels.Shops;
using Microsoft.EntityFrameworkCore;

namespace BakuElectronicsApp.Services
{
    public class ShopService : IShopService
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public ShopService(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<IReadOnlyList<ShopVM>> GetAllAsync()
        {
            var data = await _context.Shops
                .AsNoTracking()
                .OrderBy(x => x.Region)
                .ThenBy(x => x.Name)
                .ToListAsync();

            return _mapper.Map<List<ShopVM>>(data);
        }

        public async Task<ShopDetailVM> GetByIdAsync(int id)
        {
            var entity = await _context.Shops
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id);

            if (entity is null)
                throw new KeyNotFoundException("Shop not found.");

            return _mapper.Map<ShopDetailVM>(entity);
        }

        public async Task<ShopEditVM> GetEditByIdAsync(int id)
        {
            var entity = await _context.Shops
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id);

            if (entity is null)
                throw new KeyNotFoundException("Shop not found.");

            return _mapper.Map<ShopEditVM>(entity);
        }

        public async Task CreateAsync(ShopCreateVM model)
        {
            string normalizedRegion = NormalizeRegion(model.Region);
            string normalizedPhone = NormalizePhone(model.PhoneNumber);
            string normalizedMapUrl = model.MapUrl.Trim();

            ValidatePhone(normalizedPhone);
            ValidateMapUrl(normalizedMapUrl);

            Shop entity = new()
            {
                Name = model.Name.Trim(),
                Region = normalizedRegion,
                Address = model.Address.Trim(),
                PhoneNumber = normalizedPhone,
                WorkingHours = model.WorkingHours.Trim(),
                MapUrl = normalizedMapUrl
            };

            await _context.Shops.AddAsync(entity);
            await _context.SaveChangesAsync();
        }

        public async Task EditAsync(ShopEditVM model)
        {
            var entity = await _context.Shops
                .FirstOrDefaultAsync(x => x.Id == model.Id);

            if (entity is null)
                throw new KeyNotFoundException("Shop not found.");

            string normalizedRegion = NormalizeRegion(model.Region);
            string normalizedPhone = NormalizePhone(model.PhoneNumber);
            string normalizedMapUrl = model.MapUrl.Trim();

            ValidatePhone(normalizedPhone);
            ValidateMapUrl(normalizedMapUrl);

            entity.Name = model.Name.Trim();
            entity.Region = normalizedRegion;
            entity.Address = model.Address.Trim();
            entity.PhoneNumber = normalizedPhone;
            entity.WorkingHours = model.WorkingHours.Trim();
            entity.MapUrl = normalizedMapUrl;

            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _context.Shops
                .FirstOrDefaultAsync(x => x.Id == id);

            if (entity is null)
                throw new KeyNotFoundException("Shop not found.");

            _context.Shops.Remove(entity);
            await _context.SaveChangesAsync();
        }

        public async Task<ShopsPageVM> GetShopsPageDataAsync(string? region)
        {
            string selectedRegion = NormalizeRegionFilter(region);

            var query = _context.Shops
                .AsNoTracking()
                .AsQueryable();

            if (selectedRegion != "all")
                query = query.Where(x => x.Region == selectedRegion);

            var shops = await query
                .OrderBy(x => x.Region)
                .ThenBy(x => x.Name)
                .Select(x => new ShopUIVM
                {
                    Id = x.Id,
                    Name = x.Name,
                    Region = x.Region,
                    Address = x.Address,
                    PhoneNumber = x.PhoneNumber,
                    WorkingHours = x.WorkingHours,
                    MapUrl = x.MapUrl
                })
                .ToListAsync();

            var regions = await _context.Shops
                .AsNoTracking()
                .Select(x => x.Region)
                .Distinct()
                .OrderBy(x => x)
                .ToListAsync();

            return new ShopsPageVM
            {
                SelectedRegion = selectedRegion,
                Regions = BuildRegionList(regions),
                Shops = shops
            };
        }

        public async Task<ShopMapPageVM> GetShopMapPageDataAsync(int? id, string? region)
        {
            string selectedRegion = NormalizeRegionFilter(region);

            var regions = await _context.Shops
                .AsNoTracking()
                .Select(x => x.Region)
                .Distinct()
                .OrderBy(x => x)
                .ToListAsync();

            string mapUrl = string.Empty;

            if (selectedRegion != "all")
            {
                mapUrl = await _context.Shops
                    .AsNoTracking()
                    .Where(x => x.Region == selectedRegion)
                    .OrderBy(x => x.Name)
                    .Select(x => x.MapUrl)
                    .FirstOrDefaultAsync()
                    ?? string.Empty;
            }
            else if (id.HasValue)
            {
                mapUrl = await _context.Shops
                    .AsNoTracking()
                    .Where(x => x.Id == id.Value)
                    .Select(x => x.MapUrl)
                    .FirstOrDefaultAsync()
                    ?? string.Empty;

                if (!string.IsNullOrWhiteSpace(mapUrl))
                {
                    selectedRegion = await _context.Shops
                        .AsNoTracking()
                        .Where(x => x.Id == id.Value)
                        .Select(x => x.Region)
                        .FirstOrDefaultAsync()
                        ?? selectedRegion;
                }
            }
            else
            {
                mapUrl = await _context.Shops
                    .AsNoTracking()
                    .OrderBy(x => x.Id)
                    .Select(x => x.MapUrl)
                    .FirstOrDefaultAsync()
                    ?? string.Empty;
            }

            return new ShopMapPageVM
            {
                SelectedRegion = selectedRegion,
                Regions = BuildRegionList(regions),
                MapUrl = mapUrl
            };
        }

        private static string NormalizeRegion(string region)
        {
            if (string.IsNullOrWhiteSpace(region))
                throw new InvalidOperationException("Region is required.");

            return region.Trim().ToLower();
        }

        private static string NormalizeRegionFilter(string? region)
        {
            if (string.IsNullOrWhiteSpace(region))
                return "all";

            return region.Trim().ToLower();
        }

        private static string NormalizePhone(string phoneNumber)
        {
            if (string.IsNullOrWhiteSpace(phoneNumber))
                throw new InvalidOperationException("Phone number is required.");

            return phoneNumber.Trim();
        }

        private static void ValidatePhone(string phoneNumber)
        {
            if (!System.Text.RegularExpressions.Regex.IsMatch(phoneNumber, @"^\+?[0-9\s\-\(\)]+$"))
                throw new InvalidOperationException("Phone number format is invalid.");
        }

        private static void ValidateMapUrl(string mapUrl)
        {
            if (!Uri.TryCreate(mapUrl, UriKind.Absolute, out _))
                throw new InvalidOperationException("Map url format is invalid.");
        }

        private static IReadOnlyList<ShopRegionVM> BuildRegionList(IReadOnlyList<string> regions)
        {
            List<ShopRegionVM> data = new()
            {
                new ShopRegionVM
                {
                    Value = "all",
                    Label = "Hamısı"
                }
            };

            data.AddRange(regions.Select(x => new ShopRegionVM
            {
                Value = x,
                Label = CapitalizeRegion(x)
            }));

            return data;
        }

        private static string CapitalizeRegion(string region)
        {
            if (string.IsNullOrWhiteSpace(region))
                return region;

            return char.ToUpper(region[0]) + region[1..];
        }
    }
}
