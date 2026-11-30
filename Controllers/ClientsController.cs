using DoorFactoryWebApp.Attributes;
using DoorFactoryWebApp.Models.Entities;
using DoorFactoryWebApp.Models.ViewModels;
using DoorFactoryWebApp.Services;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;

namespace DoorFactoryWebApp.Controllers
{
    [AuthorizeRoleName("Admin", "ClientManager", "KommercialDirector", "SalesManager")] //Атрибут доступа согласно роли
    public class ClientsController : BaseController
    {
        private readonly IClientService _clientService;
        private readonly IValidator<ClientCreateEditViewModel> _validator;
        private readonly ILogger<ClientsController> _logger;

        public ClientsController(IClientService clientService,
                                 IValidator<ClientCreateEditViewModel> validator,
                                 ILogger<ClientsController> logger)
        {
            _clientService = clientService;
            _validator = validator;
            _logger = logger;
        }
        
        public async Task<IActionResult> Index()
        {
            var clients = await _clientService.GetAllAsync();
            return View(clients);
        }
        [AuthorizeRoleName("Admin", "ClientManager", "KommercialDirector")]
        public IActionResult Create()
        {
            return View(new ClientCreateEditViewModel());
        }

        [HttpPost]
        [AuthorizeRoleName("Admin", "ClientManager", "KommercialDirector")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ClientCreateEditViewModel model)
        {
            var validationResult = await _validator.ValidateAsync(model);
            if (!validationResult.IsValid)
            {
                foreach (var error in validationResult.Errors)
                    ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
                return View(model);
            }

            try
            {
                await _clientService.CreateAsync(model);
                TempData["Success"] = "Клиент успешно создан";
                return RedirectToAction(nameof(Index));
            }
            catch (System.Exception ex)
            {
                _logger.LogError(ex, "Ошибка при создании клиента");
                ModelState.AddModelError("", "Произошла ошибка при сохранении");
                return View(model);
            }
        }

        [AuthorizeRoleName("Admin", "ClientManager", "KommercialDirector")]
        public async Task<IActionResult> Edit(int id)
        {
            var client = await _clientService.GetByIdAsync(id);
            if (client == null)
                return NotFound();

            var model = new ClientCreateEditViewModel
            {
                ClientId = client.ClientId,
                FullName = client.FullName,
                Phone = client.Phone,
                Email = client.Email,
                Address = client.Address,
                ClientType = client.ClientType
            };

            if (client.ClientType == ClientType.LegalEntity && client.LegalEntityInfo != null)
            {
                model.INN = client.LegalEntityInfo.INN;
                model.KPP = client.LegalEntityInfo.KPP;
                model.OGRN = client.LegalEntityInfo.OGRN;
                model.LegalAddress = client.LegalEntityInfo.LegalAddress;
                model.DirectorName = client.LegalEntityInfo.DirectorName;
            }
            else if (client.ClientType == ClientType.SoleProprietor && client.SoleProprietorInfo != null)
            {
                model.INN = client.SoleProprietorInfo.INN;
                model.OGRNIP = client.SoleProprietorInfo.OGRNIP;
                model.RegistrationAddress = client.SoleProprietorInfo.RegistrationAddress;
            }

            return View(model);
        }

        [HttpPost]
        [AuthorizeRoleName("Admin", "ClientManager", "KommercialDirector")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ClientCreateEditViewModel model)
        {
            if (id != model.ClientId)
                return NotFound();

            var validationResult = await _validator.ValidateAsync(model);
            if (!validationResult.IsValid)
            {
                foreach (var error in validationResult.Errors)
                    ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
                return View(model);
            }

            try
            {
                await _clientService.UpdateAsync(model);
                TempData["Success"] = "Клиент обновлён";
                return RedirectToAction(nameof(Index));
            }
            catch (System.Collections.Generic.KeyNotFoundException)
            {
                return NotFound();
            }
            catch (System.Exception ex)
            {
                _logger.LogError(ex, "Ошибка при обновлении клиента");
                ModelState.AddModelError("", "Произошла ошибка при сохранении");
                return View(model);
            }
        }

        [AuthorizeRoleName("Admin", "ClientManager", "KommercialDirector")]
        public async Task<IActionResult> Delete(int id)
        {
            var client = await _clientService.GetByIdAsync(id);
            if (client == null)
                return NotFound();
            return View(client);
        }

        [HttpPost, ActionName("Delete")]
        [AuthorizeRoleName("Admin", "ClientManager", "KommercialDirector")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                await _clientService.DeleteAsync(id);
                TempData["Success"] = "Клиент удалён";
                return RedirectToAction(nameof(Index));
            }
            catch (System.Collections.Generic.KeyNotFoundException)
            {
                return NotFound();
            }
            catch (System.Exception ex)
            {
                _logger.LogError(ex, "Ошибка при удалении клиента");
                TempData["Error"] = "Не удалось удалить клиента";
                return RedirectToAction(nameof(Index));
            }
        }

        public async Task<IActionResult> Details(int id)
        {
            var client = await _clientService.GetByIdAsync(id);
            if (client == null)
                return NotFound();
            return View(client);
        }
    }
}