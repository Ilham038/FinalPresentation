using AutoMapper;
using BakuElectronicsApp.Data;
using BakuElectronicsApp.Models;
using BakuElectronicsApp.Services.Interfaces;
using BakuElectronicsApp.ViewModels.CorporateSales;
using Microsoft.EntityFrameworkCore;
using System.Text.RegularExpressions;

namespace BakuElectronicsApp.Services
{
    public class CorporateSalesService : ICorporateSalesService
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;
        private readonly IFileService _fileService;

        private const string UploadFolder = "uploads/corporatesales";

        public CorporateSalesService(AppDbContext context,
                                     IMapper mapper,
                                     IFileService fileService)
        {
            _context = context;
            _mapper = mapper;
            _fileService = fileService;
        }

        public async Task<IReadOnlyList<CorporateSalesVM>> GetAllAsync()
        {
            var data = await _context.CorporateSales
                .AsNoTracking()
                .AsSplitQuery()
                .Include(x => x.Phones)
                .Include(x => x.Emails)
                .OrderByDescending(x => x.Id)
                .ToListAsync();

            return _mapper.Map<List<CorporateSalesVM>>(data);
        }

        public async Task<bool> ExistsAsync()
        {
            return await _context.CorporateSales.AnyAsync();
        }

        public async Task<CorporateSalesDetailVM> GetByIdAsync(int id)
        {
            var entity = await _context.CorporateSales
                .AsNoTracking()
                .AsSplitQuery()
                .Include(x => x.Phones)
                .Include(x => x.Emails)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (entity is null)
                throw new KeyNotFoundException("Corporate sales content not found.");

            return new CorporateSalesDetailVM
            {
                Id = entity.Id,
                BannerImage = entity.BannerImage,
                Title = entity.Title,
                MainHighlightText = entity.MainHighlightText,
                FirstDescription = entity.FirstDescription,
                AdvantagesTitle = entity.AdvantagesTitle,
                FirstAdvantage = entity.FirstAdvantage,
                SecondAdvantage = entity.SecondAdvantage,
                ThirdAdvantage = entity.ThirdAdvantage,
                BottomDescription = entity.BottomDescription,
                ContactTitle = entity.ContactTitle,
                FooterHighlightText = entity.FooterHighlightText,
                CreateDate = entity.CreateDate,
                Phones = entity.Phones
                    .OrderByDescending(x => x.Id)
                    .Select(x => new CorporateSalesPhoneVM
                    {
                        Id = x.Id,
                        PhoneNumber = x.PhoneNumber
                    })
                    .ToList(),
                Emails = entity.Emails
                    .OrderByDescending(x => x.Id)
                    .Select(x => new CorporateSalesEmailVM
                    {
                        Id = x.Id,
                        Email = x.Email
                    })
                    .ToList()
            };
        }

        public async Task<CorporateSalesEditVM> GetEditByIdAsync(int id)
        {
            var entity = await _context.CorporateSales
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id);

            if (entity is null)
                throw new KeyNotFoundException("Corporate sales content not found.");

