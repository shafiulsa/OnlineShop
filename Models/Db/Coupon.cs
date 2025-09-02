using System;

namespace OnlineShop.Models.Db;

public class Coupon
{
    public int ID { get; set; }
    public string Code { get; set; } = null!;
    public decimal Discount { get; set; }
}
