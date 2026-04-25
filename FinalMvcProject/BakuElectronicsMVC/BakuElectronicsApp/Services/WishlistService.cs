using AutoMapper;
using BakuElectronicsApp.Data;
using BakuElectronicsApp.Services.Interfaces;
using BakuElectronicsApp.ViewModels.Products;
using BakuElectronicsApp.ViewModels.Wishlists;
using Microsoft.EntityFrameworkCore;

namespace BakuElectronicsApp.Services
{
    public class WishlistService : IWishlistService
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public WishlistService(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<WishlistVM> GetAllAsync(string userId)
        {
            var items = await _context.WishlistItems
                .AsNoTracking()
                .Where(x => x.AppUserId == userId)
                .Include(x => x.Product)
                    .ThenInclude(x => x.Images)
                .Include(x => x.Product)
                    .ThenInclude(x => x.Reviews)
                .OrderByDescending(x => x.CreateDate)
                .ToListAsync();

            List<ProductCardVM> products = items
                .Select(x =>
                {
                    var vm = _mapper.Map<ProductCardVM>(x.Product);
                    vm.IsInWishlist = true;
                    return vm;
                })
                .ToList();

            return new WishlistVM
            {
                Items = products
            };
        }

        public async Task AddAsync(string userId, int productId)
        {
            bool productExists = await _context.Products
                .AnyAsync(x => x.Id == productId && x.IsPublished);

            if (!productExists)
                throw new KeyNotFoundException("Product not found.");

            bool exists = await _context.WishlistItems
                .AnyAsync(x => x.AppUserId == userId && x.ProductId == productId);

            if (exists)
                return;

            await _context.WishlistItems.AddAsync(new Models.WishlistItem
            {
                AppUserId = userId,
                ProductId = productId
            });

            await _context.SaveChangesAsync();
        }

        public async Task RemoveAsync(string userId, int productId)
        {
            var entity = await _context.WishlistItems
                .FirstOrDefaultAsync(x => x.AppUserId == userId && x.ProductId == productId);

            if (entity is null)
                return;

            _context.WishlistItems.Remove(entity);
            await _context.SaveChangesAsync();
        }

        public async Task ToggleAsync(string userId, int productId)
        {
            var entity = await _context.WishlistItems
                .FirstOrDefaultAsync(x => x.AppUserId == userId && x.ProductId == productId);

            if (entity is null)
            {
                await AddAsync(userId, productId);
                return;
            }

            _context.WishlistItems.Remove(entity);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> IsInWishlistAsync(string userId, int productId)
        {
            return await _context.WishlistItems
                .AnyAsync(x => x.AppUserId == userId && x.ProductId == productId);
        }

        public async Task<int> GetCountAsync(string userId)
        {
            return await _context.WishlistItems
                .CountAsync(x => x.AppUserId == userId);
        }
    }
}
