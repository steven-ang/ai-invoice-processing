using AiInvoice.Domain.Entities;
using AiInvoice.Domain.Enums;

namespace AiInvoice.Domain.Tests;

public class InvoiceTests
{
    [Fact]
    public void Constructor_ShouldCreateInvoiceWithUploadedStatus()
    {
        // Arrange & Act
        var invoice = new Invoice("invoice-001.pdf");

        // Assert
        Assert.Equal("invoice-001.pdf", invoice.FileName);
        Assert.Equal(InvoiceStatus.Uploaded, invoice.Status);
        Assert.NotEqual(Guid.Empty, invoice.Id);
    }

    [Fact]
    public void Constructor_ShouldRejectEmptyFileName()
    {
        // Arrange & Act & Assert
        Assert.Throws<ArgumentException>(() => new Invoice(""));
    }

    [Fact]
    public void UpdateExtractedData_ShouldSetInvoiceDetails()
    {
        var invoice = new Invoice("invoice-001.pdf");

        invoice.UpdateExtractedData(
            "INV-001",
            "ABC Sdn Bhd",
            new DateTime(2026, 12, 1),
            1500.50m,
            "MYR"
        );

        Assert.Equal("INV-001", invoice.InvoiceNumber);
        Assert.Equal("ABC Sdn Bhd", invoice.SupplierName);
        Assert.Equal(1500.50m, invoice.TotalAmount);
        Assert.Equal(InvoiceStatus.PendingReview, invoice.Status);
    }

    [Fact]
    public void Approve_ShouldChangeStatusToApproved()
    {
        var invoice = new Invoice("invoice-001.pdf");

        invoice.UpdateExtractedData(
            "INV-001",
            "ABC Sdn Bhd",
            DateTime.Today,
            1500m,
            "MYR"
        );

        invoice.Approve();

        Assert.Equal(InvoiceStatus.Approved, invoice.Status);
    }

    [Fact]
    public void Approve_ShouldRejectInvoiceNotPendingReview()
    {
        var invoice = new Invoice("invoice-001.pdf");

        // Attempt to approve without updating extracted data
        Assert.Throws<InvalidOperationException>(() => invoice.Approve());
    }

    [Fact]
    public void Reject_ShouldSetRejectedStatusAndReason()
    {
        var invoice = new Invoice("invoice.pdf");

        invoice.UpdateExtractedData(
            "INV-001",
            "ABC Sdn Bhd",
            DateTime.Today,
            1500m,
            "MYR"
        );

        invoice.Reject("Incorrect invoice amount");

        Assert.Equal(InvoiceStatus.Rejected, invoice.Status);
        Assert.Equal("Incorrect invoice amount", invoice.RejectionReason);
    }

    [Fact]
    public void Reject_ShouldRequireReason()
    {
        var invoice = new Invoice("invoice.pdf");

        invoice.UpdateExtractedData(
            "INV-001",
            "ABC Sdn Bhd",
            DateTime.Today,
            1500m,
            "MYR"
        );

        Assert.Throws<ArgumentException>(() => invoice.Reject(" "));
    }

    [Fact]
    public void Reject_ShouldNotAllowAlreadyApprovedInvoice()
    {
        var invoice = new Invoice("invoice.pdf");

        invoice.UpdateExtractedData(
            "INV-001",
            "ABC Sdn Bhd",
            DateTime.Today,
            1500m,
            "MYR"
        );

        invoice.Approve();

        var exception = Assert.Throws<InvalidOperationException>(() => invoice.Reject("Incorrect invoice amount"));

        Assert.Equal("Only invoices pending review can be rejected.", exception.Message);
        Assert.Equal(InvoiceStatus.Approved, invoice.Status);
        Assert.Null(invoice.RejectionReason);
    }
}
