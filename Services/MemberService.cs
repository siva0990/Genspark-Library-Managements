using System;
using System.Collections.Generic;
using System.Linq;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Interfaces;
using LibraryManagementSystem.Repositories;
using LibraryManagementSystem.Misc;
using LibraryManagementSystem.Exceptions;

namespace LibraryManagementSystem.Services
{
    public class MemberService : IMemberService
    {
        IRepository<int, Member> _memberRepository;

        public MemberService()
        {
            _memberRepository = new MemberRepository();
        }

        public void AddMember(Member member)
        {
            if (GetMemberByPhone(member.PhoneNumber) != null)
                throw new MemberValidationException("A member with this phone number already exists.");
                
            if (GetMemberByEmail(member.Email) != null)
                throw new MemberValidationException("A member with this email address already exists.");

            member.Password = SecurityUtils.HashPassword(member.Password);
            _memberRepository.Create(member);
        }

        public List<Member> GetAllMembers()
        {
            return _memberRepository.GetAll() ?? new List<Member>();
        }

        public Member? GetMemberByPhone(string phone)
        {
            return _memberRepository.GetAll()?.FirstOrDefault(m => m.PhoneNumber == phone);
        }

        public Member? GetMemberByEmail(string email)
        {
            return _memberRepository.GetAll()?.FirstOrDefault(m => m.Email == email);
        }

        public void UpdateMemberStatus(int memberId, MemberStatus status)
        {
            var member = _memberRepository[memberId];
            if (member != null)
            {
                member.Status = status;
                _memberRepository.Update(memberId, member);
            }
        }

        public void DeactivateMember(int memberId)
        {
            UpdateMemberStatus(memberId, MemberStatus.Deactivated);
        }

        public Member? Login(string username, string password)
        {
            string hashed = SecurityUtils.HashPassword(password);
            return _memberRepository.GetAll()?.FirstOrDefault(m => m.Username == username && m.Password == hashed);
        }
    }
}
