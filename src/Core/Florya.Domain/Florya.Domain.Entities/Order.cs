using System.Collections.Generic;

namespace Florya.Domain.Entities;

public class Order : BaseEntity
{
	public string AppUserId { get; set; } = null;

	public string FirstName { get; set; } = null;

	public string LastName { get; set; } = null;

	public string Email { get; set; } = null;

	public string? Phone { get; set; }

	public string Address { get; set; } = null;

	public string City { get; set; } = null;

	public string Country { get; set; } = null;

	public string? PostalCode { get; set; }

	public decimal TotalPrice { get; set; }

	public string Status { get; set; } = "Pending";

	public List<OrderItem> Items { get; set; } = new List<OrderItem>();
}
