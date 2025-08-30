using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace OnlineShop.Models.Db;

[Table("ProductGalery")]

public partial class ProductGalery
{
    [Key]
    public int Id { get; set; }

    public int? ProductId { get; set; }

    [StringLength(50)]
    public string? ImageName { get; set; }
}
