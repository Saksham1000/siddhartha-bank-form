using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SiddharthaBankForm.Models;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.Versioning;

namespace SiddharthaBankForm.Controllers
{
    [SupportedOSPlatform("windows")]
    public class AccountController : Controller
    {
        public IActionResult OpenAccount()
        {
            var model = new AccountOpeningViewModel();
            LoadDropdowns();
            GenerateCaptcha();
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult OpenAccount(AccountOpeningViewModel model)
        {
            // Validate Captcha
            string? sessionCaptcha = HttpContext.Session.GetString("CaptchaCode");
            if (string.IsNullOrEmpty(sessionCaptcha) ||
                !string.Equals(model.Captcha, sessionCaptcha, StringComparison.OrdinalIgnoreCase))
            {
                ModelState.AddModelError("Captcha", "Invalid captcha code");
            }

            if (!ModelState.IsValid)
            {
                LoadDropdowns();
                GenerateCaptcha();
                return View(model);
            }

            TempData["SuccessMessage"] = "Preliminary form submitted successfully!";
            return RedirectToAction("FullAccountForm");
        }

        public IActionResult FullAccountForm()
        {
            return View();
        }

        [SupportedOSPlatform("windows")]
        public IActionResult GetCaptchaImage()
        {
            string captchaCode = GenerateRandomCode(5);
            HttpContext.Session.SetString("CaptchaCode", captchaCode);

            using var bitmap = new Bitmap(150, 50);
            using var graphics = Graphics.FromImage(bitmap);
            
            graphics.Clear(Color.White);

            var random = new Random();
            using var noisePen = new Pen(Color.LightGray, 1);
            for (int i = 0; i < 10; i++)
            {
                int x1 = random.Next(bitmap.Width);
                int y1 = random.Next(bitmap.Height);
                int x2 = random.Next(bitmap.Width);
                int y2 = random.Next(bitmap.Height);
                graphics.DrawLine(noisePen, x1, y1, x2, y2);
            }

            using var font = new Font("Arial", 20, FontStyle.Bold | FontStyle.Italic);
            graphics.DrawString(captchaCode, font, Brushes.Black, 10, 10);

            for (int i = 0; i < 100; i++)
            {
                int x = random.Next(bitmap.Width);
                int y = random.Next(bitmap.Height);
                bitmap.SetPixel(x, y, Color.Gray);
            }

            using var stream = new MemoryStream();
            bitmap.Save(stream, ImageFormat.Png);
            return File(stream.ToArray(), "image/png");
        }

        private void LoadDropdowns()
        {
            ViewBag.Products = new List<SelectListItem>
            {
                new SelectListItem { Value = "Siddhartha Bachat-SVNR", Text = "Siddhartha Bachat-SVNR", Selected = true },
                new SelectListItem { Value = "Siddhartha Platinum Bachat-SVPS", Text = "Siddhartha Platinum Bachat-SVPS" },
                new SelectListItem { Value = "Siddhartha Mero Share Khata-SVMB", Text = "Siddhartha Mero Share Khata-SVMB" },
                new SelectListItem { Value = "Siddhartha Remit Account-SVRM", Text = "Siddhartha Remit Account-SVRM" },
                new SelectListItem { Value = "Siddhartha Bal Bachat-SVBB", Text = "Siddhartha Bal Bachat-SVBB" },
                new SelectListItem { Value = "Siddhartha Nari Bachat-SVNB", Text = "Siddhartha Nari Bachat-SVNB" },
                new SelectListItem { Value = "Siddhartha Jeevan Surakshya Bachat Khata-SVJS", Text = "Siddhartha Jeevan Surakshya Bachat Khata-SVJS" },
                new SelectListItem { Value = "SIDDHARTHA PROFESSIONAL ACCOUNT-SPSA", Text = "SIDDHARTHA PROFESSIONAL ACCOUNT-SPSA" },
                new SelectListItem { Value = "BRANCHLESS BANKING ACCOUNT-SVBL", Text = "BRANCHLESS BANKING ACCOUNT-SVBL" },
                new SelectListItem { Value = "SIDDHARTHA JESTHA NAGARIK BACHAT-SVJB", Text = "SIDDHARTHA JESTHA NAGARIK BACHAT-SVJB" },
                new SelectListItem { Value = "SIDDHARTHA SAJILO BACHAT KHATA-SVSA", Text = "SIDDHARTHA SAJILO BACHAT KHATA-SVSA" },
                new SelectListItem { Value = "SIDDHARTHA SUPER SALARY-SVSS", Text = "SIDDHARTHA SUPER SALARY-SVSS" },
                new SelectListItem { Value = "STAFF SAVINGS ACCOUNT-SVST", Text = "STAFF SAVINGS ACCOUNT-SVST" },
                new SelectListItem { Value = "CURRENT ACCOUNT-CANR", Text = "CURRENT ACCOUNT-CANR" },
                new SelectListItem { Value = "CURRENT CALL ACCOUNT-CLNR", Text = "CURRENT CALL ACCOUNT-CLNR" },
                new SelectListItem { Value = "CURRENT CALL ACCOUNT QUARTERLY-CLQI", Text = "CURRENT CALL ACCOUNT QUARTERLY-CLQI" },
                new SelectListItem { Value = "Siddhartha Social Security Saving Account-SSVA", Text = "Siddhartha Social Security Saving Account-SSVA" },
                new SelectListItem { Value = "SIDDHARTHA GEN-Z SAVING ACCOUNT-SVZA", Text = "SIDDHARTHA GEN-Z SAVING ACCOUNT-SVZA" },
                new SelectListItem { Value = "SIDDHARTHA PRIORITY SAVINGS ACCOUNT-SPSV", Text = "SIDDHARTHA PRIORITY SAVINGS ACCOUNT-SPSV" },
                new SelectListItem { Value = "SIDDHARTHA PRIORITY CURRENT ACCOUNT-SPCV", Text = "SIDDHARTHA PRIORITY CURRENT ACCOUNT-SPCV" },
                new SelectListItem { Value = "Siddhartha Platinum Plus saving Account - SPPS", Text = "Siddhartha Platinum Plus saving Account - SPPS" },
                new SelectListItem { Value = "RECURRING FIXED DEPOSIT FOR SBL STAFF- RFFD", Text = "RECURRING FIXED DEPOSIT FOR SBL STAFF- RFFD" },
                new SelectListItem { Value = "Siddhartha Pay & Save Account - P (Parents Account)", Text = "Siddhartha Pay & Save Account - P (Parents Account)" },
                new SelectListItem { Value = "Siddhartha Pay & Save Account - C (Child Account)", Text = "Siddhartha Pay & Save Account - C (Child Account)" },
                new SelectListItem { Value = "SBL PREMIUM REMIT SAVING ACCOUNT-SVRMP", Text = "SBL PREMIUM REMIT SAVING ACCOUNT-SVRMP" },
                new SelectListItem { Value = "NON-OPERATING ACCOUNT-NOOP", Text = "NON-OPERATING ACCOUNT-NOOP" },
                new SelectListItem { Value = "Siddhartha Investors Savings Account-SISA", Text = "Siddhartha Investors Savings Account-SISA" },
                new SelectListItem { Value = "SIDDHARTHA SMART SALARY ACCOUNT-SSSA", Text = "SIDDHARTHA SMART SALARY ACCOUNT-SSSA" },
                new SelectListItem { Value = "PORTFOLIO MGMT CALL ACCOUNT (SCL)-CLPM", Text = "PORTFOLIO MGMT CALL ACCOUNT (SCL)-CLPM" }
            };

            ViewBag.ApplyingFromOptions = new List<SelectListItem>
            {
                new SelectListItem { Value = "", Text = "Select any one" },
                new SelectListItem { Value = "Inside the Country", Text = "Inside the Country" },
                new SelectListItem { Value = "Outside the Country", Text = "Outside the Country" }
            };

            ViewBag.Countries = GetCountryList();
            ViewBag.ContactMediums = new List<SelectListItem>
            {
                new SelectListItem { Value = "None", Text = "None" },
                new SelectListItem { Value = "Viber", Text = "Viber" },
                new SelectListItem { Value = "Whatsapp", Text = "Whatsapp" },
                new SelectListItem { Value = "WeChat", Text = "WeChat" },
                new SelectListItem { Value = "Skype", Text = "Skype" }
            };

            ViewBag.NRNOptions = new List<SelectListItem>
            {
                new SelectListItem { Value = "No", Text = "No" },
                new SelectListItem { Value = "Yes", Text = "Yes" }
            };

            ViewBag.Districts = GetDistrictList();
        }

        private List<SelectListItem> GetCountryList()
        {
            return new List<SelectListItem>
            {
                new SelectListItem { Value = "", Text = "Select Country" },
                new SelectListItem { Value = "Afghanistan", Text = "Afghanistan" },
                new SelectListItem { Value = "Albania", Text = "Albania" },
                new SelectListItem { Value = "Algeria", Text = "Algeria" },
                new SelectListItem { Value = "American Samoa", Text = "American Samoa" },
                new SelectListItem { Value = "Andorra", Text = "Andorra" },
                new SelectListItem { Value = "Angola", Text = "Angola" },
                new SelectListItem { Value = "Anguilla", Text = "Anguilla" },
                new SelectListItem { Value = "Antarctica", Text = "Antarctica" },
                new SelectListItem { Value = "Antigua and Barbuda", Text = "Antigua and Barbuda" },
                new SelectListItem { Value = "Argentina", Text = "Argentina" },
                new SelectListItem { Value = "Armenia", Text = "Armenia" },
                new SelectListItem { Value = "Aruba", Text = "Aruba" },
                new SelectListItem { Value = "Australia", Text = "Australia" },
                new SelectListItem { Value = "Austria", Text = "Austria" },
                new SelectListItem { Value = "Azerbaijan", Text = "Azerbaijan" },
                new SelectListItem { Value = "Bahamas", Text = "Bahamas" },
                new SelectListItem { Value = "Bahrain", Text = "Bahrain" },
                new SelectListItem { Value = "Bangladesh", Text = "Bangladesh" },
                new SelectListItem { Value = "Barbados", Text = "Barbados" },
                new SelectListItem { Value = "Belarus", Text = "Belarus" },
                new SelectListItem { Value = "Belgium", Text = "Belgium" },
                new SelectListItem { Value = "Belize", Text = "Belize" },
                new SelectListItem { Value = "Benin", Text = "Benin" },
                new SelectListItem { Value = "Bermuda", Text = "Bermuda" },
                new SelectListItem { Value = "Bhutan", Text = "Bhutan" },
                new SelectListItem { Value = "Bolivia", Text = "Bolivia" },
                new SelectListItem { Value = "Bosnia and Herzegovina", Text = "Bosnia and Herzegovina" },
                new SelectListItem { Value = "Botswana", Text = "Botswana" },
                new SelectListItem { Value = "Bouvet Island", Text = "Bouvet Island" },
                new SelectListItem { Value = "Brazil", Text = "Brazil" },
                new SelectListItem { Value = "British Indian Ocean Territory", Text = "British Indian Ocean Territory" },
                new SelectListItem { Value = "Brunei Darussalam", Text = "Brunei Darussalam" },
                new SelectListItem { Value = "Bulgaria", Text = "Bulgaria" },
                new SelectListItem { Value = "Burkina Faso", Text = "Burkina Faso" },
                new SelectListItem { Value = "Burundi", Text = "Burundi" },
                new SelectListItem { Value = "Cambodia", Text = "Cambodia" },
                new SelectListItem { Value = "Cameroon", Text = "Cameroon" },
                new SelectListItem { Value = "Canada", Text = "Canada" },
                new SelectListItem { Value = "Cape Verde", Text = "Cape Verde" },
                new SelectListItem { Value = "Cayman Islands", Text = "Cayman Islands" },
                new SelectListItem { Value = "Central African Republic", Text = "Central African Republic" },
                new SelectListItem { Value = "Chad", Text = "Chad" },
                new SelectListItem { Value = "Chile", Text = "Chile" },
                new SelectListItem { Value = "China", Text = "China" },
                new SelectListItem { Value = "Christmas Island", Text = "Christmas Island" },
                new SelectListItem { Value = "Cocos (Keeling) Islands", Text = "Cocos (Keeling) Islands" },
                new SelectListItem { Value = "Colombia", Text = "Colombia" },
                new SelectListItem { Value = "Comoros", Text = "Comoros" },
                new SelectListItem { Value = "Congo", Text = "Congo" },
                new SelectListItem { Value = "Cook Islands", Text = "Cook Islands" },
                new SelectListItem { Value = "Costa Rica", Text = "Costa Rica" },
                new SelectListItem { Value = "Croatia (Hrvatska)", Text = "Croatia (Hrvatska)" },
                new SelectListItem { Value = "Cuba", Text = "Cuba" },
                new SelectListItem { Value = "Cyprus", Text = "Cyprus" },
                new SelectListItem { Value = "Czech Republic", Text = "Czech Republic" },
                new SelectListItem { Value = "Denmark", Text = "Denmark" },
                new SelectListItem { Value = "Djibouti", Text = "Djibouti" },
                new SelectListItem { Value = "Dominica", Text = "Dominica" },
                new SelectListItem { Value = "Dominican Republic", Text = "Dominican Republic" },
                new SelectListItem { Value = "East Timor", Text = "East Timor" },
                new SelectListItem { Value = "Ecuador", Text = "Ecuador" },
                new SelectListItem { Value = "Egypt", Text = "Egypt" },
                new SelectListItem { Value = "El Salvador", Text = "El Salvador" },
                new SelectListItem { Value = "Equatorial Guinea", Text = "Equatorial Guinea" },
                new SelectListItem { Value = "Eritrea", Text = "Eritrea" },
                new SelectListItem { Value = "Estonia", Text = "Estonia" },
                new SelectListItem { Value = "Ethiopia", Text = "Ethiopia" },
                new SelectListItem { Value = "Falkland Islands (Malvinas)", Text = "Falkland Islands (Malvinas)" },
                new SelectListItem { Value = "Faroe Islands", Text = "Faroe Islands" },
                new SelectListItem { Value = "Fiji", Text = "Fiji" },
                new SelectListItem { Value = "Finland", Text = "Finland" },
                new SelectListItem { Value = "France", Text = "France" },
                new SelectListItem { Value = "France, Metropolitan", Text = "France, Metropolitan" },
                new SelectListItem { Value = "French Guiana", Text = "French Guiana" },
                new SelectListItem { Value = "French Polynesia", Text = "French Polynesia" },
                new SelectListItem { Value = "French Southern Territories", Text = "French Southern Territories" },
                new SelectListItem { Value = "Gabon", Text = "Gabon" },
                new SelectListItem { Value = "Gambia", Text = "Gambia" },
                new SelectListItem { Value = "Georgia", Text = "Georgia" },
                new SelectListItem { Value = "Germany", Text = "Germany" },
                new SelectListItem { Value = "Ghana", Text = "Ghana" },
                new SelectListItem { Value = "Gibraltar", Text = "Gibraltar" },
                new SelectListItem { Value = "Greece", Text = "Greece" },
                new SelectListItem { Value = "Greenland", Text = "Greenland" },
                new SelectListItem { Value = "Grenada", Text = "Grenada" },
                new SelectListItem { Value = "Guadeloupe", Text = "Guadeloupe" },
                new SelectListItem { Value = "Guam", Text = "Guam" },
                new SelectListItem { Value = "Guatemala", Text = "Guatemala" },
                new SelectListItem { Value = "Guernsey", Text = "Guernsey" },
                new SelectListItem { Value = "Guinea", Text = "Guinea" },
                new SelectListItem { Value = "Guinea-Bissau", Text = "Guinea-Bissau" },
                new SelectListItem { Value = "Guyana", Text = "Guyana" },
                new SelectListItem { Value = "Haiti", Text = "Haiti" },
                new SelectListItem { Value = "Heard and Mc Donald Islands", Text = "Heard and Mc Donald Islands" },
                new SelectListItem { Value = "Honduras", Text = "Honduras" },
                new SelectListItem { Value = "Hong Kong", Text = "Hong Kong" },
                new SelectListItem { Value = "Hungary", Text = "Hungary" },
                new SelectListItem { Value = "Iceland", Text = "Iceland" },
                new SelectListItem { Value = "India", Text = "India" },
                new SelectListItem { Value = "Indonesia", Text = "Indonesia" },
                new SelectListItem { Value = "Iran (Islamic Republic of)", Text = "Iran (Islamic Republic of)" },
                new SelectListItem { Value = "Iraq", Text = "Iraq" },
                new SelectListItem { Value = "Ireland", Text = "Ireland" },
                new SelectListItem { Value = "Isle of Man", Text = "Isle of Man" },
                new SelectListItem { Value = "Israel", Text = "Israel" },
                new SelectListItem { Value = "Italy", Text = "Italy" },
                new SelectListItem { Value = "Ivory Coast", Text = "Ivory Coast" },
                new SelectListItem { Value = "Jamaica", Text = "Jamaica" },
                new SelectListItem { Value = "Japan", Text = "Japan" },
                new SelectListItem { Value = "Jersey", Text = "Jersey" },
                new SelectListItem { Value = "Jordan", Text = "Jordan" },
                new SelectListItem { Value = "Kazakhstan", Text = "Kazakhstan" },
                new SelectListItem { Value = "Kenya", Text = "Kenya" },
                new SelectListItem { Value = "Kiribati", Text = "Kiribati" },
                new SelectListItem { Value = "Korea, Democratic People's Republic of", Text = "Korea, Democratic People's Republic of" },
                new SelectListItem { Value = "Korea, Republic of", Text = "Korea, Republic of" },
                new SelectListItem { Value = "Kosovo", Text = "Kosovo" },
                new SelectListItem { Value = "Kuwait", Text = "Kuwait" },
                new SelectListItem { Value = "Kyrgyzstan", Text = "Kyrgyzstan" },
                new SelectListItem { Value = "Lao People's Democratic Republic", Text = "Lao People's Democratic Republic" },
                new SelectListItem { Value = "Latvia", Text = "Latvia" },
                new SelectListItem { Value = "Lebanon", Text = "Lebanon" },
                new SelectListItem { Value = "Lesotho", Text = "Lesotho" },
                new SelectListItem { Value = "Liberia", Text = "Liberia" },
                new SelectListItem { Value = "Libyan Arab Jamahiriya", Text = "Libyan Arab Jamahiriya" },
                new SelectListItem { Value = "Liechtenstein", Text = "Liechtenstein" },
                new SelectListItem { Value = "Lithuania", Text = "Lithuania" },
                new SelectListItem { Value = "Luxembourg", Text = "Luxembourg" },
                new SelectListItem { Value = "Macau", Text = "Macau" },
                new SelectListItem { Value = "Macedonia", Text = "Macedonia" },
                new SelectListItem { Value = "Madagascar", Text = "Madagascar" },
                new SelectListItem { Value = "Malawi", Text = "Malawi" },
                new SelectListItem { Value = "Malaysia", Text = "Malaysia" },
                new SelectListItem { Value = "Maldives", Text = "Maldives" },
                new SelectListItem { Value = "Mali", Text = "Mali" },
                new SelectListItem { Value = "Malta", Text = "Malta" },
                new SelectListItem { Value = "Marshall Islands", Text = "Marshall Islands" },
                new SelectListItem { Value = "Martinique", Text = "Martinique" },
                new SelectListItem { Value = "Mauritania", Text = "Mauritania" },
                new SelectListItem { Value = "Mauritius", Text = "Mauritius" },
                new SelectListItem { Value = "Mayotte", Text = "Mayotte" },
                new SelectListItem { Value = "Mexico", Text = "Mexico" },
                new SelectListItem { Value = "Micronesia, Federated States of", Text = "Micronesia, Federated States of" },
                new SelectListItem { Value = "Moldova, Republic of", Text = "Moldova, Republic of" },
                new SelectListItem { Value = "Monaco", Text = "Monaco" },
                new SelectListItem { Value = "Mongolia", Text = "Mongolia" },
                new SelectListItem { Value = "Montenegro", Text = "Montenegro" },
                new SelectListItem { Value = "Montserrat", Text = "Montserrat" },
                new SelectListItem { Value = "Morocco", Text = "Morocco" },
                new SelectListItem { Value = "Mozambique", Text = "Mozambique" },
                new SelectListItem { Value = "Myanmar", Text = "Myanmar" },
                new SelectListItem { Value = "Namibia", Text = "Namibia" },
                new SelectListItem { Value = "Nauru", Text = "Nauru" },
                new SelectListItem { Value = "Nepal", Text = "Nepal" },
                new SelectListItem { Value = "Netherlands", Text = "Netherlands" },
                new SelectListItem { Value = "Netherlands Antilles", Text = "Netherlands Antilles" },
                new SelectListItem { Value = "New Caledonia", Text = "New Caledonia" },
                new SelectListItem { Value = "New Zealand", Text = "New Zealand" },
                new SelectListItem { Value = "Nicaragua", Text = "Nicaragua" },
                new SelectListItem { Value = "Niger", Text = "Niger" },
                new SelectListItem { Value = "Nigeria", Text = "Nigeria" },
                new SelectListItem { Value = "Niue", Text = "Niue" },
                new SelectListItem { Value = "Norfolk Island", Text = "Norfolk Island" },
                new SelectListItem { Value = "Northern Mariana Islands", Text = "Northern Mariana Islands" },
                new SelectListItem { Value = "Norway", Text = "Norway" },
                new SelectListItem { Value = "Oman", Text = "Oman" },
                new SelectListItem { Value = "Pakistan", Text = "Pakistan" },
                new SelectListItem { Value = "Palau", Text = "Palau" },
                new SelectListItem { Value = "Palestine", Text = "Palestine" },
                new SelectListItem { Value = "Panama", Text = "Panama" },
                new SelectListItem { Value = "Papua New Guinea", Text = "Papua New Guinea" },
                new SelectListItem { Value = "Paraguay", Text = "Paraguay" },
                new SelectListItem { Value = "Peru", Text = "Peru" },
                new SelectListItem { Value = "Philippines", Text = "Philippines" },
                new SelectListItem { Value = "Pitcairn", Text = "Pitcairn" },
                new SelectListItem { Value = "Poland", Text = "Poland" },
                new SelectListItem { Value = "Portugal", Text = "Portugal" },
                new SelectListItem { Value = "Puerto Rico", Text = "Puerto Rico" },
                new SelectListItem { Value = "Qatar", Text = "Qatar" },
                new SelectListItem { Value = "Reunion", Text = "Reunion" },
                new SelectListItem { Value = "Romania", Text = "Romania" },
                new SelectListItem { Value = "Russian Federation", Text = "Russian Federation" },
                new SelectListItem { Value = "Rwanda", Text = "Rwanda" },
                new SelectListItem { Value = "Saint Kitts and Nevis", Text = "Saint Kitts and Nevis" },
                new SelectListItem { Value = "Saint Lucia", Text = "Saint Lucia" },
                new SelectListItem { Value = "Saint Vincent and the Grenadines", Text = "Saint Vincent and the Grenadines" },
                new SelectListItem { Value = "Samoa", Text = "Samoa" },
                new SelectListItem { Value = "San Marino", Text = "San Marino" },
                new SelectListItem { Value = "Sao Tome and Principe", Text = "Sao Tome and Principe" },
                new SelectListItem { Value = "Saudi Arabia", Text = "Saudi Arabia" },
                new SelectListItem { Value = "Senegal", Text = "Senegal" },
                new SelectListItem { Value = "Serbia", Text = "Serbia" },
                new SelectListItem { Value = "Seychelles", Text = "Seychelles" },
                new SelectListItem { Value = "Sierra Leone", Text = "Sierra Leone" },
                new SelectListItem { Value = "Singapore", Text = "Singapore" },
                new SelectListItem { Value = "Slovakia", Text = "Slovakia" },
                new SelectListItem { Value = "Slovenia", Text = "Slovenia" },
                new SelectListItem { Value = "Solomon Islands", Text = "Solomon Islands" },
                new SelectListItem { Value = "Somalia", Text = "Somalia" },
                new SelectListItem { Value = "South Africa", Text = "South Africa" },
                new SelectListItem { Value = "South Georgia", Text = "South Georgia" },
                new SelectListItem { Value = "South Sandwich Islands", Text = "South Sandwich Islands" },
                new SelectListItem { Value = "South Sudan", Text = "South Sudan" },
                new SelectListItem { Value = "Spain", Text = "Spain" },
                new SelectListItem { Value = "Sri Lanka", Text = "Sri Lanka" },
                new SelectListItem { Value = "St. Helena", Text = "St. Helena" },
                new SelectListItem { Value = "St. Pierre and Miquelon", Text = "St. Pierre and Miquelon" },
                new SelectListItem { Value = "Sudan", Text = "Sudan" },
                new SelectListItem { Value = "Suriname", Text = "Suriname" },
                new SelectListItem { Value = "Svalbard and Jan Mayen Islands", Text = "Svalbard and Jan Mayen Islands" },
                new SelectListItem { Value = "Swaziland", Text = "Swaziland" },
                new SelectListItem { Value = "Sweden", Text = "Sweden" },
                new SelectListItem { Value = "Switzerland", Text = "Switzerland" },
                new SelectListItem { Value = "Syrian Arab Republic", Text = "Syrian Arab Republic" },
                new SelectListItem { Value = "Taiwan", Text = "Taiwan" },
                new SelectListItem { Value = "Tajikistan", Text = "Tajikistan" },
                new SelectListItem { Value = "Tanzania, United Republic of", Text = "Tanzania, United Republic of" },
                new SelectListItem { Value = "Thailand", Text = "Thailand" },
                new SelectListItem { Value = "Togo", Text = "Togo" },
                new SelectListItem { Value = "Tokelau", Text = "Tokelau" },
                new SelectListItem { Value = "Tonga", Text = "Tonga" },
                new SelectListItem { Value = "Trinidad and Tobago", Text = "Trinidad and Tobago" },
                new SelectListItem { Value = "Tunisia", Text = "Tunisia" },
                new SelectListItem { Value = "Turkey", Text = "Turkey" },
                new SelectListItem { Value = "Turkmenistan", Text = "Turkmenistan" },
                new SelectListItem { Value = "Turks and Caicos Islands", Text = "Turks and Caicos Islands" },
                new SelectListItem { Value = "Tuvalu", Text = "Tuvalu" },
                new SelectListItem { Value = "Uganda", Text = "Uganda" },
                new SelectListItem { Value = "Ukraine", Text = "Ukraine" },
                new SelectListItem { Value = "United Arab Emirates", Text = "United Arab Emirates" },
                new SelectListItem { Value = "United Kingdom", Text = "United Kingdom" },
                new SelectListItem { Value = "United States", Text = "United States" },
                new SelectListItem { Value = "United States minor outlying islands", Text = "United States minor outlying islands" },
                new SelectListItem { Value = "Uruguay", Text = "Uruguay" },
                new SelectListItem { Value = "Uzbekistan", Text = "Uzbekistan" },
                new SelectListItem { Value = "Vanuatu", Text = "Vanuatu" },
                new SelectListItem { Value = "Vatican City State", Text = "Vatican City State" },
                new SelectListItem { Value = "Venezuela", Text = "Venezuela" },
                new SelectListItem { Value = "Vietnam", Text = "Vietnam" },
                new SelectListItem { Value = "Virgin Islands (British)", Text = "Virgin Islands (British)" },
                new SelectListItem { Value = "Virgin Islands (U.S.)", Text = "Virgin Islands (U.S.)" },
                new SelectListItem { Value = "Wallis and Futuna Islands", Text = "Wallis and Futuna Islands" },
                new SelectListItem { Value = "Western Sahara", Text = "Western Sahara" },
                new SelectListItem { Value = "Yemen", Text = "Yemen" },
                new SelectListItem { Value = "Zaire", Text = "Zaire" },
                new SelectListItem { Value = "Zambia", Text = "Zambia" },
                new SelectListItem { Value = "Zimbabwe", Text = "Zimbabwe" }
            };
        }

        private List<SelectListItem> GetDistrictList()
        {
            return new List<SelectListItem>
            {
                new SelectListItem { Value = "", Text = "Select District" },
                new SelectListItem { Value = "Achham", Text = "Achham" },
                new SelectListItem { Value = "Arghakhanchi", Text = "Arghakhanchi" },
                new SelectListItem { Value = "Baglung", Text = "Baglung" },
                new SelectListItem { Value = "Baitadi", Text = "Baitadi" },
                new SelectListItem { Value = "Bajhang", Text = "Bajhang" },
                new SelectListItem { Value = "Bajura", Text = "Bajura" },
                new SelectListItem { Value = "Banke", Text = "Banke" },
                new SelectListItem { Value = "Bara", Text = "Bara" },
                new SelectListItem { Value = "Bardiya", Text = "Bardiya" },
                new SelectListItem { Value = "Bhaktapur", Text = "Bhaktapur" },
                new SelectListItem { Value = "Bhojpur", Text = "Bhojpur" },
                new SelectListItem { Value = "Chitwan", Text = "Chitwan" },
                new SelectListItem { Value = "Dadeldhura", Text = "Dadeldhura" },
                new SelectListItem { Value = "Dailekh", Text = "Dailekh" },
                new SelectListItem { Value = "Dang", Text = "Dang" },
                new SelectListItem { Value = "Darchula", Text = "Darchula" },
                new SelectListItem { Value = "Dhading", Text = "Dhading" },
                new SelectListItem { Value = "Dhankuta", Text = "Dhankuta" },
                new SelectListItem { Value = "Dhanusa", Text = "Dhanusa" },
                new SelectListItem { Value = "Dolakha", Text = "Dolakha" },
                new SelectListItem { Value = "Dolpa", Text = "Dolpa" },
                new SelectListItem { Value = "Doti", Text = "Doti" },
                new SelectListItem { Value = "East Rukum", Text = "East Rukum" },
                new SelectListItem { Value = "Gorkha", Text = "Gorkha" },
                new SelectListItem { Value = "Gulmi", Text = "Gulmi" },
                new SelectListItem { Value = "Humla", Text = "Humla" },
                new SelectListItem { Value = "Ilam", Text = "Ilam" },
                new SelectListItem { Value = "Jajarkot", Text = "Jajarkot" },
                new SelectListItem { Value = "Jhapa", Text = "Jhapa" },
                new SelectListItem { Value = "Jumla", Text = "Jumla" },
                new SelectListItem { Value = "Kailali", Text = "Kailali" },
                new SelectListItem { Value = "Kalikot", Text = "Kalikot" },
                new SelectListItem { Value = "Kanchanpur", Text = "Kanchanpur" },
                new SelectListItem { Value = "Kapilvastu", Text = "Kapilvastu" },
                new SelectListItem { Value = "Kaski", Text = "Kaski" },
                new SelectListItem { Value = "Kathmandu", Text = "Kathmandu" },
                new SelectListItem { Value = "Kavrepalanchok", Text = "Kavrepalanchok" },
                new SelectListItem { Value = "Khotang", Text = "Khotang" },
                new SelectListItem { Value = "Lalitpur", Text = "Lalitpur" },
                new SelectListItem { Value = "Lamjung", Text = "Lamjung" },
                new SelectListItem { Value = "Mahottari", Text = "Mahottari" },
                new SelectListItem { Value = "Makwanpur", Text = "Makwanpur" },
                new SelectListItem { Value = "Manang", Text = "Manang" },
                new SelectListItem { Value = "Morang", Text = "Morang" },
                new SelectListItem { Value = "Mugu", Text = "Mugu" },
                new SelectListItem { Value = "Mustang", Text = "Mustang" },
                new SelectListItem { Value = "Myagdi", Text = "Myagdi" },
                new SelectListItem { Value = "NAWALPARASI EAST", Text = "NAWALPARASI EAST" },
                new SelectListItem { Value = "NAWALPARASI WEST", Text = "NAWALPARASI WEST" },
                new SelectListItem { Value = "Nuwakot", Text = "Nuwakot" },
                new SelectListItem { Value = "Okhaldhunga", Text = "Okhaldhunga" },
                new SelectListItem { Value = "Palpa", Text = "Palpa" },
                new SelectListItem { Value = "Panchthar", Text = "Panchthar" },
                new SelectListItem { Value = "Parbat", Text = "Parbat" },
                new SelectListItem { Value = "Parsa", Text = "Parsa" },
                new SelectListItem { Value = "Pyuthan", Text = "Pyuthan" },
                new SelectListItem { Value = "Ramechhap", Text = "Ramechhap" },
                new SelectListItem { Value = "Rasuwa", Text = "Rasuwa" },
                new SelectListItem { Value = "Rautahat", Text = "Rautahat" },
                new SelectListItem { Value = "Rolpa", Text = "Rolpa" },
                new SelectListItem { Value = "Rupandehi", Text = "Rupandehi" },
                new SelectListItem { Value = "Salyan", Text = "Salyan" },
                new SelectListItem { Value = "Sankhuwasabha", Text = "Sankhuwasabha" },
                new SelectListItem { Value = "Saptari", Text = "Saptari" },
                new SelectListItem { Value = "Sarlahi", Text = "Sarlahi" },
                new SelectListItem { Value = "Sindhuli", Text = "Sindhuli" },
                new SelectListItem { Value = "Sindhupalchok", Text = "Sindhupalchok" },
                new SelectListItem { Value = "Siraha", Text = "Siraha" },
                new SelectListItem { Value = "Solukhumbu", Text = "Solukhumbu" },
                new SelectListItem { Value = "Sunsari", Text = "Sunsari" },
                new SelectListItem { Value = "Surkhet", Text = "Surkhet" },
                new SelectListItem { Value = "Syangja", Text = "Syangja" },
                new SelectListItem { Value = "Tanahun", Text = "Tanahun" },
                new SelectListItem { Value = "Taplejung", Text = "Taplejung" },
                new SelectListItem { Value = "Terhathum", Text = "Terhathum" },
                new SelectListItem { Value = "Udayapur", Text = "Udayapur" },
                new SelectListItem { Value = "West Rukum", Text = "West Rukum" },
                new SelectListItem { Value = "OTHER", Text = "OTHER" },
                new SelectListItem { Value = "OUTSIDE NEPAL", Text = "OUTSIDE NEPAL" }
            };
        }

        private void GenerateCaptcha()
        {
            string captchaCode = GenerateRandomCode(5);
            HttpContext.Session.SetString("CaptchaCode", captchaCode);
        }

        private string GenerateRandomCode(int length)
        {
            const string chars = "ABCDEFGHJKLMNPQRSTUVWXYZabcdefghjkmnpqrstuvwxyz23456789";
            var random = new Random();
            return new string(Enumerable.Repeat(chars, length)
                .Select(s => s[random.Next(s.Length)]).ToArray());
        }
    }
}
