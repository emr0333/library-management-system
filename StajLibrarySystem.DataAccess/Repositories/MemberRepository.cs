using Microsoft.EntityFrameworkCore;
using StajLibrarySystem.Core;

namespace StajLibrarySystem.DataAccess.Repositories
{
    public class MemberRepository:IMemberRepository
    {
        private readonly AppDbContext _context;

        public MemberRepository(AppDbContext context)
        {
            _context = context;
        }
        public IEnumerable<Member> GetAll()
        {
            return _context.Members
                .Include(m => m.Borrowings)
                .AsNoTracking()
                .ToList();
        }

        public Member? GetById(int id)
        {
            return _context.Members
                .Include(m => m.Borrowings)
                .FirstOrDefault(m => m.Id == id);
        }

        public void Add(Member member)
        {
            _context.Members.Add(member);
            _context.SaveChanges();
        }

        public void Update(Member member)
        {
            _context.Members.Update(member);
            _context.SaveChanges();
        }

        public void Delete(Member member)
        {
            _context.Members.Remove(member);
            _context.SaveChanges();
        }



    }
}
