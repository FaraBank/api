namespace test.Core;

[CollectionDefinition(nameof(IntegrationTestCollectionDefinition), DisableParallelization = true)]
public class IntegrationTestCollectionDefinition : ICollectionFixture<IntegrationTestFactory>
{
}