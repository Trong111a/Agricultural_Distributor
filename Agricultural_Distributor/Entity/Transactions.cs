using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Agricultural_Distributor.Entity
{
    internal class Transactions
    {
        private string transactionId;
        private string? employeeId;
        private string receiptId;
        private string customerId;
        private string deliveryAddress;
        private DateTime DateOfImplementation;
        private int repayment;

        public string TransactionId { get => transactionId; set => transactionId = value; }
        public string? EmployeeId { get => employeeId; set => employeeId = value; }
        public string ReceiptId { get => receiptId; set => receiptId = value; }
        public string CustomerId { get => customerId; set => customerId = value; }
        public string DeliveryAddress { get => deliveryAddress; set => deliveryAddress = value; }
        public DateTime DateOfImplementation1 { get => DateOfImplementation; set => DateOfImplementation = value; }
        public int Repayment { get => repayment; set => repayment = value; }

        public Transactions() { }

        public Transactions(string transactionId, string? employeeId, string receiptId, string customerId, string deliveryAddress, DateTime dateOfImplementation, int repayment)
        {
            TransactionId = transactionId;
            EmployeeId = employeeId;
            ReceiptId = receiptId;
            CustomerId = customerId;
            DeliveryAddress = deliveryAddress;
            DateOfImplementation = dateOfImplementation;
            Repayment = repayment;
        }

        public Transactions(string transactionId, string? employeeId, string receiptId, string customerId)
        {
            TransactionId = transactionId;
            EmployeeId = employeeId;
            ReceiptId = receiptId;
            CustomerId = customerId;
        }
    }
}
