using System;

namespace Domain.Entities;

public class Sale
{
  public int Id {get;set;}

  public int ProductId{get;set;}
  public Product Product{get;set;}=null!;
  public int QuantitySold{get;set;}
  public DateTime SaleDate{get;set;}
}
