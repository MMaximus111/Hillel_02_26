namespace Lesson9.Infrastructure.Database;

public interface IDbConnector
{
    void Connect();
    
    void Insert(object obj);
    
    void Update(object obj);
    
    void Delete(object obj);
}