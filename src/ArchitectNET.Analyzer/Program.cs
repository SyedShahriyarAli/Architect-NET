using System.Text.Json;
using ArchitectNET.Analyzer.Analyzers;

// Spaghetti Payment Processor — the Challenge #1 starting point
const string spaghettiCode = """
    public class PaymentProcessor
    {
        public void ProcessPayment(string type, decimal amount)
        {
            var logger = new FileLogger();
            var db = new SqlPaymentRepository();

            if (type == "visa")
            {
                var gateway = new VisaGateway();
                gateway.Charge(amount);
                logger.Log($"Visa charged {amount}");
                db.Save(type, amount);
            }
            else if (type == "mastercard")
            {
                var gateway = new MastercardGateway();
                gateway.Charge(amount);
                logger.Log($"Mastercard charged {amount}");
                db.Save(type, amount);
            }
            else if (type == "paypal")
            {
                var gateway = new PayPalGateway();
                gateway.Charge(amount);
                logger.Log($"PayPal charged {amount}");
                db.Save(type, amount);
            }
        }
    }
    """;

var analyzer = new CouplingAnalyzer();
var result = analyzer.Analyze(spaghettiCode);

var json = JsonSerializer.Serialize(result, new JsonSerializerOptions { WriteIndented = true });
Console.WriteLine("=== Coupling Analysis Result ===");
Console.WriteLine(json);

