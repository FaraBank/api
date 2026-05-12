using System;
using System.Collections.Generic;
using System.Text;
using static Microsoft.ApplicationInsights.MetricDimensionNames.TelemetryContext;

namespace tests.E2E.Tests;

[TestFixture]
public class BankAccountServiceTests : DatabaseTestBase {

    [SetUp]
    public void SetUpRepo() {
    }

    [Test]
    public void Save_ShouldPersistCustomer() {
    }

    [Test]
    public void GetAll_ShouldReturnOnlySavedEntities() {
    }

    [Test]
    public void Delete_ShouldRemoveCustomer() {
    }
}
