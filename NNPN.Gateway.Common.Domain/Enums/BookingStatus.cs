namespace NNPN.Gateway.Common.Domain.Enums
{
    public enum BookingStatus
    {
        Error = 400,  // Booking Lỗi

        Reservation = 100,  // Giữ chỗ        
        Cancel = 200,  // Huỷ        

        IssueTicket = 300,  //Đã xuất vé & Thanh toan
        IssueTicketFail = 304,  // Xuất vé lỗi
        Update = 310,  //,500, // Cập nhật thông tin Booking sau khi xuat ve // can thanh toan
        Payment = 320,  //600, // Thanh toán cho chi phí thay đổi booking // thanh day du        
        Refund = 330,  // Refund after paid
        VoidTicket = 350,  //700, // Thanh toán cho chi phí thay đổi booking    
        MPayment = 329, // Trạng thái thanh toán được update bằng tay    
        MRefund = 339,  // Trạng thái hoàn vé được update bằng tay
        MVoidTicket = 359,  // Trạng thái void vé được update bằng tay		
    }
}