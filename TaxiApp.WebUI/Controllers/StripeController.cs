using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using QRCoder;
using Stripe;
using Stripe.Checkout;
using TaxiApp.WebApi.Models;

namespace TaxiApp.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StripeController : ControllerBase
    {
        private readonly StripeModel _model;
        private readonly TokenService _tokenService;
        private readonly CustomerService _customerService;
        private readonly ChargeService _chargeService;
        private readonly ProductService _productService;

        public StripeController(IOptions<StripeModel> model, TokenService tokenService, CustomerService customerService, ChargeService chargeService, ProductService productService)
        {
            _model = model.Value;
            _tokenService = tokenService;
            _customerService = customerService;
            _chargeService = chargeService;
            _productService = productService;
        }
        [HttpPost("CreateQrCode")]
        public IActionResult CreateQrCode()
        {
            StripeConfiguration.ApiKey = _model.SecretKey;
            var options = new SessionCreateOptions
            {
                PaymentMethodTypes = new List<string> { "card" },
                LineItems = new List<SessionLineItemOptions>
    {
        new SessionLineItemOptions
        {
            PriceData = new SessionLineItemPriceDataOptions
            {
                UnitAmount = 5000, // 50 AZN
                Currency = "azn",
                ProductData = new SessionLineItemPriceDataProductDataOptions
                {
                    Name = "Test Məhsul"
                }
            },
            Quantity = 1
        }
    },
                Mode = "payment",
                SuccessUrl = "https://yourwebsite.com/success",
                CancelUrl = "https://yourwebsite.com/cancel",
            };

            var service = new SessionService();
            Session session = service.Create(options);
            QRCodeGenerator qrGenerator = new QRCodeGenerator();
            QRCodeData qrCodeData = qrGenerator.CreateQrCode(session.Url, QRCodeGenerator.ECCLevel.Q);
            QRCode qrCode = new QRCode(qrCodeData);
            System.Drawing.Bitmap qrCodeImage = qrCode.GetGraphic(20);
            using var ms = new MemoryStream();
            qrCodeImage.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
            string base64Image = Convert.ToBase64String(ms.ToArray());

            return Ok(new { qrCode = $"data:image/png;base64,{base64Image}" });
        }
        [HttpPost("create-customer")]
        public IActionResult CreateCustomer(StripeCostumer costumer)
        {
            StripeConfiguration.ApiKey = _model.SecretKey;
            var options = new CustomerCreateOptions
            {
                Name = costumer.Name,
                Email = costumer.Email,
            };
            var customer = _customerService.Create(options);
            return Ok(customer);
        }
        [HttpGet("get-products")]
        public IActionResult GetAllProduct()
        {
            StripeConfiguration.ApiKey = _model.SecretKey;
            var options = new ProductListOptions
            {
                Expand = new List<string> { "data.default_price" },
            };
            var products = _productService.List();
            return Ok(products);

        }
    }
}




