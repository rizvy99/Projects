using System.ComponentModel.DataAnnotations;
using ShopSphereDAL.Models;
namespace ShopSphereAPI.DTOs;

public class UpdatePaymentStatusRequest
{
    [EnumDataType(typeof(PaymentStatus))]
    public PaymentStatus Status { get; set; }
}




