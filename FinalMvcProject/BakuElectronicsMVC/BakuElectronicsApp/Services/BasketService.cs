using BakuElectronicsApp.Data;
using BakuElectronicsApp.Services.Interfaces;
using BakuElectronicsApp.ViewModels.Basket;
using Microsoft.EntityFrameworkCore;

namespace BakuElectronicsApp.Services
{
    public class BasketService : IBasketService
    {
        private readonly AppDbContext _context;

        public BasketService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<BasketVM> GetBasketAsync(string userId)
        {
            var items = await _context.BasketItems
                .AsNoTracking()
                .Where(x => x.AppUserId == userId)
                .Include(x => x.Product)
                    .ThenInclude(x => x.Images)
                .OrderByDescending(x => x.CreateDate)
                .ToListAsync();

            var vmItems = items.Select(x => new BasketItemVM
            {
                ProductId = x.ProductId,
                ProductName = x.Product.Name,
                ProductSlug = x.Product.Slug,
                Image = x.Product.Images.FirstOrDefault(i => i.IsMain)?.ImagePath ?? string.Empty,
                Price = x.Product.Price,
                OldPrice = x.Product.OldPrice,
                Count = x.Count
            }).ToList();

            decimal totalAmount = vmItems.Sum(x => x.TotalPrice);

            decimal totalDiscount = vmItems.Sum(x =>
            {
                if (x.OldPrice.HasValue && x.OldPrice.Value > x.Price)
                    return (x.OldPrice.Value - x.Price) * x.Count;

                return 0;
            });

            return new BasketVM
            {
                Items = vmItems,
                TotalAmount = totalAmount,
                TotalDiscount = totalDiscount
            };
        }

        public async Task AddAsync(string userId, int productId)
        {
            var product = await _context.Products
                .FirstOrDefaultAsync(x => x.Id == productId && x.IsPublished)
                ?? throw new KeyNotFoundException("Product not found.");

            if (product.StockQuantity <= 0)
                throw new InvalidOperationException("Product is out of stock.");

            var basketItem = await _context.BasketItems
                .FirstOrDefaultAsync(x => x.AppUserId == userId && x.ProductId == productId);

            if (basketItem is null)
            {
                await _context.BasketItems.AddAsync(new Models.BasketItem
                {
                    AppUserId = userId,
                    ProductId = productId,
                    Count = 1
                });
            }
            else
            {
                if (basketItem.Count >= product.StockQuantity)
                    throw new InvalidOperationException("Maximum stock quantity reached.");

                basketItem.Count++;
            }

            await _context.SaveChangesAsync();
        }

        public async Task IncreaseAsync(string userId, int productId)
        {
            var basketItem = await _context.BasketItems
                .Include(x => x.Product)
                .FirstOrDefaultAsync(x => x.AppUserId == userId && x.ProductId == productId)
                ?? throw new KeyNotFoundException("Basket item not found.");

            if (basketItem.Count >= basketItem.Product.StockQuantity)
                throw new InvalidOperationException("Məhsul stok sayından artıq artırıla bilməz.");

            basketItem.Count++;
            await _context.SaveChangesAsync();
        }

        public async Task DecreaseAsync(string userId, int productId)
        {
            var basketItem = await _context.BasketItems
                .FirstOrDefaultAsync(x => x.AppUserId == userId && x.ProductId == productId)
                ?? throw new KeyNotFoundException("Basket item not found.");

            if (basketItem.Count <= 1)
            {
                _context.BasketItems.Remove(basketItem);
            }
            else
            {
                basketItem.Count--;
            }

            await _context.SaveChangesAsync();
        }

        public async Task RemoveAsync(string userId, int productId)
        {
            var basketItem = await _context.BasketItems
                .FirstOrDefaultAsync(x => x.AppUserId == userId && x.ProductId == productId);

            if (basketItem is null)
                return;

            _context.BasketItems.Remove(basketItem);
            await _context.SaveChangesAsync();
        }

        public async Task<int> GetCountAsync(string userId)
        {
            return await _context.BasketItems
                .Where(x => x.AppUserId == userId)
                .SumAsync(x => x.Count);
        }
    }
}
