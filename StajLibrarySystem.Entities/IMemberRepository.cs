using StajLibrarySystem.Core;

namespace StajLibrarySystem.Core
{
    public interface IMemberRepository
    {
        IEnumerable<Member> GetAll();
        Member? GetById(int id);//"?" Nullable reference type

        void Add(Member member);
        void Update(Member member);
        void Delete(Member member);

    }
    
    }

