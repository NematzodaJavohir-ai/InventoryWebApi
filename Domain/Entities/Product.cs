using System;

namespace Domain.Entities;

public class Product
{
  public int Id{get;set;}
  public string Name{get;set;}=string.Empty;
  public decimal Price {get;set;}
  public int QuantityInStock{get;set;}
  //
  public int CategoryId{get;set;}
  public Category Category{get;set;}=null!;
  public int SupplierId{get;set;}
  public Supplier Supplier{get;set;}=null!;

  public ICollection<Sale> Sales{get;set;}=new List<Sale>();
  public ICollection<StockAdjustment> StockAdjustments{get;set;}=new List<StockAdjustment>();

}
