using System;
using System.Collections.Generic;
using System.Text;

namespace xTests;

[CollectionDefinition("IntegrationTests")]
public class IntegrationTestCollection : ICollectionFixture<IntegrationTestFactory> { }