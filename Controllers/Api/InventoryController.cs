using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;
using DoorFactoryWebApp.Models.Api.Inventory;
using DoorFactoryWebApp.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DoorFactoryWebApp.Controllers.Api
{
    [ApiController]
    [Route("api/v1/[controller]")]
    [Produces("application/json")]
    [Authorize(Roles = "Admin,MaterialStorekeeper")]
    public class InventoryController : ControllerBase
    {
        private readonly IInventoryService _inventoryService;

        public InventoryController(IInventoryService inventoryService)
        {
            _inventoryService = inventoryService;
        }

        private int GetEmployeeId()
        {
            var raw = User.FindFirst("employeeId")?.Value
                ?? User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(raw, out var id))
                throw new UnauthorizedAccessException("В токене отсутствует employeeId");
            return id;
        }

        // ═══════════════════════════════════════════════════════════
        // POST /api/v1/inventory/sessions
        // ═══════════════════════════════════════════════════════════
        [HttpPost("sessions")]
        public async Task<ActionResult<StartSessionResponseDto>> StartSession(
            [FromBody] StartSessionRequestDto request)
        {
            try
            {
                var employeeId = GetEmployeeId();
                var result = await _inventoryService.StartSessionAsync(employeeId, request);
                return Ok(result);
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { message = ex.Message });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Внутренняя ошибка", detail = ex.Message });
            }
        }

        // ═══════════════════════════════════════════════════════════
        // POST /api/v1/inventory/sessions/{id}/sync
        // ═══════════════════════════════════════════════════════════
        [HttpPost("sessions/{id:int}/sync")]
        public async Task<ActionResult<SyncCountsResponseDto>> SyncCounts(
            int id, [FromBody] SyncCountsRequestDto request)
        {
            if (!ModelState.IsValid)
                return ValidationProblem(ModelState);

            try
            {
                var employeeId = GetEmployeeId();
                var result = await _inventoryService.SyncCountsAsync(id, employeeId, request);
                return Ok(result);
            }
            catch (UnauthorizedAccessException ex)
            {
                return StatusCode(403, new { message = ex.Message });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Внутренняя ошибка", detail = ex.Message });
            }
        }

        // ═══════════════════════════════════════════════════════════
        // GET /api/v1/inventory/sessions/{id}
        // ═══════════════════════════════════════════════════════════
        [HttpGet("sessions/{id:int}")]
        public async Task<ActionResult<InventoryReportDto>> GetReport(int id)
        {
            try
            {
                var employeeId = GetEmployeeId();
                var report = await _inventoryService.GetReportAsync(id, employeeId);
                return Ok(report);
            }
            catch (UnauthorizedAccessException ex)
            {
                return StatusCode(403, new { message = ex.Message });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Внутренняя ошибка", detail = ex.Message });
            }
        }

        // ═══════════════════════════════════════════════════════════
        // POST /api/v1/inventory/sessions/{id}/apply
        // ═══════════════════════════════════════════════════════════
        [HttpPost("sessions/{id:int}/apply")]
        public async Task<ActionResult<ApplyCorrectionsResponseDto>> ApplyCorrections(
            int id, [FromBody] ApplyCorrectionsRequestDto request)
        {
            if (!ModelState.IsValid)
                return ValidationProblem(ModelState);

            try
            {
                var employeeId = GetEmployeeId();
                var result = await _inventoryService.ApplyCorrectionsAsync(id, employeeId, request);
                return Ok(result);
            }
            catch (UnauthorizedAccessException ex)
            {
                return StatusCode(403, new { message = ex.Message });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Внутренняя ошибка", detail = ex.Message });
            }
        }

        // ═══════════════════════════════════════════════════════════
        // GET /api/v1/inventory/sessions/active
        // ═══════════════════════════════════════════════════════════
        [HttpGet("sessions/active")]
        public async Task<ActionResult<ActiveSessionResponseDto>> GetActiveSession()
        {
            try
            {
                var employeeId = GetEmployeeId();
                var result = await _inventoryService.GetActiveSessionAsync(employeeId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Внутренняя ошибка", detail = ex.Message });
            }
        }

        // ═══════════════════════════════════════════════════════════
        // GET /api/v1/inventory/sessions
        // ═══════════════════════════════════════════════════════════
        [HttpGet("sessions")]
        public async Task<ActionResult<List<SessionHistoryDto>>> GetHistory()
        {
            try
            {
                var employeeId = GetEmployeeId();
                var result = await _inventoryService.GetHistoryAsync(employeeId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Внутренняя ошибка", detail = ex.Message });
            }
        }
    }
}