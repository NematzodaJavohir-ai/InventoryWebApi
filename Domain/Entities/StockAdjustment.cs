using System;

namespace Domain.Entities;

public class StockAdjustment
{
  public int Id {get;set;}
  public int ProductId{get;set;}
  public Product Product{get;set;}=null!;
  public int AdjustmentAmount{get;set;}
  public string Reason{get;set;}=string.Empty;
  public DateTime  AdjustmentDate{get;set;}

}
