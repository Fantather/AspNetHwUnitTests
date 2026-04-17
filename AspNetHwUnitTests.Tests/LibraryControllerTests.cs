using AspNetHwUnitTests.Controllers;
using AspNetHwUnitTests.Models;
using AspNetHwUnitTests.Repositories;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System;
using System.Collections.Generic;
using Xunit;

namespace AspNetHwUnitTests.Tests
{

    // Я ещё написал репозиторий, потом вспомнил что он мне вообще не нужен для тестов и удалил
    // Сейчас думаю что нужно было оставить для наглядности, но решил уже не писать

    public class LibraryControllerTests
    {
        [Fact]
        public async Task GetAllAsync_BooksExist_ReturnsOkResultWithBooks()
        {
            // Arrange
            var mockRepo = new Mock<IBookRepository>();
            mockRepo
                .Setup(repo => repo.GetAllAsync())
                .Returns(Task.FromResult(new List<Book> { new Book(), new Book() }));

            var controller = new LibraryController(mockRepo.Object);

            // Act
            var result = await controller.GetAllAsync();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var books = Assert.IsAssignableFrom<IEnumerable<Book>>(okResult.Value);

            Assert.Equal(2, books.Count());
        }

        [Fact]
        public async Task GetAllAsync_DatabaseIsEmpty_ReturnsOkResultWithEmptyList()
        {
            // Arrange
            Mock<IBookRepository> mockRepo = new();
            mockRepo
                .Setup(repo => repo.GetAllAsync())
                .Returns(Task.FromResult(new List<Book>()));

            var controller = new LibraryController(mockRepo.Object);

            // Act
            ActionResult<List<Book>> result = await controller.GetAllAsync();
            
            // Assert
            OkObjectResult okResult = Assert.IsType<OkObjectResult>(result.Result);
            IEnumerable<Book> books = Assert.IsAssignableFrom<IEnumerable<Book>>(okResult.Value);

            Assert.Empty(books);
        }

        [Fact]
        public async Task GetByIdAsync_ExistingId_ReturnsOkResultWithBook()
        {
            // Arrange
            var mockRepo = new Mock<IBookRepository>();
            mockRepo
                .Setup(repo => repo.GetByIdAsync(99))
                .ReturnsAsync(new Book { Id = 99 });

            var controller = new LibraryController(mockRepo.Object);

            // Act
            ActionResult<Book> okResult = await controller.GetByIdAsync(99);
            Book returnedBook = Assert.IsType<Book>(okResult.Value);

            // Assert
            Assert.Equal(99, returnedBook.Id);
        }

        [Fact]
        public async Task GetByIdAsync_NonExistingId_ReturnsNotFoundResult()
        {
            // Arrange
            var mockRepo = new Mock<IBookRepository>();

            mockRepo
                .Setup(repo => repo.GetByIdAsync(99))
                .ReturnsAsync((Book?)null);

            var controller = new LibraryController(mockRepo.Object);

            // Act
            var result = await controller.GetByIdAsync(99);

            // Assert
            Assert.IsType<NotFoundResult>(result.Result);
        }

        [Fact]
        public async Task AddAsync_ValidModel_ReturnsCreatedAtAction()
        {
            // Arrange
            Mock<IBookRepository> mockRepository = new();
            mockRepository
                .Setup(repo => repo.AddAsync(It.IsAny<Book>()))
                .Returns(Task.CompletedTask);

            LibraryController controller = new(mockRepository.Object);
            var newBook = new Book { Id = 5, Title = "Clean Architecture" };

            // Act
            ActionResult result = await controller.AddAsync(newBook);

            // Assert
            CreatedAtActionResult createdResult = Assert.IsType<CreatedAtActionResult>(result);

            Assert.Equal("GetByIdAsync", createdResult.ActionName);

            Assert.NotNull(createdResult.RouteValues);
            Assert.Equal(5, createdResult.RouteValues["id"]);
            
            mockRepository.Verify(repo => repo.AddAsync(newBook), Times.Once());
        }

        // У меня контроллер просто возвращает BadRequest, в задании что-то сказано про исключения, мне их из репозитория возвращать и проверять тут?
        [Fact]
        public async Task AddAsync_ModelWithEmptyTitle_ReturnsBadRequest()
        {
            // Arrange
            Mock<IBookRepository> mockRepository = new();
            mockRepository
                .Setup(repo => repo.AddAsync(It.IsAny<Book>()))
                .Returns(Task.CompletedTask);

            LibraryController controller = new(mockRepository.Object);
            var newBook = new Book { Title = "" };

            // Act
            ActionResult result = await controller.AddAsync(newBook);

            // Assert
            BadRequestObjectResult badRequest = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal("Title cannot be empty", badRequest.Value);

            mockRepository.Verify(repo => repo.AddAsync(It.IsAny<Book>()), Times.Never());
        }

        [Fact]
        public async Task UpdateAsync_ExistingBook_ReturnsNoContent()
        {
            // Arrange
            Mock<IBookRepository> mockRepository = new();
            Book updatedBook = new Book { Id = 20, Title = "UpdatedTitle" };

            mockRepository
                .Setup(repo => repo.UpdateAsync(updatedBook))
                .ReturnsAsync(true);

            LibraryController controller = new(mockRepository.Object);


            // Act
            ActionResult result = await controller.UpdateAsync(20, updatedBook);

            // Assert
            NoContentResult noContent = Assert.IsType<NoContentResult>(result);

            mockRepository.Verify(repo => repo.UpdateAsync(updatedBook), Times.Once());
        }

        [Fact]
        public async Task UpdateAsync_NonExistingBook_ReturnsNotFound()
        {
            // Arrange
            Mock<IBookRepository> mockRepository = new();
            Book updatedBook = new Book { Id = 20, Title = "UpdatedTitle" };

            mockRepository
                .Setup(repo => repo.UpdateAsync(It.IsAny<Book>()))
                .ReturnsAsync(false);

            LibraryController controller = new LibraryController(mockRepository.Object);


            // Act
            ActionResult result = await controller.UpdateAsync(20, updatedBook);

            // Assert
            NotFoundResult notFoundObject = Assert.IsType<NotFoundResult>(result);

            mockRepository.Verify(repo => repo.UpdateAsync(updatedBook), Times.Once());
        }

        [Fact]
        public async Task DeleteAsync_ExistingBook_ReturnsNoContent()
        {
            // Arrange
            const int targetId = 10;
            Mock<IBookRepository> mockRepository = new();
            mockRepository
                .Setup(repo => repo.DeleteByIdAsync(targetId))
                .ReturnsAsync(true);
            LibraryController controller = new(mockRepository.Object);

            // Act
            ActionResult result = await controller.DeleteAsync(targetId);

            // Assert
            NoContentResult noContent = Assert.IsType<NoContentResult>(result);
            mockRepository.Verify(repo => repo.DeleteByIdAsync(targetId), Times.Once());
        }

        [Fact]
        public async Task DeleteAsync_NonExistingBook_ReturnsNotFound()
        {
            // Arrange
            const int targetId = 10;
            Mock<IBookRepository> mockRepository = new();
            mockRepository
                .Setup(repo => repo.DeleteByIdAsync(targetId))
                .ReturnsAsync(false);
            LibraryController controller = new(mockRepository.Object);

            // Act
            ActionResult result = await controller.DeleteAsync(targetId);

            // Assert
            NotFoundResult notFound = Assert.IsType<NotFoundResult>(result);
            mockRepository.Verify(repo => repo.DeleteByIdAsync(targetId), Times.Once());
        }
    }
}
