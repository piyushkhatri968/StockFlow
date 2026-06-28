using StockFlow.Application.Entities;

namespace StockFlow.Application.Interfaces;

public interface IJwtService
{
    string GenerateToken(User user);
}
