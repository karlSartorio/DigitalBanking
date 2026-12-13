using System;
using System.Collections.Generic;
using System.Text;

namespace Banking.IntegrationTests.Repositories
{
    [TestFixture]
    public class AccountRepositoryTest
    {
        [Test]
        public void AddAsync_ShouldPersistAccountAfterCommit() 
        {
            // Arrange

            // Act

            // Assert

        }
        [Test]
        public void AddAsync_WithoutCommit_ShouldNotPersistAccount() { }
        [Test]
        public void GetByIdAsync_WhenAccountExists_ShouldReturnAccount() { }
        [Test]
        public void GetByIdAsync_WhenAccountDoesNotExist_ShouldReturnNull() { }
        [Test]
        public void GetByAccountNumberAsync_ShouldReturnAccount() { }
        [Test]
        public void ExistsByAccountNumberAsync_WhenAccountExists_ShouldReturnTrue() { }
        [Test]  
        public void ExistsByAccountNumberAsync_WhenAccountDoesNotExist_ShouldReturnFalse() { }
    }
}
