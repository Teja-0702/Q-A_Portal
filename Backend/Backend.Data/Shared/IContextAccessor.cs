namespace Backend.Data;

public interface IContextAccessor
{
    string GetCurrentUserId();
}