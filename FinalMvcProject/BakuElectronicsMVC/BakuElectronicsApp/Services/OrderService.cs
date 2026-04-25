using BakuElectronicsApp.Data;
using BakuElectronicsApp.Helpers.Constants;
using BakuElectronicsApp.Models;
using BakuElectronicsApp.Services.Interfaces;
using BakuElectronicsApp.ViewModels.Orders;
using Microsoft.EntityFrameworkCore;

namespace BakuElectronicsApp.Services
{
    public class OrderService : IOrderService
    {
        private readonly AppDbContext _context;

        public OrderService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<CheckoutSummaryVM> GetCheckoutSummaryAsync(string userId)
        {
            var basketItems = await _context.BasketItems
                .AsNoTracking()
                .Where(x => x.AppUserId == userId)
                .Include(x => x.Product)
                    .ThenInclude(x => x.Images)
                .OrderByDescending(x => x.CreateDate)
                .ToListAsync();

            var items = basketItems.Select(x => new CheckoutItemVM
            {
                ProductId = x.ProductId,
                ProductName = x.Product.Name,
                ProductImage = x.Product.Images.FirstOrDefault(i => i.IsMain)?.ImagePath ?? string.Empty,
                Price = x.Product.Price,
                OldPrice = x.Product.OldPrice,
                Count = x.Count,
                TotalPrice = x.Product.Price * x.Count
            }).ToList();

            decimal totalAmount = items.Sum(x => x.TotalPrice);

            decimal totalDiscount = items.Sum(x =>
            {
                if (x.OldPrice.HasValue && x.OldPrice.Value > x.Price)
                    return (x.OldPrice.Value - x.Price) * x.Count;

                return 0;
            });

            return new CheckoutSummaryVM
            {
                Items = items,
                TotalAmount = totalAmount,
                TotalDiscount = totalDiscount
            };
        }

        public async Task<int> CreateOrderAsync(string userId, CheckoutCreateVM vm, bool clearBasket = true)
        {
            var basketItems = await _context.BasketItems
                .Where(x => x.AppUserId == userId)
                .Include(x => x.Product)
                    .ThenInclude(x => x.Images)
                .ToListAsync();

            if (!basketItems.Any())
                throw new InvalidOperationException("Basket is empty.");

            foreach (var basketItem in basketItems)
            {
                if (!basketItem.Product.IsPublished)
                    throw new InvalidOperationException($"Product '{basketItem.Product.Name}' is unavailable.");

                if (basketItem.Product.StockQuantity < basketItem.Count)
                    throw new InvalidOperationException($"Not enough stock for '{basketItem.Product.Name}'.");
            }

            decimal totalAmount = basketItems.Sum(x => x.Product.Price * x.Count);

            decimal totalDiscount = basketItems.Sum(x =>
            {
                if (x.Product.OldPrice.HasValue && x.Product.OldPrice.Value > x.Product.Price)
                    return (x.Product.OldPrice.Value - x.Product.Price) * x.Count;

                return 0;
            });

            Order order = new()
            {
                AppUserId = userId,
                FullName = vm.FullName.Trim(),
                Email = vm.Email.Trim(),
                PhoneNumber = vm.PhoneNumber.Trim(),
                Address = vm.Address.Trim(),
                TotalAmount = totalAmount,
                TotalDiscount = totalDiscount,
                Status = OrderStatus.Pending
            };

            await _context.Orders.AddAsync(order);
            await _context.SaveChangesAsync();

            foreach (var basketItem in basketItems)
            {
                OrderItem orderItem = new()
                {
                    OrderId = order.Id,
                    ProductId = basketItem.ProductId,
                    ProductName = basketItem.Product.Name,
                    ProductImage = basketItem.Product.Images.FirstOrDefault(i => i.IsMain)?.ImagePath ?? string.Empty,
                    Price = basketItem.Product.Price,
                    OldPrice = basketItem.Product.OldPrice,
                    Count = basketItem.Count,
                    TotalPrice = basketItem.Product.Price * basketItem.Count
                };

                await _context.OrderItems.AddAsync(orderItem);
            }

            if (clearBasket)
            {
                _context.BasketItems.RemoveRange(basketItems);
            }

            await _context.SaveChangesAsync();

            return order.Id;
        }

        public async Task<bool> HasUserPurchasedProductAsync(string userId, int productId)
        {
            return await _context.OrderItems
                .AsNoTracking()
                .AnyAsync(x =>
                    x.ProductId == productId &&
                    x.Order.AppUserId == userId &&
                   (x.Order.Status == OrderStatus.Paid || x.Order.Status == OrderStatus.Pending));
        }

        public async Task<IReadOnlyList<OrderVM>> GetAllOrdersAsync()
        {
            return await _context.Orders
                .AsNoTracking()
                .Include(x => x.OrderItems)
                .OrderByDescending(x => x.CreateDate)
                .Select(x => new OrderVM
                {
                    Id = x.Id,
                    FullName = x.FullName,
                    Email = x.Email,
                    PhoneNumber = x.PhoneNumber,
                    TotalAmount = x.TotalAmount,
                    TotalDiscount = x.TotalDiscount,
                    Status = x.Status,
                    ItemCount = x.OrderItems.Count,
                    CreateDate = x.CreateDate
                })
                .ToListAsync();
        }

