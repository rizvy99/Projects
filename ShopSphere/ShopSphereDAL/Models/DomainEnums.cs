namespace ShopSphereDAL.Models;

public enum OrderStatus { Pending, Confirmed, Processing, ReadyForPickup, OutForDelivery, Delivered, Cancelled }
public enum PaymentStatus { Pending, Successful, Failed, Refunded }
public enum DeliveryStatus { NotScheduled, Scheduled, PickedUp, InTransit, Delivered, Cancelled }



