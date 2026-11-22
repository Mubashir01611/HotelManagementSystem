using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using HotelAPI.Entities;
using HotelAPI.Enum;

public class Users
{
    [Key]
    public int UserID { get; set; }

    [Required, MaxLength(100)]
    public string FullName { get; set; }

    [Required, EmailAddress, MaxLength(100)]
    public string Email { get; set; }

    [Required]
     public byte[] PasswordHash { get; set; }
    public byte[] PasswordSalt { get; set; }

    [Required ]
    public UserRole Role { get; set; } = UserRole.Customer; // Admin, Customer

    [MaxLength(15)]
    public string PhoneNumber { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    // Soft delete: the row is kept so bookings, complaints and revenue history stay intact.
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAt { get; set; }

    // Navigation Property: A user can have multiple bookings, complaints and single review
    public ICollection<Bookings> Bookings { get; set; }
    public ICollection<Complaints> Complaints { get; set; }
    public Reviews Reviews { get; set; }
}
