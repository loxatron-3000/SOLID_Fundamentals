
namespace SOLID_Fundamentals
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    //srp


    public class OrderProcessor
    {
        
            private readonly OrderRepository _orderRepository;

            private readonly IPaymentProcessor _paymentProcessor;

            public OrderProcessor(OrderRepository orderRepository, IPaymentProcessor paymentProcessor)
            {
                _orderRepository = orderRepository;
                _paymentProcessor = paymentProcessor;
            }

            public void ProcessOrder(int orderId)
            {
                var order = _orderRepository.GetOrderById(orderId);
                if (order != null)
                {
                    if (order.TotalAmount <= 0)
                        throw new Exception("Invalid order amount");

              
                    _paymentProcessor.ProcessPayment(order);
                    Console.WriteLine($"Order {orderId} processed");
                }
            }
        
    }
    public class OrderRepository
    {
        private List<Order> orders = new List<Order>();

        public void AddOrder(Order order)
        {
            orders.Add(order);
        }

        public Order GetOrderById(int orderId)
        {
            return orders.FirstOrDefault(o => o.Id == orderId);
        }
    }

    public class ReportService
    {
        public void GenerateMonthlyReport(List<Order> orders)
        {
            decimal totalRevenue = orders.Sum(o => o.TotalAmount);
            int totalOrders = orders.Count;
            Console.WriteLine($"Monthly Report: {totalOrders} orders, Revenue: {totalRevenue:C}");
        }
    }


}
