using Moq;
using NUnit.Framework;
using SupplyChain.Dao;
using SupplyChain.Entity;
using SupplyChain.Services;

namespace SupplyChain.Tests;

[TestFixture]
public class CustomerServiceCoverageTests
{
    private Mock<ICustomerDao> _dao = null!;
    private CustomerService _service = null!;

    [SetUp]
    public void SetUp()
    {
        _dao = new Mock<ICustomerDao>();
        _service = new CustomerService(_dao.Object);
    }

    private static Customer ValidCustomer() => new()
    {
        CustomerName = "Test Customer",
        Phone = "9876543210",
        Email = "test@example.com",
        Address = "Coimbatore"
    };

    // POSITIVE TESTS

    [Test]
    public async Task AddCustomerAsync_ValidCustomer_ReturnsDaoId()
    {
        _dao.Setup(x => x.AddAsync(
            It.IsAny<Customer>(),
            It.IsAny<CancellationToken>()))
            .ReturnsAsync(15);

        var id = await _service.AddCustomerAsync(ValidCustomer());

        Assert.That(id, Is.EqualTo(15));
    }

    [Test]
    public async Task GetCustomerByIdAsync_ValidId_ReturnsCustomer()
    {
        var expected = ValidCustomer();

        _dao.Setup(x => x.GetByIdAsync(
            1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(expected);

        var result = await _service.GetCustomerByIdAsync(1);

        Assert.That(result, Is.SameAs(expected));
    }

    [Test]
    public async Task GetAllCustomersAsync_EmptyResult_ReturnsEmpty()
    {
        _dao.Setup(x => x.GetAllAsync(
            It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Customer>());

        var result = await _service.GetAllCustomersAsync();

        Assert.That(result, Is.Empty);
    }

    [Test]
    public async Task UpdateCustomerAsync_ValidCustomer_ReturnsTrue()
    {
        var customer = ValidCustomer();
        customer.CustomerId = 1;

        _dao.Setup(x => x.UpdateAsync(
            customer, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var result = await _service.UpdateCustomerAsync(customer);

        Assert.That(result, Is.True);
    }

    [Test]
    public async Task DeleteCustomerAsync_ValidId_ReturnsFalseWhenNotFound()
    {
        _dao.Setup(x => x.DeleteAsync(
            1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        var result = await _service.DeleteCustomerAsync(1);

        Assert.That(result, Is.False);
    }

    // NEGATIVE TESTS

    [Test]
    public void AddCustomerAsync_NullCustomer_ThrowsException()
    {
        Assert.ThrowsAsync<ArgumentNullException>(
            () => _service.AddCustomerAsync(null!));
    }

    [TestCase("")]
    [TestCase(" ")]
    public void AddCustomerAsync_EmptyName_ThrowsException(string name)
    {
        var customer = ValidCustomer();
        customer.CustomerName = name;

        Assert.ThrowsAsync<ArgumentException>(
            () => _service.AddCustomerAsync(customer));
    }

    [TestCase("")]
    [TestCase(" ")]
    public void AddCustomerAsync_EmptyPhone_ThrowsException(string phone)
    {
        var customer = ValidCustomer();
        customer.Phone = phone;

        Assert.ThrowsAsync<ArgumentException>(
            () => _service.AddCustomerAsync(customer));
    }

    [TestCase("")]
    [TestCase(" ")]
    [TestCase("invalid-email")]
    [TestCase("missingdot@example")]
    [TestCase("missing-at.example.com")]
    public void AddCustomerAsync_InvalidEmail_ThrowsException(string email)
    {
        var customer = ValidCustomer();
        customer.Email = email;

        Assert.ThrowsAsync<ArgumentException>(
            () => _service.AddCustomerAsync(customer));
    }

    [Test]
    public void AddCustomerAsync_EmptyAddress_ThrowsException()
    {
        var customer = ValidCustomer();
        customer.Address = " ";

        Assert.ThrowsAsync<ArgumentException>(
            () => _service.AddCustomerAsync(customer));
    }

    [TestCase(0)]
    [TestCase(-1)]
    public void GetCustomerByIdAsync_InvalidId_ThrowsException(int id)
    {
        Assert.ThrowsAsync<ArgumentException>(
            () => _service.GetCustomerByIdAsync(id));
    }

    [Test]
    public void UpdateCustomerAsync_NullCustomer_ThrowsException()
    {
        Assert.ThrowsAsync<ArgumentNullException>(
            () => _service.UpdateCustomerAsync(null!));
    }

    [TestCase(0)]
    [TestCase(-2)]
    public void UpdateCustomerAsync_InvalidId_ThrowsException(int id)
    {
        var customer = ValidCustomer();
        customer.CustomerId = id;

        Assert.ThrowsAsync<ArgumentException>(
            () => _service.UpdateCustomerAsync(customer));
    }

    [Test]
    public void UpdateCustomerAsync_InvalidEmail_ThrowsException()
    {
        var customer = ValidCustomer();
        customer.CustomerId = 1;
        customer.Email = "bad";

        Assert.ThrowsAsync<ArgumentException>(
            () => _service.UpdateCustomerAsync(customer));
    }

    [TestCase(0)]
    [TestCase(-1)]
    public void DeleteCustomerAsync_InvalidId_ThrowsException(int id)
    {
        Assert.ThrowsAsync<ArgumentException>(
            () => _service.DeleteCustomerAsync(id));
    }
}

[TestFixture]
public class CarrierServiceCoverageTests
{
    private Mock<ICarrierDao> _dao = null!;
    private CarrierService _service = null!;

    [SetUp]
    public void SetUp()
    {
        _dao = new Mock<ICarrierDao>();
        _service = new CarrierService(_dao.Object);
    }

    private static Carrier ValidCarrier() => new()
    {
        CarrierName = "Fast Carrier",
        ContactNumber = "9876543210"
    };

    // POSITIVE TESTS

    [Test]
    public async Task AddCarrierAsync_ValidCarrier_ReturnsId()
    {
        _dao.Setup(x => x.AddAsync(
            It.IsAny<Carrier>(),
            It.IsAny<CancellationToken>()))
            .ReturnsAsync(7);

        var result = await _service.AddCarrierAsync(ValidCarrier());

        Assert.That(result, Is.EqualTo(7));
    }

    [Test]
    public async Task GetAllCarriersAsync_EmptyResult_ReturnsEmpty()
    {
        _dao.Setup(x => x.GetAllAsync(
            It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Carrier>());

        var result = await _service.GetAllCarriersAsync();

        Assert.That(result, Is.Empty);
    }

    [Test]
    public async Task UpdateCarrierAsync_ValidCarrier_ReturnsTrue()
    {
        var carrier = ValidCarrier();
        carrier.CarrierId = 1;

        _dao.Setup(x => x.UpdateAsync(
            carrier, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var result = await _service.UpdateCarrierAsync(carrier);

        Assert.That(result, Is.True);
    }

    [Test]
    public async Task AddCarrierAsync_MaximumContactLength15_IsAccepted()
    {
        var carrier = ValidCarrier();
        carrier.ContactNumber = new string('1', 15);

        _dao.Setup(x => x.AddAsync(
            carrier, It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        var result = await _service.AddCarrierAsync(carrier);

        Assert.That(result, Is.EqualTo(1));
    }

    // NEGATIVE TESTS

    [Test]
    public void AddCarrierAsync_NullCarrier_ThrowsException()
    {
        Assert.ThrowsAsync<ArgumentNullException>(
            () => _service.AddCarrierAsync(null!));
    }

    [TestCase("")]
    [TestCase(" ")]
    public void AddCarrierAsync_EmptyName_ThrowsException(string name)
    {
        var carrier = ValidCarrier();
        carrier.CarrierName = name;

        Assert.ThrowsAsync<ArgumentException>(
            () => _service.AddCarrierAsync(carrier));
    }

    [TestCase("")]
    [TestCase(" ")]
    public void AddCarrierAsync_EmptyContact_ThrowsException(string phone)
    {
        var carrier = ValidCarrier();
        carrier.ContactNumber = phone;

        Assert.ThrowsAsync<ArgumentException>(
            () => _service.AddCarrierAsync(carrier));
    }

    [Test]
    public void AddCarrierAsync_ContactLength16_ThrowsException()
    {
        var carrier = ValidCarrier();
        carrier.ContactNumber = new string('1', 16);

        Assert.ThrowsAsync<ArgumentException>(
            () => _service.AddCarrierAsync(carrier));
    }

    [TestCase(0)]
    [TestCase(-1)]
    public void GetCarrierByIdAsync_InvalidId_ThrowsException(int id)
    {
        Assert.ThrowsAsync<ArgumentException>(
            () => _service.GetCarrierByIdAsync(id));
    }
}
[TestFixture]
public class HubServiceCoverageTests
{
    private Mock<IHubDao> _dao = null!;
    private HubService _service = null!;

    [SetUp]
    public void SetUp()
    {
        _dao = new Mock<IHubDao>();
        _service = new HubService(_dao.Object);
    }

    private static Hub ValidHub() => new()
    {
        HubName = "Central Hub",
        Location = "Coimbatore"
    };

    [Test]
    public async Task AddHubAsync_Valid_ReturnsId()
    {
        _dao.Setup(x => x.AddAsync(
            It.IsAny<Hub>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(4);

        Assert.That(await _service.AddHubAsync(ValidHub()), Is.EqualTo(4));
    }

    [Test]
    public void AddHubAsync_Null_Throws()
    {
        Assert.ThrowsAsync<ArgumentNullException>(
            () => _service.AddHubAsync(null!));
    }

    [TestCase("")]
    [TestCase(" ")]
    public void AddHubAsync_EmptyName_Throws(string value)
    {
        var hub = ValidHub();
        hub.HubName = value;

        Assert.ThrowsAsync<ArgumentException>(
            () => _service.AddHubAsync(hub));
    }

    [TestCase("")]
    [TestCase(" ")]
    public void AddHubAsync_EmptyLocation_Throws(string value)
    {
        var hub = ValidHub();
        hub.Location = value;

        Assert.ThrowsAsync<ArgumentException>(
            () => _service.AddHubAsync(hub));
    }

    [TestCase(0)]
    [TestCase(-1)]
    public void GetHubByIdAsync_InvalidId_Throws(int id)
    {
        Assert.ThrowsAsync<ArgumentException>(
            () => _service.GetHubByIdAsync(id));
    }

    [Test]
    public async Task GetAllHubsAsync_ReturnsEmpty()
    {
        _dao.Setup(x => x.GetAllAsync(
            It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Hub>());

        Assert.That(await _service.GetAllHubsAsync(), Is.Empty);
    }

    [Test]
    public async Task UpdateHubAsync_Valid_ReturnsTrue()
    {
        var hub = ValidHub();
        hub.HubId = 1;

        _dao.Setup(x => x.UpdateAsync(
            hub, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        Assert.That(await _service.UpdateHubAsync(hub), Is.True);
    }

    [Test]
    public void UpdateHubAsync_Null_Throws()
    {
        Assert.ThrowsAsync<ArgumentNullException>(
            () => _service.UpdateHubAsync(null!));
    }

    [Test]
    public void UpdateHubAsync_InvalidId_Throws()
    {
        var hub = ValidHub();
        hub.HubId = 0;

        Assert.ThrowsAsync<ArgumentException>(
            () => _service.UpdateHubAsync(hub));
    }

    [TestCase(0)]
    [TestCase(-1)]
    public void DeleteHubAsync_InvalidId_Throws(int id)
    {
        Assert.ThrowsAsync<ArgumentException>(
            () => _service.DeleteHubAsync(id));
    }
}

[TestFixture]
public class OrderServiceCoverageTests
{
    private Mock<IOrderDao> _orders = null!;
    private Mock<ICustomerDao> _customers = null!;
    private OrderService _service = null!;

    [SetUp]
    public void SetUp()
    {
        _orders = new Mock<IOrderDao>();
        _customers = new Mock<ICustomerDao>();

        _service = new OrderService(
            _orders.Object,
            _customers.Object);
    }

    // BOUNDARY TESTS

    [TestCase(0.01, 50)]
    [TestCase(1, 50)]
    [TestCase(1.01, 100)]
    [TestCase(5, 100)]
    [TestCase(5.01, 200)]
    [TestCase(10, 200)]
    [TestCase(10.01, 300)]
    public void CalculateFreight_Boundaries_ReturnExpected(
        decimal weight, decimal expected)
    {
        Assert.That(
            _service.CalculateFreight(weight),
            Is.EqualTo(expected));
    }

    // NEGATIVE TESTS

    [TestCase(0)]
    [TestCase(-0.01)]
    public void CalculateFreight_NonPositiveWeight_Throws(
        decimal weight)
    {
        Assert.Throws<ArgumentException>(
            () => _service.CalculateFreight(weight));
    }

    [Test]
    public void AddOrderAsync_Null_Throws()
    {
        Assert.ThrowsAsync<ArgumentNullException>(
            () => _service.AddOrderAsync(null!));
    }

    [TestCase(0)]
    [TestCase(-1)]
    public void AddOrderAsync_InvalidCustomerId_Throws(int id)
    {
        var order = new Order
        {
            CustomerId = id,
            Weight = 1
        };

        Assert.ThrowsAsync<ArgumentException>(
            () => _service.AddOrderAsync(order));
    }

    [TestCase(0)]
    [TestCase(-1)]
    public void AddOrderAsync_InvalidWeight_Throws(decimal weight)
    {
        var order = new Order
        {
            CustomerId = 1,
            Weight = weight
        };

        Assert.ThrowsAsync<ArgumentException>(
            () => _service.AddOrderAsync(order));
    }

    // POSITIVE TESTS

    [Test]
    public async Task GetOrderByIdAsync_Valid_ReturnsNullWhenMissing()
    {
        _orders.Setup(x => x.GetByIdAsync(
            9, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Order?)null);

        Assert.That(
            await _service.GetOrderByIdAsync(9),
            Is.Null);
    }

    [TestCase(0)]
    [TestCase(-1)]
    public void GetOrderByIdAsync_InvalidId_Throws(int id)
    {
        Assert.ThrowsAsync<ArgumentException>(
            () => _service.GetOrderByIdAsync(id));
    }

    [Test]
    public async Task GetAllOrdersAsync_ReturnsEmpty()
    {
        _orders.Setup(x => x.GetAllAsync(
            It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Order>());

        Assert.That(
            await _service.GetAllOrdersAsync(),
            Is.Empty);
    }

    [Test]
    public void UpdateOrderAsync_Null_Throws()
    {
        Assert.ThrowsAsync<ArgumentNullException>(
            () => _service.UpdateOrderAsync(null!));
    }

    [Test]
    public void UpdateOrderAsync_InvalidId_Throws()
    {
        var order = new Order
        {
            OrderId = 0,
            CustomerId = 1,
            Weight = 1
        };

        Assert.ThrowsAsync<ArgumentException>(
            () => _service.UpdateOrderAsync(order));
    }

    [Test]
    public async Task UpdateOrderAsync_Valid_ReturnsDaoFalse()
    {
        _customers.Setup(x => x.GetByIdAsync(
            1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Customer { CustomerId = 1 });

        _orders.Setup(x => x.UpdateAsync(
            It.IsAny<Order>(),
            It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        var order = new Order
        {
            OrderId = 1,
            CustomerId = 1,
            Weight = 5
        };

        var result = await _service.UpdateOrderAsync(order);

        Assert.That(result, Is.False);
        Assert.That(order.FreightCharge, Is.EqualTo(100m));
    }

    [TestCase(0)]
    [TestCase(-1)]
    public void DeleteOrderAsync_InvalidId_Throws(int id)
    {
        Assert.ThrowsAsync<ArgumentException>(
            () => _service.DeleteOrderAsync(id));
    }

    [Test]
    public async Task DeleteOrderAsync_Valid_ReturnsDaoResult()
    {
        _orders.Setup(x => x.DeleteAsync(
            1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        Assert.That(
            await _service.DeleteOrderAsync(1),
            Is.True);
    }
}
[TestFixture]
public class ExceptionCaseServiceCoverageTests
{
    private Mock<IExceptionCaseDao> _exceptions = null!;
    private Mock<IShipmentDao> _shipments = null!;
    private ExceptionCaseService _service = null!;

    [SetUp]
    public void SetUp()
    {
        _exceptions = new Mock<IExceptionCaseDao>();
        _shipments = new Mock<IShipmentDao>();

        _service = new ExceptionCaseService(
            _exceptions.Object,
            _shipments.Object);
    }

    [Test]
    public async Task OpenExceptionAsync_Valid_ReturnsId()
    {
        _shipments.Setup(x => x.GetByIdAsync(
            1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Shipment { ShipmentId = 1 });

        _exceptions.Setup(x => x.OpenIfNotExistsAsync(
            It.IsAny<ExceptionCase>(),
            It.IsAny<CancellationToken>()))
            .ReturnsAsync(3);

        var id = await _service.OpenExceptionAsync(
            1, " Delay ", " late delivery ");

        Assert.That(id, Is.EqualTo(3));

        _exceptions.Verify(x => x.OpenIfNotExistsAsync(
            It.Is<ExceptionCase>(e =>
                e.ExceptionType == "Delay" &&
                e.Description == "late delivery" &&
                e.Status == "Open" &&
                e.ResolvedAt == null),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Test]
    public async Task OpenExceptionAsync_WhitespaceDescription_StoresNull()
    {
        _shipments.Setup(x => x.GetByIdAsync(
            1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Shipment { ShipmentId = 1 });

        _exceptions.Setup(x => x.OpenIfNotExistsAsync(
            It.IsAny<ExceptionCase>(),
            It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        await _service.OpenExceptionAsync(1, "Delay", "  ");

        _exceptions.Verify(x => x.OpenIfNotExistsAsync(
            It.Is<ExceptionCase>(e => e.Description == null),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [TestCase(0)]
    [TestCase(-1)]
    public void OpenExceptionAsync_InvalidShipment_Throws(int id)
    {
        Assert.ThrowsAsync<ArgumentException>(
            () => _service.OpenExceptionAsync(id, "Delay", null));
    }

    [TestCase("")]
    [TestCase(" ")]
    public void OpenExceptionAsync_EmptyType_Throws(string type)
    {
        Assert.ThrowsAsync<ArgumentException>(
            () => _service.OpenExceptionAsync(1, type, null));
    }

    [Test]
    public void OpenExceptionAsync_ShipmentMissing_Throws()
    {
        _shipments.Setup(x => x.GetByIdAsync(
            1, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Shipment?)null);

        Assert.ThrowsAsync<InvalidOperationException>(
            () => _service.OpenExceptionAsync(1, "Delay", null));
    }

    [TestCase(0)]
    [TestCase(-1)]
    public void GetExceptionByIdAsync_InvalidId_Throws(int id)
    {
        Assert.ThrowsAsync<ArgumentException>(
            () => _service.GetExceptionByIdAsync(id));
    }

    [Test]
    public async Task GetAllExceptionsAsync_Empty_ReturnsEmpty()
    {
        _exceptions.Setup(x => x.GetAllAsync(
            It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<ExceptionCase>());

        Assert.That(
            await _service.GetAllExceptionsAsync(),
            Is.Empty);
    }

    [Test]
    public async Task GetExceptionsByShipmentAsync_Valid_ReturnsCases()
    {
        _shipments.Setup(x => x.GetByIdAsync(
            1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Shipment { ShipmentId = 1 });

        _exceptions.Setup(x => x.GetByShipmentIdAsync(
            1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<ExceptionCase>
            {
                new() { ExceptionId = 2 }
            });

        Assert.That(
            await _service.GetExceptionsByShipmentAsync(1),
            Has.Count.EqualTo(1));
    }

    [Test]
    public void GetExceptionsByShipmentAsync_MissingShipment_Throws()
    {
        _shipments.Setup(x => x.GetByIdAsync(
            2, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Shipment?)null);

        Assert.ThrowsAsync<InvalidOperationException>(
            () => _service.GetExceptionsByShipmentAsync(2));
    }

    [Test]
    public async Task ResolveExceptionAsync_OpenCase_Resolves()
    {
        _exceptions.Setup(x => x.GetByIdAsync(
            5, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ExceptionCase
            {
                ExceptionId = 5,
                Status = "Open"
            });

        _exceptions.Setup(x => x.ResolveAsync(
            5,
            It.IsAny<DateTime>(),
            It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        Assert.DoesNotThrowAsync(
            () => _service.ResolveExceptionAsync(5));
    }

    [Test]
    public void ResolveExceptionAsync_MissingCase_Throws()
    {
        _exceptions.Setup(x => x.GetByIdAsync(
            5, It.IsAny<CancellationToken>()))
            .ReturnsAsync((ExceptionCase?)null);

        Assert.ThrowsAsync<InvalidOperationException>(
            () => _service.ResolveExceptionAsync(5));
    }

    [Test]
    public void ResolveExceptionAsync_AlreadyResolved_Throws()
    {
        _exceptions.Setup(x => x.GetByIdAsync(
            5, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ExceptionCase
            {
                ExceptionId = 5,
                Status = "Resolved"
            });

        Assert.ThrowsAsync<InvalidOperationException>(
            () => _service.ResolveExceptionAsync(5));
    }

    [Test]
    public void ResolveExceptionAsync_DaoFailure_Throws()
    {
        _exceptions.Setup(x => x.GetByIdAsync(
            5, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ExceptionCase
            {
                ExceptionId = 5,
                Status = "Open"
            });

        _exceptions.Setup(x => x.ResolveAsync(
            5,
            It.IsAny<DateTime>(),
            It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        Assert.ThrowsAsync<InvalidOperationException>(
            () => _service.ResolveExceptionAsync(5));
    }

    [Test]
    public async Task CheckOverdueShipmentsAsync_NoOverdue_ReturnsZero()
    {
        _shipments.Setup(x => x.GetOverdueShipmentsAsync(
            It.IsAny<DateTime>(),
            It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Shipment>());

        Assert.That(
            await _service.CheckOverdueShipmentsAsync(),
            Is.Zero);

        _exceptions.Verify(x => x.OpenIfNotExistsAsync(
            It.IsAny<ExceptionCase>(),
            It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task CheckOverdueShipmentsAsync_TwoOverdue_CreatesTwoCases()
    {
        _shipments.Setup(x => x.GetOverdueShipmentsAsync(
            It.IsAny<DateTime>(),
            It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Shipment>
            {
                new()
                {
                    ShipmentId = 1,
                    ETA = DateTime.Now.AddDays(-2)
                },
                new()
                {
                    ShipmentId = 2,
                    ETA = DateTime.Now.AddDays(-3)
                }
            });

        _exceptions.Setup(x => x.OpenIfNotExistsAsync(
            It.IsAny<ExceptionCase>(),
            It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        Assert.That(
            await _service.CheckOverdueShipmentsAsync(),
            Is.EqualTo(2));

        _exceptions.Verify(x => x.OpenIfNotExistsAsync(
            It.Is<ExceptionCase>(e =>
                e.ExceptionType == "Delay" &&
                e.Status == "Open"),
            It.IsAny<CancellationToken>()),
            Times.Exactly(2));
    }
}
[TestFixture]
public class ScanEventServiceCoverageTests
{
    private Mock<IScanEventDao> _scans = null!;
    private Mock<IShipmentDao> _shipments = null!;
    private Mock<IHubDao> _hubs = null!;
    private ScanEventService _service = null!;

    [SetUp]
    public void SetUp()
    {
        _scans = new Mock<IScanEventDao>();
        _shipments = new Mock<IShipmentDao>();
        _hubs = new Mock<IHubDao>();

        _service = new ScanEventService(
            _scans.Object,
            _shipments.Object,
            _hubs.Object);
    }

    [TestCase(0)]
    [TestCase(-1)]
    public void RecordScanAsync_InvalidShipmentId_Throws(int id)
    {
        Assert.ThrowsAsync<ArgumentException>(
            () => _service.RecordScanAsync(id, 1, "Arrival"));
    }

    [TestCase(0)]
    [TestCase(-1)]
    public void RecordScanAsync_InvalidHubId_Throws(int id)
    {
        Assert.ThrowsAsync<ArgumentException>(
            () => _service.RecordScanAsync(1, id, "Arrival"));
    }

    [TestCase("")]
    [TestCase("arrival")]
    [TestCase("Invalid")]
    public void RecordScanAsync_InvalidScanType_Throws(string type)
    {
        Assert.ThrowsAsync<ArgumentException>(
            () => _service.RecordScanAsync(1, 1, type));
    }

    [Test]
    public void RecordScanAsync_ShipmentMissing_Throws()
    {
        _shipments.Setup(x => x.GetByIdAsync(
            1, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Shipment?)null);

        Assert.ThrowsAsync<InvalidOperationException>(
            () => _service.RecordScanAsync(1, 1, "Arrival"));
    }

    [Test]
    public void RecordScanAsync_HubMissing_Throws()
    {
        _shipments.Setup(x => x.GetByIdAsync(
            1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Shipment
            {
                ShipmentId = 1,
                Status = "Created"
            });

        _hubs.Setup(x => x.GetByIdAsync(
            1, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Hub?)null);

        Assert.ThrowsAsync<InvalidOperationException>(
            () => _service.RecordScanAsync(1, 1, "Arrival"));
    }

    [Test]
    public async Task RecordScanAsync_Arrival_IsAccepted()
    {
        _shipments.Setup(x => x.GetByIdAsync(
            1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Shipment
            {
                ShipmentId = 1,
                Status = "InTransit"
            });

        _hubs.Setup(x => x.GetByIdAsync(
            2, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Hub { HubId = 2 });

        _scans.Setup(x => x.RecordScanAsync(
            It.IsAny<ScanEvent>(),
            It.IsAny<CancellationToken>()))
            .ReturnsAsync(10);

        Assert.That(
            await _service.RecordScanAsync(1, 2, "Arrival"),
            Is.EqualTo(10));
    }

    [TestCase(0)]
    [TestCase(-1)]
    public void GetScanHistoryAsync_InvalidId_Throws(int id)
    {
        Assert.ThrowsAsync<ArgumentException>(
            () => _service.GetScanHistoryAsync(id));
    }

    [Test]
    public void GetScanHistoryAsync_ShipmentMissing_Throws()
    {
        _shipments.Setup(x => x.GetByIdAsync(
            3, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Shipment?)null);

        Assert.ThrowsAsync<InvalidOperationException>(
            () => _service.GetScanHistoryAsync(3));
    }

    [Test]
    public async Task GetScanHistoryAsync_Valid_ReturnsHistory()
    {
        _shipments.Setup(x => x.GetByIdAsync(
            3, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Shipment { ShipmentId = 3 });

        _scans.Setup(x => x.GetByShipmentIdAsync(
            3, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<ScanEvent>
            {
                new() { ScanId = 1 }
            });

        Assert.That(
            await _service.GetScanHistoryAsync(3),
            Has.Count.EqualTo(1));
    }

    [TestCase(0)]
    [TestCase(-1)]
    public void MarkAsDeliveredAsync_InvalidId_Throws(int id)
    {
        Assert.ThrowsAsync<ArgumentException>(
            () => _service.MarkAsDeliveredAsync(id));
    }

    [Test]
    public void MarkAsDeliveredAsync_ShipmentMissing_Throws()
    {
        _shipments.Setup(x => x.GetByIdAsync(
            1, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Shipment?)null);

        Assert.ThrowsAsync<InvalidOperationException>(
            () => _service.MarkAsDeliveredAsync(1));
    }

    [Test]
    public void MarkAsDeliveredAsync_WrongStatus_Throws()
    {
        _shipments.Setup(x => x.GetByIdAsync(
            1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Shipment
            {
                ShipmentId = 1,
                Status = "Created"
            });

        Assert.ThrowsAsync<InvalidOperationException>(
            () => _service.MarkAsDeliveredAsync(1));
    }

    [Test]
    public void MarkAsDeliveredAsync_DaoReturnsFalse_Throws()
    {
        _shipments.Setup(x => x.GetByIdAsync(
            1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Shipment
            {
                ShipmentId = 1,
                Status = "OutForDelivery"
            });

        _shipments.Setup(x => x.MarkAsDeliveredAsync(
            1,
            It.IsAny<DateTime>(),
            It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        Assert.ThrowsAsync<InvalidOperationException>(
            () => _service.MarkAsDeliveredAsync(1));
    }
}
[TestFixture]
public class ShipmentServiceCoverageTests
{
    private Mock<IShipmentDao> _shipments = null!;
    private Mock<IOrderDao> _orders = null!;
    private Mock<ICarrierDao> _carriers = null!;
    private Mock<IHubDao> _hubs = null!;
    private ShipmentService _service = null!;

    [SetUp]
    public void SetUp()
    {
        _shipments = new Mock<IShipmentDao>();
        _orders = new Mock<IOrderDao>();
        _carriers = new Mock<ICarrierDao>();
        _hubs = new Mock<IHubDao>();

        _service = new ShipmentService(
            _shipments.Object,
            _orders.Object,
            _carriers.Object,
            _hubs.Object);
    }

    private static Shipment Valid() => new()
    {
        TrackingNumber = "TRK-1",
        CarrierId = 1,
        OriginHubId = 1,
        DestinationHubId = 2,
        ETA = DateTime.Now.AddDays(1)
    };

    private void SetupReferences(
        bool fragileCertified = true,
        bool fragile = false)
    {
        _carriers.Setup(x => x.GetByIdAsync(
            1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Carrier
            {
                CarrierId = 1,
                FragileCertified = fragileCertified
            });

        _hubs.Setup(x => x.GetByIdAsync(
            1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Hub { HubId = 1 });

        _hubs.Setup(x => x.GetByIdAsync(
            2, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Hub { HubId = 2 });

        _orders.Setup(x => x.GetByIdAsync(
            10, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Order
            {
                OrderId = 10,
                IsFragile = fragile
            });
    }

    [Test]
    public void CreateShipmentAsync_NullShipment_Throws()
    {
        Assert.ThrowsAsync<ArgumentNullException>(
            () => _service.CreateShipmentAsync(
                null!, new[] { 10 }));
    }

    [TestCase("")]
    [TestCase(" ")]
    public void CreateShipmentAsync_EmptyTracking_Throws(
        string tracking)
    {
        var shipment = Valid();
        shipment.TrackingNumber = tracking;

        Assert.ThrowsAsync<ArgumentException>(
            () => _service.CreateShipmentAsync(
                shipment, new[] { 10 }));
    }

    [TestCase(0)]
    [TestCase(-1)]
    public void CreateShipmentAsync_InvalidCarrier_Throws(int id)
    {
        var shipment = Valid();
        shipment.CarrierId = id;

        Assert.ThrowsAsync<ArgumentException>(
            () => _service.CreateShipmentAsync(
                shipment, new[] { 10 }));
    }

    [TestCase(0, 2)]
    [TestCase(1, 0)]
    [TestCase(-1, 2)]
    public void CreateShipmentAsync_InvalidHub_Throws(
        int origin, int destination)
    {
        var shipment = Valid();
        shipment.OriginHubId = origin;
        shipment.DestinationHubId = destination;

        Assert.ThrowsAsync<ArgumentException>(
            () => _service.CreateShipmentAsync(
                shipment, new[] { 10 }));
    }

    [Test]
    public void CreateShipmentAsync_PastEta_Throws()
    {
        var shipment = Valid();
        shipment.ETA = DateTime.Now.AddSeconds(-1);

        Assert.ThrowsAsync<ArgumentException>(
            () => _service.CreateShipmentAsync(
                shipment, new[] { 10 }));
    }

    [Test]
    public void CreateShipmentAsync_EmptyOrders_Throws()
    {
        Assert.ThrowsAsync<ArgumentException>(
            () => _service.CreateShipmentAsync(
                Valid(), Array.Empty<int>()));
    }

    [Test]
    public void CreateShipmentAsync_NullOrders_Throws()
    {
        Assert.ThrowsAsync<ArgumentException>(
            () => _service.CreateShipmentAsync(
                Valid(), null!));
    }

    [TestCase(0)]
    [TestCase(-1)]
    public void CreateShipmentAsync_NonPositiveOrderId_Throws(int id)
    {
        Assert.ThrowsAsync<ArgumentException>(
            () => _service.CreateShipmentAsync(
                Valid(), new[] { id }));
    }

    [Test]
    public void CreateShipmentAsync_DuplicateOrders_Throws()
    {
        Assert.ThrowsAsync<ArgumentException>(
            () => _service.CreateShipmentAsync(
                Valid(), new[] { 10, 10 }));
    }

    [Test]
    public void CreateShipmentAsync_CarrierMissing_Throws()
    {
        _carriers.Setup(x => x.GetByIdAsync(
            1, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Carrier?)null);

        Assert.ThrowsAsync<InvalidOperationException>(
            () => _service.CreateShipmentAsync(
                Valid(), new[] { 10 }));
    }

    [Test]
    public async Task CreateShipmentAsync_OneOrderBoundary_Succeeds()
    {
        SetupReferences();

        _shipments.Setup(x => x.CreateShipmentAsync(
            It.IsAny<Shipment>(),
            It.IsAny<IReadOnlyList<int>>(),
            It.IsAny<CancellationToken>()))
            .ReturnsAsync(100);

        Assert.That(
            await _service.CreateShipmentAsync(
                Valid(), new[] { 10 }),
            Is.EqualTo(100));
    }

    [Test]
    public async Task GetShipmentByIdAsync_Valid_ReturnsNullWhenNotFound()
    {
        _shipments.Setup(x => x.GetByIdAsync(
            4, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Shipment?)null);

        Assert.That(
            await _service.GetShipmentByIdAsync(4),
            Is.Null);
    }

    [TestCase(0)]
    [TestCase(-1)]
    public void GetShipmentByIdAsync_Invalid_Throws(int id)
    {
        Assert.ThrowsAsync<ArgumentException>(
            () => _service.GetShipmentByIdAsync(id));
    }

    [TestCase("")]
    [TestCase(" ")]
    public void GetShipmentByTrackingNumberAsync_Empty_Throws(
        string tracking)
    {
        Assert.ThrowsAsync<ArgumentException>(
            () => _service.GetShipmentByTrackingNumberAsync(tracking));
    }

    [Test]
    public async Task GetShipmentByTrackingNumberAsync_TrimsInput()
    {
        _shipments.Setup(x => x.GetByTrackingNumberAsync(
            "ABC", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Shipment { ShipmentId = 1 });

        var result =
            await _service.GetShipmentByTrackingNumberAsync(" ABC ");

        Assert.That(result!.ShipmentId, Is.EqualTo(1));
    }

    [Test]
    public async Task GetAllShipmentsAsync_ReturnsEmpty()
    {
        _shipments.Setup(x => x.GetAllAsync(
            It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Shipment>());

        Assert.That(
            await _service.GetAllShipmentsAsync(),
            Is.Empty);
    }

    [Test]
    public void UpdateShipmentAsync_Null_Throws()
    {
        Assert.ThrowsAsync<ArgumentNullException>(
            () => _service.UpdateShipmentAsync(null!));
    }

    [Test]
    public void UpdateShipmentAsync_InvalidId_Throws()
    {
        Assert.ThrowsAsync<ArgumentException>(
            () => _service.UpdateShipmentAsync(
                new Shipment { ShipmentId = 0 }));
    }

    [Test]
    public async Task UpdateShipmentAsync_MissingExisting_ReturnsFalse()
    {
        _shipments.Setup(x => x.GetByIdAsync(
            2, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Shipment?)null);

        Assert.That(
            await _service.UpdateShipmentAsync(
                new Shipment { ShipmentId = 2 }),
            Is.False);
    }

    [Test]
    public async Task UpdateShipmentAsync_EmptyExistingOrders_AllowsUpdate()
    {
        var created = DateTime.Now.AddDays(-4);

        var update = Valid();
        update.ShipmentId = 5;

        _shipments.Setup(x => x.GetByIdAsync(
            5, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Shipment
            {
                ShipmentId = 5,
                CreatedAt = created,
                Status = "Created"
            });

        SetupReferences();

        _shipments.Setup(x => x.GetOrderIdsByShipmentIdAsync(
            5, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<int>());

        _shipments.Setup(x => x.UpdateAsync(
            It.IsAny<Shipment>(),
            It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var result = await _service.UpdateShipmentAsync(update);

        Assert.That(result, Is.True);
        Assert.That(update.CreatedAt, Is.EqualTo(created));
    }
}