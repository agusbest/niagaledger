using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using NiagaLedger.Api.Common;
using NiagaLedger.Api.DTOs;
using NiagaLedger.Api.Models;
using NiagaLedger.Api.Services;

namespace NiagaLedger.Api.Data;

/// <summary>
/// Simulated data for demos, with fictional names. It goes through the same services as real
/// transactions, so every figure follows the same rules.
/// </summary>
public class DbSeeder(
    AppDbContext db,
    JournalService journals,
    InvoiceService invoices,
    PeriodService periods,
    SiteClock clock,
    IConfiguration configuration)
{
    private const int Days = 75;

    public async Task SeedAsync()
    {
        if (await db.Users.AnyAsync())
            return;

        var password = configuration["Seed:DemoPassword"];

        if (string.IsNullOrWhiteSpace(password))
            throw new InvalidOperationException(
                "Seed:DemoPassword is required when Seed:Enabled is true.");

        var hasher = new PasswordHasher<User>();

        User NewUser(string username, string fullName, string role)
        {
            var user = new User { Username = username, FullName = fullName, Role = role };
            user.PasswordHash = hasher.HashPassword(user, password);
            return user;
        }

        var staff = NewUser("staff", "Demo Staff", Roles.Staff);
        var accountant = NewUser("akuntan", "Demo Akuntan", Roles.Accountant);
        var manager = NewUser("manajer", "Demo Manajer", Roles.Manager);
        db.Users.AddRange(staff, accountant, manager);

        static Account NewAccount(
            string code, string name, AccountType type, bool cash = false, bool control = false) =>
            new() { Code = code, Name = name, Type = type, IsCash = cash, IsControl = control };

        var cash = NewAccount(AccountCodes.Cash, "Kas", AccountType.Asset, cash: true);
        var bank = NewAccount(AccountCodes.Bank, "Bank", AccountType.Asset, cash: true);
        var equipment = NewAccount("1501", "Peralatan", AccountType.Asset);
        var depreciation = NewAccount("1502", "Akumulasi Penyusutan Peralatan", AccountType.Asset);
        var capital = NewAccount(AccountCodes.Capital, "Modal Pemilik", AccountType.Equity);
        var salary = NewAccount("6101", "Beban Gaji", AccountType.Expense);
        var rent = NewAccount("6102", "Beban Sewa", AccountType.Expense);
        var utility = NewAccount("6103", "Beban Listrik dan Internet", AccountType.Expense);
        var depreciationExpense = NewAccount("6104", "Beban Penyusutan", AccountType.Expense);

        db.Accounts.AddRange(
            cash, bank,
            NewAccount(AccountCodes.Receivable, "Piutang Usaha", AccountType.Asset, control: true),
            NewAccount(AccountCodes.Inventory, "Persediaan Barang", AccountType.Asset, control: true),
            NewAccount(AccountCodes.VatIn, "PPN Masukan", AccountType.Asset),
            equipment, depreciation,
            NewAccount(AccountCodes.Payable, "Utang Usaha", AccountType.Liability, control: true),
            NewAccount(AccountCodes.VatOut, "PPN Keluaran", AccountType.Liability),
            capital,
            NewAccount(AccountCodes.Sales, "Penjualan", AccountType.Revenue),
            NewAccount(AccountCodes.CostOfGoodsSold, "Harga Pokok Penjualan", AccountType.Expense),
            salary, rent, utility, depreciationExpense);

        var customers = new[] { "Toko Melati", "CV Karya Sentosa", "Toko Sinar Pagi", "PT Graha Contoh" }
            .Select(n => new Partner { Type = PartnerType.Customer, Name = n }).ToList();
        var suppliers = new[] { "PT Sumber Mebel Contoh", "CV Kayu Lestari" }
            .Select(n => new Partner { Type = PartnerType.Supplier, Name = n }).ToList();
        db.Partners.AddRange(customers);
        db.Partners.AddRange(suppliers);

        var products = new List<Product>
        {
            new() { Code = "LMR-01", Name = "Lemari 2 Pintu", SellingPrice = 1_850_000 },
            new() { Code = "MJA-01", Name = "Meja Kerja", SellingPrice = 950_000 },
            new() { Code = "KRS-01", Name = "Kursi Kantor", SellingPrice = 675_000 },
            new() { Code = "RAK-01", Name = "Rak Buku", SellingPrice = 480_000 }
        };
        db.Products.AddRange(products);
        await db.SaveChangesAsync();

        var ct = CancellationToken.None;
        var random = new Random(2026); // a fixed seed gives everyone the same demo data
        var today = clock.Today;
        var start = today.AddDays(-Days);

        Task Journal(DateOnly date, string text, params (Account Account, decimal Debit, decimal Credit)[] lines) =>
            journals.CreateAsync(new CreateJournalRequest
            {
                RequestId = Guid.NewGuid(),
                Date = date,
                Description = text,
                Lines = lines.Select(l => new JournalLineRequest
                {
                    AccountId = l.Account.Id,
                    Debit = l.Debit,
                    Credit = l.Credit
                }).ToList()
            }, accountant.Id, ct);

        Task<InvoiceResponse> Invoice(
            InvoiceType type, DateOnly date, Partner partner, int dueDays,
            params InvoiceLineRequest[] lines) =>
            invoices.CreateAsync(new CreateInvoiceRequest
            {
                RequestId = Guid.NewGuid(),
                Type = type,
                PartnerId = partner.Id,
                Date = date,
                DueDate = date.AddDays(dueDays),
                WithVat = true,
                Lines = [.. lines]
            }, staff.Id, ct);

        Task Pay(InvoiceResponse invoice, DateOnly date, decimal amount) =>
            invoices.PayAsync(invoice.Id, new CreatePaymentRequest
            {
                RequestId = Guid.NewGuid(),
                Date = date,
                Amount = amount,
                CashAccountId = bank.Id
            }, staff.Id, ct);

        await Journal(start, "Setoran modal awal",
            (bank, 250_000_000, 0), (cash, 10_000_000, 0), (capital, 0, 260_000_000));
        await Journal(start, "Pembelian peralatan toko",
            (equipment, 36_000_000, 0), (bank, 0, 36_000_000));

        var payments = new List<(DateOnly Date, InvoiceResponse Invoice, decimal Amount)>();

        for (var day = 0; day <= Days; day++)
        {
            var date = start.AddDays(day);

            foreach (var payment in payments.Where(p => p.Date == date))
                await Pay(payment.Invoice, date, payment.Amount);

            // Purchase prices move a little, so the average cost has something to average
            if (day % 18 == 0)
            {
                var lines = products.Select(p => new InvoiceLineRequest
                {
                    ProductId = p.Id,
                    Quantity = random.Next(18, 28),
                    UnitPrice = Math.Round(p.SellingPrice * (0.60m + random.Next(0, 9) / 100m) / 500) * 500
                }).ToArray();

                var purchase = await Invoice(
                    InvoiceType.Purchase, date, suppliers[random.Next(suppliers.Count)], 30, lines);
                payments.Add((date.AddDays(28), purchase, purchase.Total));
            }

            if (random.NextDouble() < 0.6)
            {
                var product = products[random.Next(products.Count)];
                var quantity = Math.Min(random.Next(1, 5), product.StockQuantity);

                if (quantity > 0)
                {
                    var sale = await Invoice(
                        InvoiceType.Sales, date, customers[random.Next(customers.Count)], 14,
                        new InvoiceLineRequest
                        {
                            ProductId = product.Id,
                            Quantity = quantity,
                            UnitPrice = product.SellingPrice
                        });

                    var behaviour = random.NextDouble();

                    if (behaviour < 0.65)
                        payments.Add((date.AddDays(random.Next(1, 16)), sale, sale.Total));
                    else if (behaviour < 0.85)
                        payments.Add((date.AddDays(10), sale, Math.Round(sale.Total / 2)));
                }
            }

            if (date.Day == 25)
            {
                await Journal(date, "Gaji karyawan", (salary, 9_500_000, 0), (bank, 0, 9_500_000));
                await Journal(date, "Sewa toko", (rent, 3_000_000, 0), (bank, 0, 3_000_000));
                await Journal(date, "Listrik dan internet", (utility, 850_000, 0), (cash, 0, 850_000));
                await Journal(date, "Penyusutan peralatan",
                    (depreciationExpense, 750_000, 0), (depreciation, 0, 750_000));
            }
        }

        await periods.SetClosedAsync(start.Year, start.Month, true, manager.Id, ct);
    }
}
