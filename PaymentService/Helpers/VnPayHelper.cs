using System.Globalization;
using System.Net;
using System.Security.Cryptography;
using System.Text;

namespace PaymentService.Helpers
{
    public static class VnPayHelper
    {
        public static string HmacSHA512(string key, string inputData)
        {
            var keyBytes = Encoding.UTF8.GetBytes(key);
            var inputBytes = Encoding.UTF8.GetBytes(inputData);

            using var hmac = new HMACSHA512(keyBytes);
            var hashBytes = hmac.ComputeHash(inputBytes);

            return BitConverter.ToString(hashBytes)
                .Replace("-", "")
                .ToLower();
        }

        public static string BuildQueryString(SortedList<string, string> parameters, bool encodeValue = true)
        {
            var query = new StringBuilder();

            foreach (var item in parameters)
            {
                if (!string.IsNullOrEmpty(item.Value))
                {
                    if (query.Length > 0)
                    {
                        query.Append('&');
                    }

                    query.Append(WebUtility.UrlEncode(item.Key));
                    query.Append('=');

                    if (encodeValue)
                    {
                        query.Append(WebUtility.UrlEncode(item.Value));
                    }
                    else
                    {
                        query.Append(item.Value);
                    }
                }
            }

            return query.ToString();
        }

        public static string CreatePaymentUrl(
            string paymentUrl,
            string hashSecret,
            SortedList<string, string> parameters)
        {
            var signData = BuildQueryString(parameters, encodeValue: true);
            var secureHash = HmacSHA512(hashSecret, signData);

            var paymentQuery = BuildQueryString(parameters, encodeValue: true);

            return $"{paymentUrl}?{paymentQuery}&vnp_SecureHash={secureHash}";
        }

        public static bool ValidateSignature(
            Dictionary<string, string> vnpayData,
            string hashSecret)
        {
            if (!vnpayData.TryGetValue("vnp_SecureHash", out var secureHash))
            {
                return false;
            }

            var filteredData = new SortedList<string, string>();

            foreach (var item in vnpayData)
            {
                if (!string.IsNullOrEmpty(item.Value)
                    && item.Key.StartsWith("vnp_")
                    && item.Key != "vnp_SecureHash"
                    && item.Key != "vnp_SecureHashType")
                {
                    filteredData.Add(item.Key, item.Value);
                }
            }

            var signData = BuildQueryString(filteredData, encodeValue: true);
            var checkHash = HmacSHA512(hashSecret, signData);

            return string.Equals(checkHash, secureHash, StringComparison.OrdinalIgnoreCase);
        }

        public static string CreateOrderInfo(int paymentId, int appointmentId)
        {
            return $"Thanh toan lich kham #{appointmentId} - Payment #{paymentId}";
        }

        public static string CreateTxnRef(int paymentId)
        {
            return paymentId.ToString(CultureInfo.InvariantCulture);
        }
    }
}