using AutoMapper;
using BakuElectronicsApp.Data;
using BakuElectronicsApp.Models;
using BakuElectronicsApp.Services.Interfaces;
using BakuElectronicsApp.ViewModels.Subscribers;
using Microsoft.EntityFrameworkCore;

namespace BakuElectronicsApp.Services
{
    public class SubscriberService : ISubscriberService
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;
        private readonly IEmailService _emailService;

        public SubscriberService(AppDbContext context, IMapper mapper, IEmailService emailService)
        {
            _context = context;
            _mapper = mapper;
            _emailService = emailService;
        }

        public async Task SubscribeAsync(SubscribeCreateVM vm)
        {
            string email = vm.Email.Trim().ToLower();

            bool exists = await _context.Subscribers
                .AsNoTracking()
                .AnyAsync(x => x.Email.ToLower() == email);

            if (exists)
                throw new InvalidOperationException("This email is already subscribed.");

            Subscriber subscriber = new()
            {
                Email = email
            };

            await _context.Subscribers.AddAsync(subscriber);
            await _context.SaveChangesAsync();
        }

        public async Task<IReadOnlyList<SubscriberVM>> GetAllAsync()
        {
            var data = await _context.Subscribers
                .AsNoTracking()
                .OrderByDescending(x => x.CreateDate)
                .ToListAsync();

            return _mapper.Map<IReadOnlyList<SubscriberVM>>(data);
        }

        public async Task<SubscriberDetailVM> GetByIdAsync(int id)
        {
            var data = await _context.Subscribers
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id)
                ?? throw new KeyNotFoundException("Subscriber not found.");

            return _mapper.Map<SubscriberDetailVM>(data);
        }

        public async Task DeleteAsync(int id)
        {
            var data = await _context.Subscribers
                .FirstOrDefaultAsync(x => x.Id == id)
                ?? throw new KeyNotFoundException("Subscriber not found.");

            _context.Subscribers.Remove(data);
            await _context.SaveChangesAsync();
        }

        public async Task SendEmailToAllAsync(SubscriberMailSendVM vm)
        {
            var emails = await _context.Subscribers
                .AsNoTracking()
                .OrderBy(x => x.Email)
                .Select(x => x.Email)
                .ToListAsync();

            if (!emails.Any())
                throw new InvalidOperationException("No subscribers found.");

            foreach (var email in emails)
            {
                await _emailService.SendAsync(email, vm.Subject.Trim(), vm.Message);
            }
        }
    }
}
