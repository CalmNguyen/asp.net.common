using System.ComponentModel;

namespace NNPN.Gateway.Common.Domain.Enums
{
	public enum HistoryActionType
	{
        [Description("Khác")]
        Other = 999,
        [Description("Tạo giữ chỗ")]
		CreatePNR = 0,
		[Description("Xuất vé - Thanh toán")]
		IssueTicket = 1,
		[Description("Thêm dịch vụ")]
		ModifyAncillary = 2,
		[Description("Thêm chỗ ngồi")]
		ModifySeat = 3,
		[Description("Thay đổi chuyến bay")]
		ModifyRoute = 4,
		[Description("Huỷ đặt chỗ")]
		Cancel = 5,
		[Description("Hoàn vé")]
		Refund = 6,
		[Description("Cập nhật thông tin Passport")]
		ModifyPassport = 7,
		[Description("Void vé")]
		Void = 8,
		[Description("Huỷ hành trình")]
		CancelRoute = 9,
		[Description("Cập nhật thông tin khách")]
		UpdatePassengerInfo = 10,
		[Description("Thay đổi thông tin")]
		ChangeOtherInfo = 11,
		[Description("Cập nhật thẻ thành viên")]
		UpdateLoyaltyInfo = 12,
		[Description("Tách PNR")]
		SplitPNR = 13,
        [Description("Thay đổi thông tin liên hệ")]
        UpdateContactInfo = 14,
        [Description("Tạo vé và thanh toán")]
        CreateAndIssueTicket = 15,
        [Description("Thêm chuyến bay")]
        ModifyAddRoute = 16,
        [Description("Thêm em bé")]
        AddInfant = 17,
        [Description("Thêm ghi chú")]
        AddNote = 18,
        [Description("Thêm mã CA")]
        AddCACode = 19,
    }
}