        public async Task<OrderDetailVM> GetOrderByIdAsync(int id)
        {
            var order = await _context.Orders
                .AsNoTracking()
                .Include(x => x.OrderItems)
                .FirstOrDefaultAsync(x => x.Id == id)
                ?? throw new KeyNotFoundException("Order not found.");

            return new OrderDetailVM
            {
                Id = order.Id,
                FullName = order.FullName,
                Email = order.Email,
                PhoneNumber = order.PhoneNumber,
                Address = order.Address,
                TotalAmount = order.TotalAmount,
                TotalDiscount = order.TotalDiscount,
                Status = order.Status,
                CreateDate = order.CreateDate,
                Items = order.OrderItems.Select(x => new OrderItemDetailVM
                {
                    ProductName = x.ProductName,
                    ProductImage = x.ProductImage,
                    Price = x.Price,
                    OldPrice = x.OldPrice,
                    Count = x.Count,
                    TotalPrice = x.TotalPrice
                }).ToList()
            };
        }

        public async Task ChangeStatusAsync(int id, OrderStatus status)
        {
            var order = await _context.Orders
                .FirstOrDefaultAsync(x => x.Id == id)
                ?? throw new KeyNotFoundException("Order not found.");

            order.Status = status;
            await _context.SaveChangesAsync();
        }

        public async Task<OrderDetailVM> GetOrderForPaymentAsync(int orderId)
        {
            var order = await _context.Orders
                .AsNoTracking()
                .Include(x => x.OrderItems)
                .FirstOrDefaultAsync(x => x.Id == orderId)
                ?? throw new KeyNotFoundException("Order not found.");

            return new OrderDetailVM
            {
                Id = order.Id,
                FullName = order.FullName,
                Email = order.Email,
                PhoneNumber = order.PhoneNumber,
                Address = order.Address,
                TotalAmount = order.TotalAmount,
                TotalDiscount = order.TotalDiscount,
                Status = order.Status,
                CreateDate = order.CreateDate,
                Items = order.OrderItems.Select(x => new OrderItemDetailVM
                {
                    ProductName = x.ProductName,
                    ProductImage = x.ProductImage,
                    Price = x.Price,
                    OldPrice = x.OldPrice,
                    Count = x.Count,
                    TotalPrice = x.TotalPrice
                }).ToList()
            };
        }

        public async Task MarkAsPaidAsync(int orderId)
        {
            var order = await _context.Orders
                .Include(x => x.OrderItems)
                .FirstOrDefaultAsync(x => x.Id == orderId)
                ?? throw new KeyNotFoundException("Order not found.");

            if (order.Status == OrderStatus.Paid)
                return;

            foreach (var item in order.OrderItems)
            {
                var product = await _context.Products.FirstOrDefaultAsync(x => x.Id == item.ProductId);

                if (product is null)
                    continue;

                if (product.StockQuantity < item.Count)
                    throw new InvalidOperationException($"Not enough stock for '{item.ProductName}'.");

                product.StockQuantity -= item.Count;
            }

            order.Status = OrderStatus.Paid;
            await _context.SaveChangesAsync();
        }

        public async Task<IReadOnlyList<OrderHistoryItemVM>> GetUserOrdersAsync(string userId)
        {
            return await _context.Orders
                .AsNoTracking()
                .Where(x => x.AppUserId == userId)
                .Include(x => x.OrderItems)
                .OrderByDescending(x => x.CreateDate)
                .Select(x => new OrderHistoryItemVM
                {
                    Id = x.Id,
                    CreateDate = x.CreateDate,
                    TotalAmount = x.TotalAmount,
                    TotalDiscount = x.TotalDiscount,
                    ItemCount = x.OrderItems.Count,
                    Status = x.Status
                })
                .ToListAsync();
        }

        public async Task<OrderHistoryDetailVM> GetUserOrderDetailAsync(string userId, int orderId)
        {
            var order = await _context.Orders
                .AsNoTracking()
                .Include(x => x.OrderItems)
                .FirstOrDefaultAsync(x => x.Id == orderId && x.AppUserId == userId)
                ?? throw new KeyNotFoundException("Order not found.");

            return new OrderHistoryDetailVM
            {
                Id = order.Id,
                CreateDate = order.CreateDate,
                FullName = order.FullName,
                Email = order.Email,
                PhoneNumber = order.PhoneNumber,
                Address = order.Address,
                TotalAmount = order.TotalAmount,
                TotalDiscount = order.TotalDiscount,
                Status = order.Status,
                Items = order.OrderItems.Select(x => new OrderItemDetailVM
                {
                    ProductName = x.ProductName,
                    ProductImage = x.ProductImage,
                    Price = x.Price,
                    OldPrice = x.OldPrice,
                    Count = x.Count,
                    TotalPrice = x.TotalPrice
                }).ToList()
            };
        }
    }
}
