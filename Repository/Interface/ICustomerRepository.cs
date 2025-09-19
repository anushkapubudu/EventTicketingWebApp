
// Adjust namespace if your Customer model lives elsewhere


using System;
using System.Collections.Generic;
using EventTicketingWebApp.Data.Entities;
namespace EventTicketingWebApp.Repository.Interface
{
    public interface ICustomerRepository
    {
        List<Customer> GetAllCustomers();
        Customer? GetCustomerById(Guid id);
        Customer? GetCustomerByEmail(string email);
        void AddCustomer(Customer customer);
        void UpdateCustomer(Customer customer);
        void DeleteCustomer(Customer customer);
        int SaveChanges();
    }
}

