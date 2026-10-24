public class BaseRepositoryTests(IBaseRepository<RecoveryClaim> repository, AppSettings appSettings)
{
    // WARNING these are not valid unit tests, they depend on existing data in the CAS system and will fail if the data is changed or removed

    [Fact]
    public async Task Update()
    {
        var invoice = new RecoveryClaim();
        invoice.Id = new Guid("f3e1c5d0-8b2a-4c9e-9f1a-2b3c4d5e6f7g");
        invoice.InvoiceNumber = "INV-2025-026102";
        invoice.InvoiceAmount = 300.00m;

        var result = repository.Update(invoice, x => x.InvoiceNumber, x => x.InvoiceAmount);

        // Assert
        Assert.True(result);
    }
}
