using CRM.Application.DTOs.Lead;
using CRM.Application.Interfaces.IRepositories;
using CRM.Domain.Entities;
using CRM.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CRM.Application.Services
{
    public class LeadService
    {
        private readonly ILeadRepository _leaRepo;
        private readonly ICustomerRepository _customerRepo;
        private readonly IUserRepository _userRepo;
        public LeadService(ILeadRepository leadRepository, ICustomerRepository customerRepo, IUserRepository userRepo)
        {
            _leaRepo = leadRepository;
            _customerRepo = customerRepo;
            _userRepo = userRepo;

        }
        public async Task<LeadListDto> GetByIdAsync(int leadId, int currentUserId, int roleId)
        {
            if (leadId <= 0)
                throw new Exception("Invalid Lead Id");

            var lead = await _leaRepo.GetByIdAsync(leadId);

            if (lead == null)
                throw new Exception("Lead not found");

            // SALES USER only sees own leads
            if (roleId == (int)RoleType.SalesUser &&
                lead.AssignedUserId != currentUserId)
            {
                throw new Exception("You are not allowed to view this lead");
            }

            // 🔥 NEW PART (NO ENTITY CHANGE)
            var customer = await _customerRepo.GetByIdAsync(lead.CustomerId);

            var user = lead.AssignedUserId.HasValue
                ? await _userRepo.GetByIdAsync(lead.AssignedUserId.Value)
                : null;

            // 🔥 RETURN DTO
            return new LeadListDto
            {
                Id = lead.Id,
                Title = lead.Title,
                Status = lead.Status.ToString(),
                CustomerId = lead.CustomerId,
                CustomerName = customer?.Name,
                AssignedUserId = lead.AssignedUserId,
                AssignedUserName = user?.FullName
            };
        }

        //public async Task<Lead> GetByIdAsync(int leadId, int currentUserId, int roleId)
        //{
        //    if (leadId <= 0)
        //        throw new Exception("Invalid Lead Id");

        //    var lead = await _leaRepo.GetByIdAsync(leadId);

        //    if (lead == null)
        //        throw new Exception("Lead not found");

        //    // SALES USER only sees own leads
        //    if (roleId == (int)RoleType.SalesUser &&
        //        lead.AssignedUserId != currentUserId)
        //    {
        //        throw new Exception("You are not allowed to view this lead");
        //    }

        //    return lead;
        //}


        public async Task<List<Lead>> GetAllAsync(int currentUserId, int roleId)
        {
            // Admin + Manager -> All leads
            if (roleId == (int)RoleType.Admin ||
                roleId == (int)RoleType.SalesManager)
            {
                return await _leaRepo.GetAllAsync();
            }

            // SalesUser -> Only Own
            return await _leaRepo.GetByUserAsync(currentUserId);
        }

        // ===========================
        // ADD LEAD
        // ===========================
        public async Task<bool> AddAsync(Lead lead, int currentUserId, int roleId)
        {
            if (lead.CustomerId <= 0)
                throw new Exception("CustomerId is required");

            if (string.IsNullOrWhiteSpace(lead.Title))
                throw new Exception("Lead title is required");

            lead.Status = LeadStatus.New;
            lead.CreatedAt = DateTime.Now;

            // SalesUser cannot assign to others
            if (roleId == (int)RoleType.SalesUser)
                lead.AssignedUserId = currentUserId;

            var r = await _leaRepo.AddAsync(lead);
            return r > 0;
        }

        // ===========================
        // UPDATE LEAD
        // ===========================
        public async Task<bool> UpdateAsync(Lead lead, int currentUserId, int roleId)
        {
            var existing = await _leaRepo.GetByIdAsync(lead.Id);
            if (existing == null)
                throw new Exception("Lead not found");

            // SalesUser -> can only update their own leads
            if (roleId == (int)RoleType.SalesUser &&
                existing.AssignedUserId != currentUserId)
            {
                throw new Exception("You cannot update another user's lead");
            }

            // SalesUser cannot reassign owner
            if (existing.AssignedUserId != lead.AssignedUserId &&
                roleId == (int)RoleType.SalesUser)
            {
                throw new Exception("Only managers or admin can reassign leads");
            }

            return await _leaRepo.UpdateAsync(lead) > 0;
        }

        // ===========================
        // DELETE LEAD
        // ===========================
        public async Task<bool> DeleteAsync(int id, int currentUserId, int roleId)
        {
            var lead = await _leaRepo.GetByIdAsync(id);
            if (lead == null)
                throw new Exception("Lead not found");

            // Sales cannot delete
            if (roleId == (int)RoleType.SalesUser)
                throw new Exception("You are not allowed to delete leads");

            return await _leaRepo.DeleteAsync(id) > 0;
        }

        // ===========================
        // ASSIGN LEAD TO USER
        // ===========================
        //LeadListDto
        public async Task<bool> AssignLeadAsync(int leadId, int newUserId, int currentUserId, int roleId)
        {
            var lead = await _leaRepo.GetByIdAsync(leadId);

            if (lead == null)
                throw new Exception("Lead not found");

            // only manager or admin
            if (roleId != (int)RoleType.Admin &&
                roleId != (int)RoleType.SalesManager)
            {
                throw new Exception("Only managers or admins can assign leads");
            }

            lead.AssignedUserId = newUserId;
            return await _leaRepo.UpdateAsync(lead) > 0;
        }

        // ===========================
        // MOVE TO NEXT STAGE
        // ===========================
        public async Task<bool> MoveToNextStageAsync(int leadId, int currentUserId, int roleId)
        {
            var lead = await _leaRepo.GetByIdAsync(leadId);
            if (lead == null)
                throw new Exception("Lead not found");

            // Sales cannot change others' leads
            if (roleId == (int)RoleType.SalesUser &&
                lead.AssignedUserId != currentUserId)
            {
                throw new Exception("Not allowed");
            }

            // Cannot move after closed
            if (lead.Status == LeadStatus.Won || lead.Status == LeadStatus.Lost)
                throw new Exception("Lead already closed");

            lead.Status += 1;
            return await _leaRepo.UpdateAsync(lead) > 0;
        }

        // ===========================
        // MARK AS WON
        // ===========================
        public async Task<bool> MarkAsWonAsync(int leadId, decimal revenue, int currentUserId, int roleId)
        {
            var lead = await _leaRepo.GetByIdAsync(leadId);
            if (lead == null)
                throw new Exception("Lead not found");

            if (roleId == (int)RoleType.SalesUser &&
                lead.AssignedUserId != currentUserId)
            {
                throw new Exception("Not allowed");
            }

            lead.Status = LeadStatus.Won;
            lead.ExpectedRevenue = revenue;
            return await _leaRepo.UpdateAsync(lead) > 0;
        }

        // ===========================
        // MARK AS LOST
        // ===========================
        public async Task<bool> MarkAsLostAsync(int leadId, string reason, int currentUserId, int roleId)
        {
            var lead = await _leaRepo.GetByIdAsync(leadId);
            if (lead == null)
                throw new Exception("Lead not found");

            if (roleId == (int)RoleType.SalesUser &&
                lead.AssignedUserId != currentUserId)
            {
                throw new Exception("Not allowed");
            }

            lead.Status = LeadStatus.Lost;
            lead.LostReason = reason;
            return await _leaRepo.UpdateAsync(lead) > 0;
        }

        //public async Task<Lead> GetByIdAsync(int id)
        //{
        //    if (id <= 0)
        //        throw new Exception("Invalid LeadId");

        //    return await _leaRepo.GetByIdAsync(id);
        //}

        //public async Task<List<Lead>> GetByCustomerIdAsync(int customerId)
        //{
        //    if (customerId <= 0)
        //        throw new Exception("Invalid CustomerId");

        //    return await _leaRepo.GetByCustomerIdAsync(customerId);
        //}

        //public async Task<bool> AddAsync(Lead lead)
        //{
        //    if (lead.CustomerId <= 0)
        //        throw new Exception("CustomerId is required");

        //    if (string.IsNullOrWhiteSpace(lead.Title))
        //        throw new Exception("Lead title is required");

        //    // default business rules
        //    lead.Status = LeadStatus.New;
        //    lead.CreatedAt = DateTime.Now;

        //    var result = await _leaRepo.AddAsync(lead);
        //    return result > 0;
        //}

        //public async Task<bool> UpdateAsync(Lead lead)
        //{
        //    if (lead.Id <= 0)
        //        throw new Exception("LeadId is required");

        //    var result = await _leaRepo.UpdateAsync(lead);
        //    return result > 0;
        //}

        //public async Task<bool> DeleteAsync(int id)
        //{
        //    if (id <= 0)
        //        throw new Exception("LeadId is required");

        //    var result = await _leaRepo.DeleteAsync(id);
        //    return result > 0;
        //}
        //public async Task<bool> MoveToNextStageAsync(int leadId)
        //{
        //    var lead = await _leaRepo.GetByIdAsync(leadId);

        //    if (lead == null)
        //        throw new Exception("Lead not found.");

        //    if (lead.Status == LeadStatus.Won || lead.Status == LeadStatus.Lost)
        //        throw new Exception("Lead is already closed.");

        //    lead.Status += 1; // Next enum
        //    return await _leaRepo.UpdateAsync(lead) > 0;
        //}
        //public async Task<bool> MarkAsWonAsync(int leadId, decimal revenue)
        //{
        //    var lead = await _leaRepo.GetByIdAsync(leadId);

        //    if (lead == null)
        //        throw new Exception("Lead not found.");

        //    if (lead.Status == LeadStatus.Lost)
        //        throw new Exception("Cannot win a lost lead.");

        //    lead.Status = LeadStatus.Won;
        //    lead.ExpectedRevenue = revenue;
        //    return await _leaRepo.UpdateAsync(lead) > 0;
        //}
        //public async Task<bool> MarkAsLostAsync(int leadId, string reason)
        //{
        //    var lead = await _leaRepo.GetByIdAsync(leadId);

        //    if (lead == null)
        //        throw new Exception("Lead not found.");

        //    lead.Status = LeadStatus.Lost;
        //    lead.LostReason = reason;
        //    return await _leaRepo.UpdateAsync(lead) > 0;
        //}
        //public async Task<bool> AssignToUserAsync(int leadId, int userId)
        //{
        //    var lead = await _leaRepo.GetByIdAsync(leadId);
        //    if (lead == null)
        //        throw new Exception("Lead not found.");

        //    lead.AssignedUserId = userId;
        //    return await _leaRepo.UpdateAsync(lead) > 0;
        //}
        //public string GetNextActionSuggestion(Lead lead)
        //{
        //    return lead.Status switch
        //    {
        //        LeadStatus.New => "Make an introductory call",
        //        LeadStatus.Contacted => "Send pitch or company profile",
        //        LeadStatus.Qualified => "Schedule demo or meeting",
        //        LeadStatus.Proposal => "Send quotation and follow up",
        //        LeadStatus.Won => "Customer onboard",
        //        LeadStatus.Lost => "Archive or revisit",
        //        _ => "No suggestion available"
        //    };
        //}


    }
}
