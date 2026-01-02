using Grpc.Core;
using ToDoGrpc.Data;
using ToDoGrpc.Models;  

namespace ToDoGrpc.Services;

public class ToDoItService : ToDoIt.ToDoItBase
{
    private readonly AppDbContext _dbContext;   
    public ToDoItService(AppDbContext dbContext)
    {
        _dbContext = dbContext;         
    }

    public override async Task<CreateToDoResponse> CreateToDo(CreateToDoRequest request, ServerCallContext context)
    {
        if(request.Title==string.Empty || request.Description==string.Empty)
        {
            throw new RpcException(new Status(StatusCode.InvalidArgument, "Title and Description cannot be empty"));
        }   
        var todoItem = new ToDoItem
        {
            Title = request.Title, 
            Description = request.Description
        };

        _dbContext.ToDoItems.Add(todoItem);
        await _dbContext.SaveChangesAsync(); 

        return await Task.FromResult(new CreateToDoResponse
        {
            Id = todoItem.Id,
            Title = todoItem.Title,
            Description = todoItem.Description,
            ToDoStatus = todoItem.ToDoStatus
        });
    }

    public override async Task<ReadToDoResponse> ReadToDo(ReadToDoRequest request, ServerCallContext context)
    {
        if(request.Id <= 0)
        {
            throw new RpcException(new Status(StatusCode.InvalidArgument, "Id must be greater than zero."));
        }       

        var todoItem = await _dbContext.ToDoItems.FindAsync(request.Id);
        if(todoItem == null)
        {
            throw new RpcException(new Status(StatusCode.NotFound, $"ToDo Item with Id={request.Id} is not found."));
        } 
       
        return await Task.FromResult(new ReadToDoResponse
        {
            Id = todoItem.Id,
            Title = todoItem.Title,
            Description = todoItem.Description,
            ToDoStatus = todoItem.ToDoStatus
        });
    }  

    public override async Task<GetAllResponse> ListToDos(GetAllRequest request, ServerCallContext context)
    {
        var response = new GetAllResponse();
        var todoItems = _dbContext.ToDoItems.ToList();

        foreach(var item in todoItems)
        {
            response.ToDo.Add(new ReadToDoResponse
            {
                Id = item.Id,
                Title = item.Title,
                Description = item.Description,
                ToDoStatus = item.ToDoStatus
            });
        }   

        return await Task.FromResult(response);
    } 

    public override async Task<UpdateToDoResponse> UpdateToDo(UpdateToDoRequest request, ServerCallContext context)
    {
        if(request.Id <= 0)
        {
            throw new RpcException(new Status(StatusCode.InvalidArgument, "Id must be greater than zero."));
        }
        var todoItem = await _dbContext.ToDoItems.FindAsync(request.Id);
        if(todoItem == null)
        {
            throw new RpcException(new Status(StatusCode.NotFound, $"ToDo Item with Id={request.Id} is not found."));
        } 

        todoItem.Title = request.Title;
        todoItem.Description = request.Description;
        todoItem.ToDoStatus = request.ToDoStatus;

        await _dbContext.SaveChangesAsync();

        return await Task.FromResult(new UpdateToDoResponse
        {
            Id = todoItem.Id,
        });
    }

    public override async Task<DeleteToDoResponse> DeleteToDo(DeleteToDoRequest request, ServerCallContext context)
    {
        if(request.Id <= 0)
        {
            throw new RpcException(new Status(StatusCode.InvalidArgument, "Id must be greater than zero."));
        }
        var todoItem = await _dbContext.ToDoItems.FindAsync(request.Id);
        if(todoItem == null)
        {
            throw new RpcException(new Status(StatusCode.NotFound, $"ToDo Item with Id={request.Id} is not found."));
        } 
        _dbContext.ToDoItems.Remove(todoItem);
        await _dbContext.SaveChangesAsync();    

        return await Task.FromResult(new DeleteToDoResponse
        {
            Id = request.Id
        });
    }
}