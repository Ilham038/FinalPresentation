using AutoMapper;
using BakuElectronicsApp.Data;
using BakuElectronicsApp.Helpers.Extensions;
using BakuElectronicsApp.Models;
using BakuElectronicsApp.Services.Interfaces;
using BakuElectronicsApp.ViewModels.Common;
using BakuElectronicsApp.ViewModels.Products;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace BakuElectronicsApp.Services
{
    public class ProductService : IProductService
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;
        private readonly IFileService _fileService;
        private readonly IWishlistService _wishlistService;

        public ProductService(
            AppDbContext context,
            IMapper mapper,
            IFileService fileService,
            IWishlistService wishlistService)
        {
            _context = context;
            _mapper = mapper;
            _fileService = fileService;
            _wishlistService = wishlistService;
        }

        public async Task<IReadOnlyList<ProductVM>> GetAllAsync()
        {
            var entities = await _context.Products
                .AsNoTracking()
                .Include(x => x.Category)
                .Include(x => x.SubCategory)
                .Include(x => x.Images)
                .OrderByDescending(x => x.CreateDate)
                .ToListAsync();

            return _mapper.Map<IReadOnlyList<ProductVM>>(entities);
        }

        public async Task<ProductDetailVM> GetByIdAsync(int id, string? userId = null)
        {
            var entity = await BuildProductDetailQuery()
                .FirstOrDefaultAsync(x => x.Id == id)
                ?? throw new KeyNotFoundException("Product not found.");

            return await MapProductDetailAsync(entity, userId);
        }

        public async Task<ProductDetailVM> GetBySlugAsync(string slug, string? userId = null)
        {
            var entity = await BuildProductDetailQuery()
                .FirstOrDefaultAsync(x => x.Slug == slug)
                ?? throw new KeyNotFoundException("Product not found.");

            return await MapProductDetailAsync(entity, userId);
        }

        public async Task<ProductEditVM> GetEditModelAsync(int id)
        {
            var entity = await _context.Products
                .AsNoTracking()
                .Include(x => x.Images)
                .Include(x => x.Specifications)
                .FirstOrDefaultAsync(x => x.Id == id)
                ?? throw new KeyNotFoundException("Product not found.");

            ProductEditVM vm = _mapper.Map<ProductEditVM>(entity);
            vm.Categories = await GetCategorySelectItemsAsync();
            vm.SubCategories = await GetSubCategorySelectItemsAsync(entity.CategoryId);

            return vm;
        }

        public async Task<PaginatedResponse<ProductCardVM>> GetFilteredAsync(ProductFilterVM filter, string? userId = null)
        {
            IQueryable<Product> query = _context.Products
                .AsNoTracking()
                .Where(x => x.IsPublished)
                .Include(x => x.Images)
                .Include(x => x.Reviews)
                .Include(x => x.Category)
                .Include(x => x.SubCategory);

            if (filter.CategoryId.HasValue)
                query = query.Where(x => x.CategoryId == filter.CategoryId.Value);

            if (filter.SubCategoryId.HasValue)
                query = query.Where(x => x.SubCategoryId == filter.SubCategoryId.Value);

            if (!string.IsNullOrWhiteSpace(filter.SearchText))
            {
                string searchText = filter.SearchText.Trim().ToLower();
                query = query.Where(x => x.Name.ToLower().Contains(searchText));
            }

            if (filter.MinPrice.HasValue)
                query = query.Where(x => x.Price >= filter.MinPrice.Value);

            if (filter.MaxPrice.HasValue)
                query = query.Where(x => x.Price <= filter.MaxPrice.Value);

            if (filter.IsSpecialOffer.HasValue && filter.IsSpecialOffer.Value)
                query = query.Where(x => x.IsSpecialOffer && x.OldPrice.HasValue && x.OldPrice > x.Price);

            if (filter.IsPreOrder.HasValue && filter.IsPreOrder.Value)
                query = query.Where(x => x.IsPreOrder);

            query = filter.Sort switch
            {
                "discount" => query.OrderByDescending(x => (x.OldPrice ?? x.Price) - x.Price),
                "price-asc" => query.OrderBy(x => x.Price),
                "price-desc" => query.OrderByDescending(x => x.Price),
                _ => query.OrderByDescending(x => x.CreateDate)
            };

            int totalCount = await query.CountAsync();

            int page = filter.Page <= 0 ? 1 : filter.Page;
            int take = filter.Take <= 0 ? 12 : filter.Take;

            var entities = await query
                .Skip((page - 1) * take)
                .Take(take)
                .ToListAsync();

            var items = await MapProductCardsAsync(entities, userId);

            return new PaginatedResponse<ProductCardVM>
            {
                Items = items,
                CurrentPage = page,
                PageSize = take,
                TotalCount = totalCount,
                TotalPages = (int)Math.Ceiling(totalCount / (double)take)
            };
        }

        public async Task<IReadOnlyList<ProductCardVM>> GetBestSellerProductsAsync(string? userId = null)
        {
            var entities = await _context.Products
                .AsNoTracking()
                .Where(x => x.IsPublished && x.IsBestSeller)
                .Include(x => x.Images)
                .Include(x => x.Reviews)
                .OrderByDescending(x => x.CreateDate)
                .Take(12)
                .ToListAsync();

            return await MapProductCardsAsync(entities, userId);
        }

        public async Task<IReadOnlyList<ProductCardVM>> GetSpecialOfferProductsAsync(int? categoryId = null, string? userId = null)
        {
            IQueryable<Product> query = _context.Products
                .AsNoTracking()
                .Where(x => x.IsPublished && x.IsSpecialOffer && x.OldPrice.HasValue && x.OldPrice > x.Price)
                .Include(x => x.Images)
                .Include(x => x.Reviews);

            if (categoryId.HasValue)
                query = query.Where(x => x.CategoryId == categoryId.Value);

            var entities = await query
                .OrderByDescending(x => x.CreateDate)
                .Take(8)
                .ToListAsync();

            return await MapProductCardsAsync(entities, userId);
        }

        public async Task<IReadOnlyList<ProductCardVM>> GetPreOrderProductsAsync(string? userId = null)
        {
            var entities = await _context.Products
                .AsNoTracking()
                .Where(x => x.IsPublished && x.IsPreOrder)
                .Include(x => x.Images)
                .Include(x => x.Reviews)
                .OrderByDescending(x => x.CreateDate)
                .Take(2)
                .ToListAsync();

            return await MapProductCardsAsync(entities, userId);
        }

        public async Task<IReadOnlyList<ProductCardVM>> SearchAsync(string? searchText, string? userId = null)
        {
            IQueryable<Product> query = _context.Products
                .AsNoTracking()
                .Where(x => x.IsPublished)
                .Include(x => x.Images)
                .Include(x => x.Reviews);

            if (!string.IsNullOrWhiteSpace(searchText))
            {
                string text = searchText.Trim().ToLower();
                query = query.Where(x => x.Name.ToLower().Contains(text));
            }

            var entities = await query
                .OrderByDescending(x => x.CreateDate)
                .ToListAsync();

            return await MapProductCardsAsync(entities, userId);
        }

        public async Task CreateAsync(ProductCreateVM vm)
        {
            await ValidateProductAsync(vm.CategoryId, vm.SubCategoryId, vm.Name, null, vm.Price, vm.OldPrice);

            string slug = vm.Name.GenerateSlug();

            bool slugExists = await _context.Products.AnyAsync(x => x.Slug == slug);
            if (slugExists)
                slug = $"{slug}-{Guid.NewGuid().ToString()[..8]}";

            Product entity = new()
            {
                Name = vm.Name.Trim(),
                Slug = slug,
                Description = vm.Description.Trim(),
                Price = vm.Price,
                OldPrice = vm.OldPrice,
                StockQuantity = vm.StockQuantity,
                CategoryId = vm.CategoryId,
                SubCategoryId = vm.SubCategoryId,
                IsBestSeller = vm.IsBestSeller,
                IsSpecialOffer = vm.IsSpecialOffer,
                IsPreOrder = vm.IsPreOrder,
                IsPublished = vm.IsPublished
            };

            await _context.Products.AddAsync(entity);
            await _context.SaveChangesAsync();

            string mainImagePath = await SaveProductImageAsync(vm.MainPhoto, "uploads/products");

            await _context.ProductImages.AddAsync(new ProductImage
            {
                ProductId = entity.Id,
                ImagePath = mainImagePath,
                IsMain = true
            });

            if (vm.AdditionalPhotos is not null && vm.AdditionalPhotos.Any())
            {
                foreach (var photo in vm.AdditionalPhotos.Where(x => x is not null))
                {
                    string imagePath = await SaveProductImageAsync(photo, "uploads/products");

                    await _context.ProductImages.AddAsync(new ProductImage
                    {
                        ProductId = entity.Id,
                        ImagePath = imagePath,
                        IsMain = false
                    });
                }
            }

            if (vm.Specifications is not null && vm.Specifications.Any())
            {
                foreach (var spec in vm.Specifications
                             .Where(x => !string.IsNullOrWhiteSpace(x.Name) && !string.IsNullOrWhiteSpace(x.Value)))
                {
                    await _context.ProductSpecifications.AddAsync(new ProductSpecification
                    {
                        ProductId = entity.Id,
                        Name = spec.Name.Trim(),
                        Value = spec.Value.Trim()
                    });
                }
            }

            await _context.SaveChangesAsync();
        }

        public async Task EditAsync(ProductEditVM vm)
        {
            var entity = await _context.Products
                .Include(x => x.Images)
                .Include(x => x.Specifications)
                .FirstOrDefaultAsync(x => x.Id == vm.Id)
                ?? throw new KeyNotFoundException("Product not found.");

            await ValidateProductAsync(vm.CategoryId, vm.SubCategoryId, vm.Name, vm.Id, vm.Price, vm.OldPrice);

            string slug = vm.Name.GenerateSlug();

            bool slugExists = await _context.Products
                .AnyAsync(x => x.Id != vm.Id && x.Slug == slug);

            if (slugExists)
                slug = $"{slug}-{Guid.NewGuid().ToString()[..8]}";

            entity.Name = vm.Name.Trim();
            entity.Slug = slug;
            entity.Description = vm.Description.Trim();
            entity.Price = vm.Price;
            entity.OldPrice = vm.OldPrice;
            entity.StockQuantity = vm.StockQuantity;
            entity.CategoryId = vm.CategoryId;
            entity.SubCategoryId = vm.SubCategoryId;
            entity.IsBestSeller = vm.IsBestSeller;
            entity.IsSpecialOffer = vm.IsSpecialOffer;
            entity.IsPreOrder = vm.IsPreOrder;
            entity.IsPublished = vm.IsPublished;

            if (vm.MainPhoto is not null)
            {
                var existingMain = entity.Images.FirstOrDefault(x => x.IsMain);
                if (existingMain is not null)
                {
                    string oldPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", existingMain.ImagePath);
                    _fileService.Delete(oldPath);

                    string newPath = await SaveProductImageAsync(vm.MainPhoto, "uploads/products");
                    existingMain.ImagePath = newPath;
                }
            }

            if (vm.AdditionalPhotos is not null && vm.AdditionalPhotos.Any())
            {
                foreach (var photo in vm.AdditionalPhotos.Where(x => x is not null))
                {
                    string imagePath = await SaveProductImageAsync(photo, "uploads/products");

                    await _context.ProductImages.AddAsync(new ProductImage
                    {
                        ProductId = entity.Id,
                        ImagePath = imagePath,
                        IsMain = false
                    });
                }
            }

            var oldSpecs = entity.Specifications.ToList();
            if (oldSpecs.Any())
                _context.ProductSpecifications.RemoveRange(oldSpecs);

            if (vm.Specifications is not null && vm.Specifications.Any())
            {
                foreach (var spec in vm.Specifications
                             .Where(x => !string.IsNullOrWhiteSpace(x.Name) && !string.IsNullOrWhiteSpace(x.Value)))
                {
                    await _context.ProductSpecifications.AddAsync(new ProductSpecification
                    {
                        ProductId = entity.Id,
                        Name = spec.Name.Trim(),
                        Value = spec.Value.Trim()
                    });
                }
            }

            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _context.Products
                .Include(x => x.Images)
                .Include(x => x.Specifications)
                .Include(x => x.Reviews)
                .Include(x => x.WishlistItems)
                .Include(x => x.BasketItems)
                .FirstOrDefaultAsync(x => x.Id == id)
                ?? throw new KeyNotFoundException("Product not found.");

            foreach (var image in entity.Images)
            {
                string fullPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", image.ImagePath);
                _fileService.Delete(fullPath);
            }

            _context.Products.Remove(entity);
            await _context.SaveChangesAsync();
        }

        private IQueryable<Product> BuildProductDetailQuery()
        {
            return _context.Products
                .AsNoTracking()
                .Where(x => x.IsPublished)
                .Include(x => x.Category)
                .Include(x => x.SubCategory)
                .Include(x => x.Images)
                .Include(x => x.Specifications)
                .Include(x => x.Reviews)
                    .ThenInclude(x => x.AppUser);
        }

        private async Task<ProductDetailVM> MapProductDetailAsync(Product entity, string? userId)
        {
            ProductDetailVM vm = _mapper.Map<ProductDetailVM>(entity);

            if (!string.IsNullOrWhiteSpace(userId))
                vm.IsInWishlist = await _wishlistService.IsInWishlistAsync(userId, entity.Id);

            return vm;
        }

        private async Task<IReadOnlyList<ProductCardVM>> MapProductCardsAsync(List<Product> entities, string? userId)
        {
            var items = _mapper.Map<List<ProductCardVM>>(entities);

            if (string.IsNullOrWhiteSpace(userId))
                return items;

            var productIds = entities.Select(x => x.Id).ToList();

            var wishlistIds = await _context.WishlistItems
                .AsNoTracking()
                .Where(x => x.AppUserId == userId && productIds.Contains(x.ProductId))
                .Select(x => x.ProductId)
                .ToListAsync();

            foreach (var item in items)
                item.IsInWishlist = wishlistIds.Contains(item.Id);

            return items;
        }

        private async Task ValidateProductAsync(int categoryId, int subCategoryId, string name, int? productId, decimal price, decimal? oldPrice)
        {
            var categoryExists = await _context.Categories.AnyAsync(x => x.Id == categoryId);
            if (!categoryExists)
                throw new KeyNotFoundException("Category not found.");

            var subCategory = await _context.SubCategories
                .FirstOrDefaultAsync(x => x.Id == subCategoryId)
                ?? throw new KeyNotFoundException("Subcategory not found.");

            if (subCategory.CategoryId != categoryId)
                throw new InvalidOperationException("Selected subcategory does not belong to selected category.");

            bool nameExists = await _context.Products.AnyAsync(x =>
                x.Id != (productId ?? 0) &&
                x.Name.ToLower() == name.Trim().ToLower());

            if (nameExists)
                throw new InvalidOperationException("Product name already exists.");

            if (price <= 0)
                throw new InvalidOperationException("Price must be greater than zero.");

            if (oldPrice.HasValue && oldPrice.Value <= price)
                throw new InvalidOperationException("Old price must be greater than current price.");
        }

        private async Task<string> SaveProductImageAsync(IFormFile file, string folder)
        {
            string uniqueName = _fileService.GenerateUniqueName(file.FileName);
            string relativePath = Path.Combine(folder, uniqueName).Replace("\\", "/");
            string fullPath = _fileService.GeneratePath(folder, uniqueName);

            await _fileService.UploadAsync(file, fullPath);

            return relativePath;
        }

        private async Task<IEnumerable<SelectListItem>> GetCategorySelectItemsAsync()
        {
            return await _context.Categories
                .AsNoTracking()
                .OrderBy(x => x.Name)
                .Select(x => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem
                {
                    Value = x.Id.ToString(),
                    Text = x.Name
                })
                .ToListAsync();
        }

        private async Task<IEnumerable<SelectListItem>> GetSubCategorySelectItemsAsync(int? categoryId = null)
        {
            IQueryable<SubCategory> query = _context.SubCategories.AsNoTracking();

            if (categoryId.HasValue)
                query = query.Where(x => x.CategoryId == categoryId.Value);

            return await query
                .OrderBy(x => x.Name)
                .Select(x => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem
                {
                    Value = x.Id.ToString(),
                    Text = x.Name
                })
                .ToListAsync();
        }

        public async Task DeleteImageAsync(int imageId)
        {
            var image = await _context.ProductImages
                .FirstOrDefaultAsync(x => x.Id == imageId)
                ?? throw new KeyNotFoundException("Image not found.");

            if (image.IsMain)
                throw new InvalidOperationException("Main image cannot be deleted separately.");

            string fullPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", image.ImagePath);
            _fileService.Delete(fullPath);

            _context.ProductImages.Remove(image);
            await _context.SaveChangesAsync();
        }
    }
}
