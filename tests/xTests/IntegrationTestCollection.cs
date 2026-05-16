using System;
using System.Collections.Generic;
using System.Text;

namespace xests;

[CollectionDefinition("IntegrationTests")]
public class IntegrationTestCollection : ICollectionFixture<IntegrationTestFactory> { }