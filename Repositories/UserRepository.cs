namespace IterableExample.Repositories

{
    
    using IterableProjectCs.Models;
    using System.Collections.Generic;

    public static class UserRepository
    {
        // Bellek içinde tutulan kullanıcı listesi
        private static List<User> _users = new List<User>();

        // Yeni kullanıcıları listeye ekleyen metot
        public static void AddUsers(IEnumerable<User> newUsers)
        {
            _users.AddRange(newUsers);
        }

        // Tüm kullanıcıları döndüren *iterator* metot
        public static IEnumerable<User> GetAllUsers()
        {
            // 'yield return' her seferinde bir kullanıcı döndürür
            foreach (var user in _users)
            {
                yield return user;
            }
            // Not: yield return sayesinde, liste kopyalanmadan 
            // çağıran tarafa kullanıcılar teker teker iletilir.
        }
    }
}
