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
    public class ActivityService
    {
        private readonly IActivityRepository _activityRepo;
        private readonly ILeadRepository _leadRepo;

        public ActivityService(IActivityRepository activityRepository, ILeadRepository leadRepository)
        {
           _activityRepo = activityRepository;
              _leadRepo = leadRepository;
        }
        public async Task<Activity> GetByIdAsync(int id)
        {
            if (id <= 0)
                throw new Exception("Invalid Activity Id");

            return await _activityRepo.GetByIdAsync(id);
        }

        public async Task<List<Activity>> GetByLeadIdAsync(int leadId)
        {
            if (leadId <= 0)
                throw new Exception("Lead Id is required");

            return await _activityRepo.GetByLeadIdAsync(leadId);
        }

        public async Task<bool> AddAsync(Activity activity, int currentUserId, int roleId)
        {
            var lead = await _leadRepo.GetByIdAsync(activity.LeadId);
            if (lead == null)
                throw new Exception("Lead not found");

            // 2. SALES USERS: can only add to their OWN leads
            if (roleId == (int)RoleType.SalesUser &&
                lead.AssignedUserId != currentUserId)
            {
                throw new Exception("You cannot add activity to another user's lead.");
            }

            // 3. Closed leads cannot accept new activity
            if (lead.Status == LeadStatus.Won || lead.Status == LeadStatus.Lost)
                throw new Exception("This lead is closed. Cannot add activity.");

            // 4. Set default values
            activity.ActivityDate = DateTime.Now;

            var result = await _activityRepo.AddAsync(activity);
            return result > 0;
        }

        public async Task<bool> UpdateAsync(Activity activity, int currentUserId, int roleId)
        {
            var existing = await _activityRepo.GetByIdAsync(activity.Id);
            if (existing == null)
                throw new Exception("Activity not found");

            // 2. Find the lead linked to this activity
            var lead = await _leadRepo.GetByIdAsync(existing.LeadId);
            if (lead == null)
                throw new Exception("Lead not found");

            // 3. SALES USERS: can update ONLY activities under their OWN lead
            if (roleId == (int)RoleType.SalesUser &&
                lead.AssignedUserId != currentUserId)
            {
                throw new Exception("You cannot update another user's activity.");
            }

            var result = await _activityRepo.UpdateAsync(activity);
            return result > 0;
        }

        public async Task<bool> DeleteAsync(int id, int currentUserId, int roleId)
        {
            var activity = await _activityRepo.GetByIdAsync(id);
            if (activity == null)
                throw new Exception("Activity not found");

            // 2. Get the lead this activity belongs to
            var lead = await _leadRepo.GetByIdAsync(activity.LeadId);
            if (lead == null)
                throw new Exception("Lead not found");

            // 3. SALES USERS: cannot delete others' activities
            if (roleId == (int)RoleType.SalesUser &&
                lead.AssignedUserId != currentUserId)
            {
                throw new Exception("You cannot delete another user's activity.");
            }

            var result = await _activityRepo.DeleteAsync(id);
            return result > 0;
        }
        //public async Task<List<Activity>> GetByCustomerIdAsync(int customerId)
        //{
        //    return await _activityRepo.GetByCustomerIdAsync(customerId);
        //}
    }
}