            return _mapper.Map<CorporateSalesEditVM>(entity);
        }

        public async Task<CorporateSalesUIVM?> GetUIAsync()
        {
            var entity = await _context.CorporateSales
                .AsNoTracking()
                .AsSplitQuery()
                .OrderByDescending(x => x.Id)
                .Include(x => x.Phones)
                .Include(x => x.Emails)
                .FirstOrDefaultAsync();

            if (entity is null)
                return null;

            return new CorporateSalesUIVM
            {
                BannerImage = entity.BannerImage,
                Title = entity.Title,
                MainHighlightText = entity.MainHighlightText,
                FirstDescription = entity.FirstDescription,
                AdvantagesTitle = entity.AdvantagesTitle,
                FirstAdvantage = entity.FirstAdvantage,
                SecondAdvantage = entity.SecondAdvantage,
                ThirdAdvantage = entity.ThirdAdvantage,
                BottomDescription = entity.BottomDescription,
                ContactTitle = entity.ContactTitle,
                FooterHighlightText = entity.FooterHighlightText,
                Phones = entity.Phones
                    .OrderByDescending(x => x.Id)
                    .Select(x => x.PhoneNumber)
                    .ToList(),
                Emails = entity.Emails
                    .OrderByDescending(x => x.Id)
                    .Select(x => x.Email)
                    .ToList()
            };
        }

        public async Task CreateAsync(CorporateSalesCreateVM model)
        {
            bool exists = await _context.CorporateSales.AnyAsync();
            if (exists)
                throw new InvalidOperationException("Corporate sales content already exists.");

            string fileName = _fileService.GenerateUniqueName(model.Photo.FileName);
            string fullPath = _fileService.GeneratePath(UploadFolder, fileName);

            await _fileService.UploadAsync(model.Photo, fullPath);

            CorporateSales entity = new()
            {
                BannerImage = $"{UploadFolder}/{fileName}",
                Title = model.Title,
                MainHighlightText = model.MainHighlightText,
                FirstDescription = model.FirstDescription,
                AdvantagesTitle = model.AdvantagesTitle,
                FirstAdvantage = model.FirstAdvantage,
                SecondAdvantage = model.SecondAdvantage,
                ThirdAdvantage = model.ThirdAdvantage,
                BottomDescription = model.BottomDescription,
                ContactTitle = model.ContactTitle,
                FooterHighlightText = model.FooterHighlightText
            };

            await _context.CorporateSales.AddAsync(entity);
            await _context.SaveChangesAsync();
        }

        public async Task EditAsync(CorporateSalesEditVM model)
        {
            var entity = await _context.CorporateSales
                .FirstOrDefaultAsync(x => x.Id == model.Id);

            if (entity is null)
                throw new KeyNotFoundException("Corporate sales content not found.");

            entity.Title = model.Title;
            entity.MainHighlightText = model.MainHighlightText;
            entity.FirstDescription = model.FirstDescription;
            entity.AdvantagesTitle = model.AdvantagesTitle;
            entity.FirstAdvantage = model.FirstAdvantage;
            entity.SecondAdvantage = model.SecondAdvantage;
            entity.ThirdAdvantage = model.ThirdAdvantage;
            entity.BottomDescription = model.BottomDescription;
            entity.ContactTitle = model.ContactTitle;
            entity.FooterHighlightText = model.FooterHighlightText;

            if (model.Photo is not null)
            {
                string oldFullPath = _fileService.GeneratePath("", entity.BannerImage.Replace("/", Path.DirectorySeparatorChar.ToString()));
                _fileService.Delete(oldFullPath);

                string fileName = _fileService.GenerateUniqueName(model.Photo.FileName);
                string fullPath = _fileService.GeneratePath(UploadFolder, fileName);

                await _fileService.UploadAsync(model.Photo, fullPath);

                entity.BannerImage = $"{UploadFolder}/{fileName}";
            }

            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _context.CorporateSales
                .AsSplitQuery()
                .Include(x => x.Phones)
                .Include(x => x.Emails)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (entity is null)
                throw new KeyNotFoundException("Corporate sales content not found.");

            string fullPath = _fileService.GeneratePath("", entity.BannerImage.Replace("/", Path.DirectorySeparatorChar.ToString()));
            _fileService.Delete(fullPath);

            _context.CorporateSalesPhones.RemoveRange(entity.Phones);
            _context.CorporateSalesEmails.RemoveRange(entity.Emails);
            _context.CorporateSales.Remove(entity);

            await _context.SaveChangesAsync();
        }

        private static bool IsPhoneNumberValid(string phoneNumber)
        {
            if (string.IsNullOrWhiteSpace(phoneNumber))
                return false;

            return Regex.IsMatch(phoneNumber, @"^\+?[0-9\s\-\(\)]+$");
        }

        public async Task CreatePhoneAsync(CorporateSalesPhoneCreateVM model)
        {
            bool parentExists = await _context.CorporateSales
                .AnyAsync(x => x.Id == model.CorporateSalesId);

            if (!parentExists)
                throw new KeyNotFoundException("Corporate sales content not found.");

            string normalizedPhone = model.PhoneNumber.Trim();

            if (!IsPhoneNumberValid(normalizedPhone))
                throw new InvalidOperationException("Phone number format is invalid.");

            CorporateSalesPhone entity = new()
            {
                CorporateSalesId = model.CorporateSalesId,
                PhoneNumber = normalizedPhone
            };

            await _context.CorporateSalesPhones.AddAsync(entity);
            await _context.SaveChangesAsync();
        }

        public async Task<CorporateSalesPhoneEditVM> GetPhoneEditByIdAsync(int id)
        {
            var entity = await _context.CorporateSalesPhones
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id);

            if (entity is null)
                throw new KeyNotFoundException("Phone not found.");

            return new CorporateSalesPhoneEditVM
            {
                Id = entity.Id,
                CorporateSalesId = entity.CorporateSalesId,
                PhoneNumber = entity.PhoneNumber
            };
        }

        public async Task EditPhoneAsync(CorporateSalesPhoneEditVM model)
        {
            var entity = await _context.CorporateSalesPhones
                .FirstOrDefaultAsync(x => x.Id == model.Id);

            if (entity is null)
                throw new KeyNotFoundException("Phone not found.");

            string normalizedPhone = model.PhoneNumber.Trim();

            if (!IsPhoneNumberValid(normalizedPhone))
                throw new InvalidOperationException("Phone number format is invalid.");

            entity.PhoneNumber = normalizedPhone;
            await _context.SaveChangesAsync();
        }

        public async Task DeletePhoneAsync(int id)
        {
            var entity = await _context.CorporateSalesPhones
                .FirstOrDefaultAsync(x => x.Id == id);

            if (entity is null)
                throw new KeyNotFoundException("Phone not found.");

            _context.CorporateSalesPhones.Remove(entity);
            await _context.SaveChangesAsync();
        }

        private static bool IsEmailValid(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            return Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
        }

        public async Task CreateEmailAsync(CorporateSalesEmailCreateVM model)
        {
            bool parentExists = await _context.CorporateSales
                .AnyAsync(x => x.Id == model.CorporateSalesId);

            if (!parentExists)
                throw new KeyNotFoundException("Corporate sales content not found.");

            string normalizedEmail = model.Email.Trim().ToLower();

            if (!IsEmailValid(normalizedEmail))
                throw new InvalidOperationException("Email format is invalid.");

            bool exists = await _context.CorporateSalesEmails
                .AnyAsync(x => x.Email.ToLower() == normalizedEmail);

            if (exists)
                throw new InvalidOperationException("This email already exists.");

            CorporateSalesEmail entity = new()
            {
                CorporateSalesId = model.CorporateSalesId,
                Email = normalizedEmail
            };

            await _context.CorporateSalesEmails.AddAsync(entity);
            await _context.SaveChangesAsync();
        }

        public async Task<CorporateSalesEmailEditVM> GetEmailEditByIdAsync(int id)
        {
            var entity = await _context.CorporateSalesEmails
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id);

            if (entity is null)
                throw new KeyNotFoundException("Email not found.");

            return new CorporateSalesEmailEditVM
            {
                Id = entity.Id,
                CorporateSalesId = entity.CorporateSalesId,
                Email = entity.Email
            };
        }

        public async Task EditEmailAsync(CorporateSalesEmailEditVM model)
        {
            var entity = await _context.CorporateSalesEmails
                .FirstOrDefaultAsync(x => x.Id == model.Id);

            if (entity is null)
                throw new KeyNotFoundException("Email not found.");

            string normalizedEmail = model.Email.Trim().ToLower();

            if (!IsEmailValid(normalizedEmail))
                throw new InvalidOperationException("Email format is invalid.");

            bool exists = await _context.CorporateSalesEmails
                .AnyAsync(x => x.Id != model.Id && x.Email.ToLower() == normalizedEmail);

            if (exists)
                throw new InvalidOperationException("This email already exists.");

            entity.Email = normalizedEmail;
            await _context.SaveChangesAsync();
        }

        public async Task DeleteEmailAsync(int id)
        {
            var entity = await _context.CorporateSalesEmails
                .FirstOrDefaultAsync(x => x.Id == id);

            if (entity is null)
                throw new KeyNotFoundException("Email not found.");

            _context.CorporateSalesEmails.Remove(entity);
            await _context.SaveChangesAsync();
        }
    }
}
