using AutoMapper;
using Microsoft.EntityFrameworkCore;
using ProductApi.Data;
using ProductApi.Data.Models;
using ProductApi.DTO.Order;
using ProductApi.DTO.Pagination;

namespace ProductApi.Services
{
    public class OrderService : IOrderService
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public OrderService(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<PageResponse<OrderDTO>> GetPagedAsync(OrderQueryParams queryParams)
        {
            var query = _context.Orders.AsNoTracking().Where(o => !o.IsDeleted);

            // Фільтрація
            if (!string.IsNullOrWhiteSpace(queryParams.CustomerName))
            {
                var name = queryParams.CustomerName.Trim().ToLower();
                query = query.Where(o => o.CustomerName.ToLower().Contains(name));
            }

            if (!string.IsNullOrWhiteSpace(queryParams.Status))
            {
                var status = queryParams.Status.Trim().ToLower();
                query = query.Where(o => o.Status.ToLower() == status);
            }

            if (queryParams.MinTotal.HasValue)
            {
                query = query.Where(o => o.TotalPrice >= queryParams.MinTotal.Value);
            }

            if (queryParams.MaxTotal.HasValue)
            {
                query = query.Where(o => o.TotalPrice <= queryParams.MaxTotal.Value);
            }

            // Кількість рахуємо після фільтрів, але до пагінації
            var totalCount = await query.CountAsync();

            // Сортування
            var desc = queryParams.IsSortDescending;
            IOrderedQueryable<Order> sorted = queryParams.SortBy.ToLower() switch
            {
                "customername" => desc ? query.OrderByDescending(o => o.CustomerName) : query.OrderBy(o => o.CustomerName),
                "status" => desc ? query.OrderByDescending(o => o.Status) : query.OrderBy(o => o.Status),
                "totalprice" => desc ? query.OrderByDescending(o => o.TotalPrice) : query.OrderBy(o => o.TotalPrice),
                _ => desc ? query.OrderByDescending(o => o.CreatedDate) : query.OrderBy(o => o.CreatedDate)
            };

            // Пагінація (ThenBy по Id дає стабільний порядок між сторінками)
            var items = await sorted
                .ThenBy(o => o.Id)
                .Skip((queryParams.PageNumber - 1) * queryParams.PageSize)
                .Take(queryParams.PageSize)
                .ToListAsync();

            return new PageResponse<OrderDTO>(
                _mapper.Map<List<OrderDTO>>(items), totalCount, queryParams.PageNumber, queryParams.PageSize);
        }

        public async Task<OrderDTO> CreateAsync(CreateOrderDTO dto)
        {
            var order = _mapper.Map<Order>(dto);

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            return _mapper.Map<OrderDTO>(order);
        }
    }
}
