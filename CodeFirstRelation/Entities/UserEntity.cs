using System;
namespace CodeFirstRelation.Entities
{
	public class UserEntity
	{
        public int Id { get; set; }          // Primary key, auto-increment
        public string Username { get; set; } // User's username
        public string Email { get; set; }    // User's email address

        // Navigation Property (Bir kullanıcının birden fazla postu olabilir)
        public ICollection<PostEntity> Posts { get; set; }
    }
}

