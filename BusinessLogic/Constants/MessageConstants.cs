using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic.Constants
{
    public static class MessageConstants
    {
        public const string InvalidLogin = "Tên đăng nhập hoặc mật khẩu không đúng.";
        public const string Unauthorized = "Bạn không có quyền thực hiện chức năng này.";
        public const string ContractNotFound = "Không tìm thấy hợp đồng.";
        public const string ContractTitleInvalid = "Tiêu đề hợp đồng phải từ 5 đến 100 ký tự và không chứa @, #, $, %, ^.";
        public const string PropertyTypeInvalid = "Loại bất động sản phải là Residential, Commercial hoặc Land.";
        public const string SigningDateInvalid = "Ngày ký không được lớn hơn ngày hiện tại.";
        public const string ExpirationDateInvalid = "Ngày hết hạn phải sau ngày ký.";
        public const string ValueInvalid = "Giá trị hợp đồng phải lớn hơn 1000.";
        public const string BrokerInvalid = "Môi giới không hợp lệ.";
    }
}
