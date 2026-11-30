using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using DoorFactoryWebApp.Data;
using DoorFactoryWebApp.Models.Entities;
using DoorFactoryWebApp.Models.ViewModels;

namespace DoorFactoryWebApp.Services
{
    public class ClientService : IClientService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<ClientService> _logger;

        public ClientService(ApplicationDbContext context, ILogger<ClientService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<IEnumerable<Client>> GetAllAsync()
        {
            return await _context.Clients
                .Include(c => c.LegalEntityInfo)
                .Include(c => c.SoleProprietorInfo)
                .OrderByDescending(c => c.CreatedAt)
                .ToListAsync();
        }

        public async Task<Client?> GetByIdAsync(int id)
        {
            return await _context.Clients
                .Include(c => c.LegalEntityInfo)
                .Include(c => c.SoleProprietorInfo)
                .FirstOrDefaultAsync(c => c.ClientId == id);
        }

        public async Task<Client> CreateAsync(ClientCreateEditViewModel model)
        {
            var client = new Client
            {
                FullName = model.FullName,
                Phone = model.Phone,
                Email = model.Email,
                Address = model.Address,
                ClientType = model.ClientType,
                CreatedAt = DateTime.UtcNow
            };

            _context.Clients.Add(client);
            await _context.SaveChangesAsync(); // получаем ClientId

            if (model.ClientType == ClientType.LegalEntity)
            {
                var legal = new LegalEntityInfo
                {
                    ClientId = client.ClientId,
                    INN = model.INN!,
                    KPP = model.KPP!,
                    OGRN = model.OGRN!,
                    LegalAddress = model.LegalAddress!,
                    DirectorName = model.DirectorName
                };
                _context.LegalEntityInfos.Add(legal);
            }
            else if (model.ClientType == ClientType.SoleProprietor)
            {
                var sole = new SoleProprietorInfo
                {
                    ClientId = client.ClientId,
                    INN = model.INN!,
                    OGRNIP = model.OGRNIP!,
                    RegistrationAddress = model.RegistrationAddress!
                };
                _context.SoleProprietorInfos.Add(sole);
            }

            await _context.SaveChangesAsync();

            _logger.LogInformation("Клиент создан: ID={ClientId}, Тип={ClientType}", client.ClientId, client.ClientType);
            return client;
        }

        public async Task<Client> UpdateAsync(ClientCreateEditViewModel model)
        {
            var client = await _context.Clients
                .Include(c => c.LegalEntityInfo)
                .Include(c => c.SoleProprietorInfo)
                .FirstOrDefaultAsync(c => c.ClientId == model.ClientId);

            if (client == null)
                throw new KeyNotFoundException($"Клиент с ID {model.ClientId} не найден");

            // Обновляем основные поля
            client.FullName = model.FullName;
            client.Phone = model.Phone;
            client.Email = model.Email;
            client.Address = model.Address;

            // Если тип изменился, удаляем старые доп. записи
            if (client.ClientType != model.ClientType)
            {
                if (client.LegalEntityInfo != null)
                {
                    _context.LegalEntityInfos.Remove(client.LegalEntityInfo);
                    client.LegalEntityInfo = null;
                }
                if (client.SoleProprietorInfo != null)
                {
                    _context.SoleProprietorInfos.Remove(client.SoleProprietorInfo);
                    client.SoleProprietorInfo = null;
                }
                client.ClientType = model.ClientType;
            }

            // Добавляем/обновляем доп. информацию
            if (client.ClientType == ClientType.LegalEntity)
            {
                if (client.LegalEntityInfo == null)
                {
                    client.LegalEntityInfo = new LegalEntityInfo
                    {
                        ClientId = client.ClientId,
                        INN = model.INN!,
                        KPP = model.KPP!,
                        OGRN = model.OGRN!,
                        LegalAddress = model.LegalAddress!,
                        DirectorName = model.DirectorName
                    };
                    _context.LegalEntityInfos.Add(client.LegalEntityInfo);
                }
                else
                {
                    client.LegalEntityInfo.INN = model.INN!;
                    client.LegalEntityInfo.KPP = model.KPP!;
                    client.LegalEntityInfo.OGRN = model.OGRN!;
                    client.LegalEntityInfo.LegalAddress = model.LegalAddress!;
                    client.LegalEntityInfo.DirectorName = model.DirectorName;
                }
            }
            else if (client.ClientType == ClientType.SoleProprietor)
            {
                if (client.SoleProprietorInfo == null)
                {
                    client.SoleProprietorInfo = new SoleProprietorInfo
                    {
                        ClientId = client.ClientId,
                        INN = model.INN!,
                        OGRNIP = model.OGRNIP!,
                        RegistrationAddress = model.RegistrationAddress!
                    };
                    _context.SoleProprietorInfos.Add(client.SoleProprietorInfo);
                }
                else
                {
                    client.SoleProprietorInfo.INN = model.INN!;
                    client.SoleProprietorInfo.OGRNIP = model.OGRNIP!;
                    client.SoleProprietorInfo.RegistrationAddress = model.RegistrationAddress!;
                }
            }

            await _context.SaveChangesAsync();

            _logger.LogInformation("Клиент обновлён: ID={ClientId}", client.ClientId);
            return client;
        }

        public async Task DeleteAsync(int id)
        {
            var client = await _context.Clients.FindAsync(id);
            if (client == null)
                throw new KeyNotFoundException($"Клиент с ID {id} не найден");

            _context.Clients.Remove(client);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Клиент удалён: ID={ClientId}", id);
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Clients.AnyAsync(c => c.ClientId == id);
        }
    }
}