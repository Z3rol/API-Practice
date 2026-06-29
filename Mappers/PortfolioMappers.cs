using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Dtos.Stock;
using api.Models;

namespace api.Mappers
{
    public static class PortfolioMappers
    {
        public static StockDto ToStockDtoFromPortfolio(this Portfolio portfolio)
        {
            return new StockDto
            {
                Id = portfolio.StockId,
                Symbol = portfolio.Stock.Symbol,
                CompanyName = portfolio.Stock.CompanyName,
                Purchase = portfolio.Stock.Purchase,
                LastDiv = portfolio.Stock.LastDiv,
                Industry = portfolio.Stock.Industry,
                MarketCap = portfolio.Stock.MarketCap,
                Comments = portfolio.Stock.Comments
                    .Select(c => c.ToCommentDto())
                    .ToList()
            };
        }
    }
}