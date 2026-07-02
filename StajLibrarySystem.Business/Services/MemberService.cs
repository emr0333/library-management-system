using StajLibrarySystem.Core;
using StajLibrarySystem.DataAccess.Repositories;

namespace StajLibrarySystem.Business.Services
{
    public class MemberService:IMemberService
    {
        private readonly IMemberRepository _memberRepository;

        public MemberService(IMemberRepository memberRepository)
        {
            _memberRepository = memberRepository;
        }

        public IEnumerable<Member> GetAll()
        {
            return _memberRepository.GetAll();
        }

        public Member? GetById(int id)
        {
            return _memberRepository.GetById(id);
        }

        public void Add(Member member)
        {
            ValidateMember(member);

            _memberRepository.Add(member);
        }

        public void Update(Member member)
        {
            ValidateMember(member);

            _memberRepository.Update(member);
        }

        public void Delete(int id)
        {
            var member = _memberRepository.GetById(id);

            if (member == null)
            {
                throw new InvalidOperationException("Member not found.");
            }

            _memberRepository.Delete(member);
        }

        private static void ValidateMember(Member member)
        {
            if (string.IsNullOrWhiteSpace(member.FirstName))
            {
                throw new InvalidOperationException("Member first name cannot be empty");
            }

            if (string.IsNullOrWhiteSpace(member.LastName))
            {
                throw new InvalidOperationException("Member last name cannot be empty");
            }

            if (string.IsNullOrWhiteSpace(member.Email))
            {
                throw new InvalidOperationException("\"Member email address cannot be empty.\"");
            }


        }
    }
}
