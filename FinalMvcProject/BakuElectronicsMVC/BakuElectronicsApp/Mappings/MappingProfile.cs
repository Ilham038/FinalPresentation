using AutoMapper;
using BakuElectronicsApp.Models;
using BakuElectronicsApp.ViewModels.About;
using BakuElectronicsApp.ViewModels.Brands;
using BakuElectronicsApp.ViewModels.BuyerProtections;
using BakuElectronicsApp.ViewModels.Campaigns;
using BakuElectronicsApp.ViewModels.Categories;
using BakuElectronicsApp.ViewModels.CorporateSales;
using BakuElectronicsApp.ViewModels.CustomerCards;
using BakuElectronicsApp.ViewModels.DeliveryPayments;
using BakuElectronicsApp.ViewModels.Guarantees;
using BakuElectronicsApp.ViewModels.InfoCards;
using BakuElectronicsApp.ViewModels.Installments;
using BakuElectronicsApp.ViewModels.News;
using BakuElectronicsApp.ViewModels.Partners;
using BakuElectronicsApp.ViewModels.Products;
using BakuElectronicsApp.ViewModels.Shops;
using BakuElectronicsApp.ViewModels.Sliders;
using BakuElectronicsApp.ViewModels.SubCategories;
using BakuElectronicsApp.ViewModels.Subscribers;
using BakuElectronicsApp.ViewModels.YoutubeReviews;

