namespace LearningBasics.Tests;

public class TaskServiceTests
{
    [Fact]
    public void AddTask_ValidData_ReturnsTrueAndAddsTask()
    {
        var service = new TaskService();

        bool result = service.AddTask(1, "Learn xUnit");

        Assert.True(result);
        TodoTask? task = service.FindById(1);
        Assert.NotNull(task);
        Assert.Equal(1, task.Id);
        Assert.Equal("Learn xUnit", task.Title);
        Assert.False(task.IsCompleted);
    }

    [Fact]
    public void AddTask_DuplicateId_ReturnsFalse()
    {
        var service = new TaskService();
        service.AddTask(1, "First task");

        bool result = service.AddTask(1, "Second task");

        Assert.False(result);
        var task = service.FindById(1);
        Assert.NotNull(task);
        Assert.Equal("First task", task.Title);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(null)]
    public void AddTask_InvalidTitle_ThrowsArgumentException(string? invalidTitle)
    {
        var service = new TaskService();

        Assert.Throws<ArgumentException>(() => service.AddTask(1, invalidTitle!));
    }

    [Fact]
    public void FindById_ExistingId_ReturnsTask()
    {
        var service = new TaskService();
        service.AddTask(1, "First task");
        service.AddTask(2, "Second task");

        TodoTask? task = service.FindById(2);

        Assert.NotNull(task);
        Assert.Equal(2, task.Id);
        Assert.Equal("Second task", task.Title);
    }

    [Fact]
    public void FindById_NonExistingId_ReturnsNull()
    {
        var service = new TaskService();
        service.AddTask(1, "First task");

        TodoTask? task = service.FindById(999);

        Assert.Null(task);
    }

    [Fact]
    public void CompleteTask_ExistingUncompletedTask_ReturnsSuccessAndMarksCompleted()
    {
        var service = new TaskService();
        service.AddTask(1, "First task");

        CompleteTaskResult result = service.CompleteTask(1);

        Assert.Equal(CompleteTaskResult.Success, result);
        TodoTask? task = service.FindById(1);
        Assert.NotNull(task);
        Assert.True(task.IsCompleted);
    }

    [Fact]
    public void CompleteTask_NonExistingId_ReturnsNotFound()
    {
        var service = new TaskService();
        service.AddTask(1, "First task");

        CompleteTaskResult result = service.CompleteTask(999);

        Assert.Equal(CompleteTaskResult.NotFound, result);
    }

    [Fact]
    public void CompleteTask_AlreadyCompletedTask_ReturnsAlreadyCompleted()
    {
        var service = new TaskService();
        service.AddTask(1, "First task");
        service.CompleteTask(1);

        CompleteTaskResult result = service.CompleteTask(1);

        Assert.Equal(CompleteTaskResult.AlreadyCompleted, result);
    }

    [Fact]
    public void DeleteTask_ExistingId_ReturnsTrueAndRemovesTask()
    {
        var service = new TaskService();
        service.AddTask(1, "First task");
        service.AddTask(2, "Second task");

        bool result = service.DeleteTask(1);

        Assert.True(result);
        Assert.Null(service.FindById(1));
    }

    [Fact]
    public void DeleteTask_NonExistingId_ReturnsFalse()
    {
        var service = new TaskService();
        service.AddTask(1, "First task");

        bool result = service.DeleteTask(999);

        Assert.False(result);
    }

    [Fact]
    public void GetIncompleteTasks_WhenNoTasksExist_ReturnsEmptyList()
    {
        var service = new TaskService();

        var result = service.GetIncompleteTasks();

        Assert.Empty(result);
    }

    [Fact]
    public void GetIncompleteTasks_MixedTasks_ReturnsOnlyIncompleteTasks()
    {
        var service = new TaskService();
        service.AddTask(1, "First task");
        service.AddTask(2, "Second task");
        service.AddTask(3, "Third task");
        service.CompleteTask(2);

        var result = service.GetIncompleteTasks();

        Assert.Equal(2, result.Count);
        Assert.Contains(result, t => t.Id == 1);
        Assert.Contains(result, t => t.Id == 3);
        Assert.DoesNotContain(result, t => t.Id == 2);
    }

    [Fact]
    public void HasCompletedTasks_WhenNoCompletedTasks_ReturnsFalse()
    {
        var service = new TaskService();
        service.AddTask(1, "First task");
        service.AddTask(2, "Second task");


        bool result = service.HasCompletedTasks();

        Assert.False(result);
    }

    [Fact]
    public void HasCompletedTasks_WhenTaskIsEmpty_ReturnsFalse()
    {
        var service = new TaskService();


        bool result = service.HasCompletedTasks();

        Assert.False(result);
    }


    [Fact]
    public void HasCompletedTasks_WhenAtLeastOneCompleted_ReturnsTrue()
    {
        var service = new TaskService();
        service.AddTask(1, "First task");
        service.AddTask(2, "Second task");
        service.CompleteTask(2);

        bool result = service.HasCompletedTasks();

        Assert.True(result);
    }

    [Fact]
    public void GetIncompleteTasks_AllTasksCompleted_ReturnsEmptyList()
    {
        var service = new TaskService();
        service.AddTask(1, "First task");
        service.AddTask(2, "Second task");
        service.CompleteTask(1);
        service.CompleteTask(2);

        var result = service.GetIncompleteTasks();

        Assert.Empty(result);
    }
}
