using Lead2Buy.Tests.Integration.Database;

namespace Lead2Buy.Tests.Integration
{
    public abstract class TestBase : IClassFixture<TestDatabaseFixture>
    {
        protected readonly TestDatabaseFixture Fixture;

        protected TestBase(TestDatabaseFixture fixture)
        {
            Fixture = fixture;
        }
    }
}
