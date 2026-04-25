using BakuElectronicsApp.Data;
using BakuElectronicsApp.Models;
using BakuElectronicsApp.Services.Interfaces;
using BakuElectronicsApp.ViewModels.Products;
using Microsoft.EntityFrameworkCore;

namespace BakuElectronicsApp.Services
{
    public class ProductReviewService : IProductReviewService
    {
        private readonly AppDbContext _context;

        public ProductReviewService(AppDbContext context)
        {
            _context = context;
        }

        public async Task CreateAsync(string userId, ProductReviewCreateVM vm)
        {
            bool productExists = await _context.Products
                .AnyAsync(x => x.Id == vm.ProductId && x.IsPublished);

            if (!productExists)
                throw new KeyNotFoundException("Product not found.");

            ProductReview review = new()
            {
                AppUserId = userId,
                ProductId = vm.ProductId,
                Rating = vm.Rating,
                Comment = vm.Comment.Trim(),
                IsApproved = true
            };

            await _context.ProductReviews.AddAsync(review);
            await _context.SaveChangesAsync();
        }
    }
}
