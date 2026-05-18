using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using LibraryManagementSystem.Contexts;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Interfaces;
using LibraryManagementSystem.Repositories;

namespace LibraryManagementSystem.Services
{
    public class FineService : IFineService
    {
        private readonly LibraryContext _context;
        private readonly IRepository<int, Fine> _fineRepository;

        public FineService(LibraryContext context)
        {
            _context = context;
            _fineRepository = new FineRepository();
        }

        public void EnsureFineFunctionExists()
        {
            string sql = @"
                CREATE OR REPLACE FUNCTION get_member_total_fine(m_id INT)
                RETURNS DECIMAL AS $$
                BEGIN
                    RETURN (SELECT COALESCE(SUM(""Amount""), 0) FROM ""Fines"" WHERE ""MemberId"" = m_id AND ""IsPaid"" = false);
                END;
                $$ LANGUAGE plpgsql;
            ";
            _context.Database.ExecuteSqlRaw(sql);
        }

        public decimal GetTotalUnpaidFine(int memberId)
        {
            var result = _context.Database
                .SqlQueryRaw<decimal>("SELECT get_member_total_fine({0})", memberId)
                .ToList()
                .FirstOrDefault();

            return result;
        }

        public void PayFine(int fineId)
        {
            var fine = _fineRepository[fineId];
            if (fine != null)
            {
                fine.IsPaid = true;
                _fineRepository.Update(fineId, fine);
            }
        }

        public List<Fine> GetFineHistory(int memberId)
        {
            return _fineRepository.GetAll()?.Where(f => f.MemberId == memberId).OrderByDescending(f => f.CreatedDate).ToList() ?? new List<Fine>();
        }

        public List<Fine> GetAllPendingFines()
        {
            return _fineRepository.GetAll()?.Where(f => !f.IsPaid).ToList() ?? new List<Fine>();
        }
    }
}