namespace BakuElectronicsApp.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Slider
            CreateMap<Slider, SliderVM>();
            CreateMap<Slider, SliderDetailVM>();
            CreateMap<Slider, SliderEditVM>()
                .ForMember(d => d.ExistingImage, opt => opt.MapFrom(s => s.Img));
            CreateMap<Slider, SliderUIVM>()
                .ForMember(d => d.RedirectUrl, opt => opt.MapFrom(s => (string?)null))
                .ForMember(d => d.Title, opt => opt.MapFrom(s => (string?)null));

            // InfoCard
            CreateMap<InfoCard, InfoCardVM>();
            CreateMap<InfoCard, InfoCardUIVM>();
            CreateMap<InfoCard, InfoCardEditVM>()
                .ForMember(d => d.ExistingIconPath, opt => opt.MapFrom(s => s.IconPath));

            // Brand
            CreateMap<Brand, BrandVM>();
            CreateMap<Brand, BrandUIVM>();
            CreateMap<Brand, BrandEditVM>()
                .ForMember(d => d.ExistingLogoPath, opt => opt.MapFrom(s => s.LogoPath));

            // News
            CreateMap<Models.News, NewsVM>();
            CreateMap<Models.News, NewsDetailVM>();
            CreateMap<Models.News, NewsEditVM>()
                .ForMember(d => d.ExistingImage, opt => opt.MapFrom(s => s.CoverImage))
                .ForMember(d => d.OldPath, opt => opt.MapFrom(s => s.CoverImage));
            CreateMap<Models.News, NewsCardVM>();
            CreateMap<Models.News, NewsClientDetailVM>();

            // YoutubeReview
            CreateMap<YoutubeReview, YoutubeReviewUIVM>();
            CreateMap<YoutubeReview, YoutubeReviewVM>();
            CreateMap<YoutubeReview, YoutubeReviewDetailVM>();
            CreateMap<YoutubeReview, YoutubeReviewEditVM>()
                .ForMember(d => d.ExistingThumbnail, opt => opt.MapFrom(s => s.ThumbnailPath));

            // About
            CreateMap<About, AboutUIVM>();
            CreateMap<About, AboutEditVM>()
                .ForMember(d => d.ExistingImage, opt => opt.MapFrom(s => s.BannerImage));

            // Compaign
            CreateMap<Campaign, CampaignVM>()
                .ForMember(d => d.IsExpired, opt => opt.MapFrom(s => s.EndDate <= DateTime.Now));
            CreateMap<Campaign, CampaignDetailVM>()
                .ForMember(d => d.IsExpired, opt => opt.MapFrom(s => s.EndDate <= DateTime.Now));
            CreateMap<Campaign, CampaignEditVM>()
                .ForMember(d => d.ExistingImage, opt => opt.MapFrom(s => s.Image));
            CreateMap<Campaign, CampaignUIVM>();

            // CorporateSales
            CreateMap<CorporateSales, CorporateSalesVM>()
                .ForMember(d => d.PhoneCount, opt => opt.MapFrom(s => s.Phones.Count))
                .ForMember(d => d.EmailCount, opt => opt.MapFrom(s => s.Emails.Count));
            CreateMap<CorporateSales, CorporateSalesEditVM>()
                .ForMember(d => d.ExistingImage, opt => opt.MapFrom(s => s.BannerImage));
            CreateMap<CorporateSales, CorporateSalesPhoneVM>();
            CreateMap<CorporateSales, CorporateSalesEmailVM>();
            CreateMap<CorporateSalesPhone, CorporateSalesPhoneVM>();
            CreateMap<CorporateSalesEmail, CorporateSalesEmailVM>();

            // DelivaryPayment
            CreateMap<DeliveryPaymentPage, DeliveryPaymentPageEditVM>();
            CreateMap<DeliveryPaymentItem, DeliveryPaymentItemEditVM>()
                .ForMember(d => d.ExistingImage, opt => opt.MapFrom(s => s.ImagePath));

            // Shops
            CreateMap<Shop, ShopVM>();
            CreateMap<Shop, ShopEditVM>();
            CreateMap<Shop, ShopDetailVM>();
            CreateMap<Shop, ShopUIVM>();

            // Partners
            CreateMap<Partner, PartnerVM>();
            CreateMap<Partner, PartnerDetailVM>();
            CreateMap<Partner, PartnerEditVM>()
                .ForMember(d => d.ExistingImage, opt => opt.MapFrom(s => s.Logo));
            CreateMap<Partner, PartnerUIVM>();

            // BuyerProtection
            CreateMap<BuyerProtection, BuyerProtectionVM>();
            CreateMap<BuyerProtection, BuyerProtectionDetailVM>();
            CreateMap<BuyerProtection, BuyerProtectionEditVM>()
                .ForMember(d => d.ExistingImage, opt => opt.MapFrom(s => s.BannerImage));
            CreateMap<BuyerProtection, BuyerProtectionUIVM>();

            // CustomerCard
            CreateMap<CustomerCard, CustomerCardVM>();
            CreateMap<CustomerCard, CustomerCardDetailVM>();
            CreateMap<CustomerCard, CustomerCardEditVM>()
                .ForMember(d => d.ExistingIcon, opt => opt.MapFrom(s => s.FeatureIcon));

            // Guarantee
            CreateMap<GuaranteePage, GuaranteePageVM>();
            CreateMap<GuaranteePage, GuaranteePageEditVM>();
            CreateMap<GuaranteeItem, GuaranteeItemVM>();
            CreateMap<GuaranteeItem, GuaranteeItemEditVM>();

            // Installment
            CreateMap<Installment, InstallmentVM>();
            CreateMap<Installment, InstallmentDetailVM>();
            CreateMap<Installment, InstallmentUIVM>();

            // Subscriber
            CreateMap<Subscriber, SubscriberVM>();
            CreateMap<Subscriber, SubscriberDetailVM>();

            // Category
            CreateMap<Category, CategoryVM>()
                .ForMember(d => d.SubCategoryCount, opt => opt.MapFrom(s => s.SubCategories.Count));

            CreateMap<Category, CategoryDetailVM>()
                .ForMember(d => d.SubCategories, opt => opt.MapFrom(s => s.SubCategories.Select(x => x.Name).ToList()));

            CreateMap<Category, CategoryEditVM>();

            CreateMap<Category, CategoryUIVM>();

            // SubCategory
            CreateMap<SubCategory, SubCategoryVM>()
                .ForMember(d => d.CategoryName, opt => opt.MapFrom(s => s.Category.Name))
                .ForMember(d => d.ProductCount, opt => opt.MapFrom(s => s.Products.Count));

            CreateMap<SubCategory, SubCategoryDetailVM>()
                .ForMember(d => d.CategoryName, opt => opt.MapFrom(s => s.Category.Name));

            CreateMap<SubCategory, SubCategoryEditVM>();

            CreateMap<SubCategory, SubCategoryLinkVM>();

            // Product
            CreateMap<ProductImage, ProductImageItemVM>();
            CreateMap<ProductSpecification, ProductSpecificationItemVM>();

            CreateMap<ProductReview, ProductReviewItemVM>()
                .ForMember(d => d.UserFullName, opt => opt.MapFrom(s => s.AppUser.FullName));

            CreateMap<Product, ProductVM>()
                .ForMember(d => d.MainImage, opt => opt.MapFrom(s => s.Images.FirstOrDefault(x => x.IsMain) != null
                    ? s.Images.FirstOrDefault(x => x.IsMain)!.ImagePath
                    : string.Empty))
                .ForMember(d => d.CategoryName, opt => opt.MapFrom(s => s.Category.Name))
                .ForMember(d => d.SubCategoryName, opt => opt.MapFrom(s => s.SubCategory.Name));

            CreateMap<Product, ProductEditVM>()
                .ForMember(d => d.ExistingMainImage, opt => opt.MapFrom(s => s.Images.FirstOrDefault(x => x.IsMain) != null
                    ? s.Images.FirstOrDefault(x => x.IsMain)!.ImagePath
                    : string.Empty))
                .ForMember(d => d.ExistingImages, opt => opt.MapFrom(s => s.Images))
                .ForMember(d => d.Specifications, opt => opt.MapFrom(s => s.Specifications));

            CreateMap<Product, ProductCardVM>()
                .ForMember(d => d.MainImage, opt => opt.MapFrom(s => s.Images.FirstOrDefault(x => x.IsMain) != null
                    ? s.Images.FirstOrDefault(x => x.IsMain)!.ImagePath
                    : string.Empty))
                .ForMember(d => d.DiscountAmount, opt => opt.MapFrom(s => s.OldPrice.HasValue && s.OldPrice > s.Price ? s.OldPrice.Value - s.Price : 0))
                .ForMember(d => d.Rating, opt => opt.MapFrom(s => s.Reviews.Where(x => x.IsApproved).Any()
                    ? Math.Round(s.Reviews.Where(x => x.IsApproved).Average(x => x.Rating), 1)
                    : 0))
                .ForMember(d => d.ReviewCount, opt => opt.MapFrom(s => s.Reviews.Count(x => x.IsApproved)))
                .ForMember(d => d.IsInWishlist, opt => opt.Ignore());

            CreateMap<Product, ProductDetailVM>()
                .ForMember(d => d.CategoryId, opt => opt.MapFrom(s => s.CategoryId))
                .ForMember(d => d.CategoryName, opt => opt.MapFrom(s => s.Category.Name))
                .ForMember(d => d.CategorySlug, opt => opt.MapFrom(s => s.Category.Slug))
                .ForMember(d => d.SubCategoryId, opt => opt.MapFrom(s => s.SubCategoryId))
                .ForMember(d => d.SubCategoryName, opt => opt.MapFrom(s => s.SubCategory.Name))
                .ForMember(d => d.SubCategorySlug, opt => opt.MapFrom(s => s.SubCategory.Slug))
                .ForMember(d => d.MainImage, opt => opt.MapFrom(s => s.Images.FirstOrDefault(x => x.IsMain) != null
                    ? s.Images.FirstOrDefault(x => x.IsMain)!.ImagePath
                    : string.Empty))
                .ForMember(d => d.Images, opt => opt.MapFrom(s => s.Images))
                .ForMember(d => d.Specifications, opt => opt.MapFrom(s => s.Specifications))
                .ForMember(d => d.Reviews, opt => opt.MapFrom(s => s.Reviews.Where(x => x.IsApproved).OrderByDescending(x => x.CreateDate)))
                .ForMember(d => d.DiscountAmount, opt => opt.MapFrom(s => s.OldPrice.HasValue && s.OldPrice > s.Price ? s.OldPrice.Value - s.Price : 0))
                .ForMember(d => d.Rating, opt => opt.MapFrom(s => s.Reviews.Where(x => x.IsApproved).Any()
                    ? Math.Round(s.Reviews.Where(x => x.IsApproved).Average(x => x.Rating), 1)
                    : 0))
                .ForMember(d => d.ReviewCount, opt => opt.MapFrom(s => s.Reviews.Count(x => x.IsApproved)))
                .ForMember(d => d.IsInWishlist, opt => opt.Ignore());
        }
    }
}
