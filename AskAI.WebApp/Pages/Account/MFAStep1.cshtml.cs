using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using AskAI.DAL.Entities;
using AskAI.DAL.Services;
using QRCoder;
using System.Drawing;
using System.Drawing.Imaging;

namespace AskAI.WebApp.Pages.Account
{
    [Authorize]
    public class MFAStep1Model : PageModel
    {
        private readonly UserService _userService;
        [BindProperty]
        public string ImgSrc { get; set; }
        [BindProperty]
        public string MFASecret { get; set; }   
        public MFAStep1Model(UserService userService)
        {
            _userService = userService;
        }
        public void OnGet()
        {
            DAL.Entities.User user = _userService.GetUserByAuthId(User.Identity.Name);

            if (String.IsNullOrEmpty(user.MFASecret) || user.MFASecret == "")
            {
                string userTOTPSecret = TOTPGenerator.GenerateTOTPSecret();
                user.MFASecret = userTOTPSecret;
            }

            // Replace with your TOTP secret
            string totpSecret = user.MFASecret;

            // Generate the TOTP URI for the QR code
            string totpUri = $"otpauth://totp/AskAI:" + user.Email + "?secret=" + totpSecret + "&issuer=AskAI";

            // Create a QR code
            QRCodeGenerator qrGenerator = new QRCodeGenerator();
            QRCodeData qrCodeData = qrGenerator.CreateQrCode(totpUri, QRCodeGenerator.ECCLevel.Q);
            QRCode qrCode = new QRCode(qrCodeData);

            // Convert the QR code to a base64-encoded image
            Bitmap qrCodeImage = qrCode.GetGraphic(20);

            ImgSrc = ConvertBitmapToBase64(qrCodeImage);
            MFASecret =user.MFASecret;
        }
        public IActionResult OnPost()
        {
            ModelState.Remove("ImgSrc");
            if(ModelState.IsValid)
            {
                DAL.Entities.User user = _userService.GetUserByAuthId(User.Identity.Name);
                user.MFASecret = MFASecret; //ensures we use the scanned code rather than the db value as it may have been generated onload
                _userService.UpdateUser(user.Id, user);
                return RedirectToPage("MFAStep2"); //go to Step2 to test the code, if it works then we can enable MFA
            }
            return Page();
        }
        public static string GenerateQRCode(string text)
        {
            // Create a QRCodeGenerator instance
            QRCodeGenerator qrGenerator = new QRCodeGenerator();

            // Generate a QR code data object
            QRCodeData qrCodeData = qrGenerator.CreateQrCode(text, QRCodeGenerator.ECCLevel.Q);

            // Create a QR code image
            QRCode qrCode = new QRCoder.  QRCode(qrCodeData); // Note the full namespace 'QRCoder.QRCode'
            Bitmap qrCodeImage = qrCode.GetGraphic(20);

            // Convert the bitmap to a base64-encoded string
            string qrCodeBase64 = ConvertBitmapToBase64(qrCodeImage);

            return qrCodeBase64;
        }

        private static string ConvertBitmapToBase64(Bitmap image)
        {
            using (MemoryStream ms = new MemoryStream())
            {
                image.Save(ms, ImageFormat.Png);
                byte[] imageBytes = ms.ToArray();
                return "data:image/png;base64," + Convert.ToBase64String(imageBytes);
            }
        }
    }
}
