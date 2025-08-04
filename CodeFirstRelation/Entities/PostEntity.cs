using System;
namespace CodeFirstRelation.Entities
{
	public class PostEntity
	{
        public int Id { get; set; }          // Primary key, auto-increment
        public string Title { get; set; }    // Post title
        public string Content { get; set; }  // Post content

        // Foreign Key (Post'un hangi kullanıcıya ait olduğunu belirtir)
        public int UserId { get; set; }

        // Navigation Property (Bir post sadece bir kullanıcıya ait olur)
        public UserEntity User { get; set; }
    }
}

