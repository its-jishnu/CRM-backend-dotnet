using AutoMapper;
using CRM.Application.DTOs.Activity;
using CRM.Application.DTOs.Contact;
using CRM.Application.DTOs.Customer;
using CRM.Application.DTOs.Lead;
using CRM.Application.DTOs.Order;
using CRM.Application.DTOs.User;
using CRM.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CRM.Application.Mapping
{
    public class AutoMapperProfile:Profile
    {
        public AutoMapperProfile()
        {
            //  CreateMap<Lead, LeadDisplayDto>()
            //.ForMember(dest => dest.CustomerName, opt => opt.MapFrom
            //(src => src.Customer != null ? src.Customer.Name : null))
            //.ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()));

            //        CreateMap<Lead, LeadDisplayDto>()
            //.ForMember(d => d.CustomerName, o => o.MapFrom(s => s.CustomerName))
            //.ForMember(d => d.AssignedUserName, o => o.MapFrom(s => s.AssignedUserName));

            //        CreateMap<Lead, LeadDisplayDto>()
            //.ForMember(dest => dest.CustomerName,
            //    opt => opt.MapFrom(src => src.Customer != null ? src.Customer.Name : null))
            //.ForMember(dest => dest.Status,
            //    opt => opt.MapFrom(src => src.Status.ToString()));

            CreateMap<Lead, LeadDisplayDto>()
    .ForMember(d => d.Status, o => o.MapFrom(s => s.Status.ToString()));
            CreateMap<Lead, LeadListDto>();
            CreateMap<LeadListDto, LeadDisplayDto>();

            CreateMap<LeadCreateDTO, Lead>();
            CreateMap<LeadUpdateDTO, Lead>();

            // Activity
            CreateMap<Activity, ActivityDisplayDto>();
            CreateMap<ActivityCreateDTO, Activity>();
            CreateMap<ActivityUpdateDTO, Activity>();
            //CreateMap<ActivityDisplayDto, Activity>();


            CreateMap<Customer, CustomerDisplayDTO>()
                .ForMember(dest => dest.TotalContacts,
                           opt => opt.MapFrom(src => src.Contacts.Count))
                .ForMember(dest => dest.TotalLeads,
                           opt => opt.MapFrom(src => src.Leads.Count));

            CreateMap<CustomerCreateDTO, Customer>();
            CreateMap<CustomerUpdateDTO, Customer>();

            CreateMap<CreateContactDto, Contact>();
            CreateMap<UpdateContactDto, Contact>();
            CreateMap<Contact, ContactDisplayDto>();

            CreateMap<OrderCreateDTO, OrderHeader>()
            .ForMember(dest => dest.TotalAmount,
            opt => opt.
            MapFrom(src => src.Items != null ? src.Items.Sum(i => i.Price * i.Quantity):0));

            CreateMap<OrderItemCreateDTO, OrderItem>();

            CreateMap<OrderHeader, OrderDisplayDTO>();
            CreateMap<OrderItem, OrderItemDisplayDTO>();

            CreateMap<CreateUserDTO, User>()
                .ForMember(dest => dest.PasswordHash, opt => opt.Ignore()); // we hash manually

            CreateMap<UpdateUserDTO, User>();

            CreateMap<User, DisplayUSERDTO>();


            CreateMap<EditUserDTO, User>();
            CreateMap<User, EditUserDTO>();
        }
    }
}


