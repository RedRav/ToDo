using System.Threading.Tasks;
using ToDoDatabase.Data.Models.ToDoTask;
using ToDoDatabase.Data.Repositories;

namespace TestProject1
{
    public class MockToDoTaskRepositoryTests
    {
        private readonly MockToDoTaskRepository _repository;
        private readonly List<ToDoTask> _testData;

        public MockToDoTaskRepositoryTests()
        {
            _testData = new List<ToDoTask>()
            {
                new ToDoTask { Id = Guid.NewGuid(), Title = "Task 1", Description = "Description 1", IsCompleted = false, CreatedAt = DateTime.UtcNow},
                new ToDoTask { Id = Guid.NewGuid(), Title = "Task 2", Description = "Description 2", IsCompleted = true, CreatedAt = DateTime.UtcNow.AddDays(-1)}
            };

            _repository = new MockToDoTaskRepository();
            _repository.Create(_testData[0]);
            _repository.Create(_testData[1]);
        }

        [Fact]
        public async Task GetAll_ShouldReturnAllTasks()
        {
            //Act
            var result = await _repository.GetAll();

            //Assert
            Assert.Equal(_testData.Count, result.Count());
            foreach (var task in _testData)
            {
                Assert.Contains(task, result);
            }
        }

        [Fact]
        public async Task GetById_ShouldReturnCorrectTask()
        {
            //Arrange
            var expectedTask = _testData[0];

            //Act
            var result = await _repository.GetById(expectedTask.Id);

            //Assert
            Assert.NotNull(result);
            Assert.Equal(expectedTask, result);
        }

        [Fact]
        public async Task GetById_WithInvalidId_ShouldReturnNull()
        {
            //Act
            var result = await _repository.GetById(Guid.NewGuid());

            //Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task Create_ShouldAddNewTask()
        {
            //Arrange
            var newTask = new ToDoTask()
            {
                Title = "New Task",
                Description = "New Description"
            };

            //Act
            var result = await _repository.Create(newTask);

            //Assert
            Assert.NotNull(result);
            Assert.NotEqual(Guid.Empty, result.Id);
            Assert.Equal(newTask.Title, result.Title);
            Assert.Equal(newTask.Description, result.Description);
            Assert.False(result.IsCompleted);
            Assert.True((DateTime.UtcNow - result.CreatedAt).TotalSeconds < 1);

            var allTasks = await _repository.GetAll();
            Assert.Contains(result, allTasks);
        }

        [Fact]
        public async Task Update_ShouldModifyExistingTask()
        {
            //Arrange
            var originalTask = _testData[0];
            var updatedTask = new ToDoTask()
            {
                Id = originalTask.Id,
                Title = "Updated Title",
                Description = "Updated Description",
                IsCompleted = originalTask.IsCompleted,
                CreatedAt = originalTask.CreatedAt,
            };

            //Act
            var result = await _repository.Update(originalTask.Id, updatedTask);

            //Assert
            Assert.NotNull(result);
            Assert.Equal(updatedTask.Title, result.Title);
            Assert.Equal(updatedTask.Description, result.Description);

            var mockTask = await _repository.GetById(originalTask.Id);
            Assert.Equal(result, mockTask);
        }

        [Fact]
        public async Task Update_WithInvalidId_ShouldReturnNull()
        {
            //Arrange
            var invalidTask = new ToDoTask() { Id = Guid.NewGuid() };

            //Act
            var result = await _repository.Update(invalidTask.Id, invalidTask);

            //Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task UpdateCompletionStatus_ShouldChangeStatus()
        {
            //Arrange
            var task = _testData[0];
            var newStatus = !task.IsCompleted;

            //Act
            await _repository.UpdateCompletionStatus(task.Id, newStatus);

            //Assert
            var updatedTask = await _repository.GetById(task.Id);
            Assert.Equal(newStatus, updatedTask.IsCompleted);
        }

        [Fact]
        public async Task Delete_ShouldRemoveTask()
        {
            //Arrange
            var taskToDelete = _testData[0];

            //Act
            await _repository.Delete(taskToDelete);

            //Assert
            var allTasks = await _repository.GetAll();
            Assert.DoesNotContain(taskToDelete, allTasks);
        }

        [Fact]
        public async Task Delete_WithInvalidId_ShouldDoNothing()
        {
            //Arrange
            var initialCount = (await _repository.GetAll()).Count();
            var invalidTask = new ToDoTask() { Id = Guid.NewGuid() };

            //Act
            await _repository.Delete(invalidTask);

            //Assert
            var finalCount = (await _repository.GetAll()).Count();
            Assert.Equal(initialCount, finalCount);
        }
    }
}
