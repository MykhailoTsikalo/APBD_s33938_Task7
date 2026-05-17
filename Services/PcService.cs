using Microsoft.EntityFrameworkCore;
using Task7.Context;
using Task7.DTOs;

namespace Task7.Services
{
    public class PcService : IPcService
    {
        private readonly AppDbContext _context;
        public PcService(AppDbContext context)
        {
            _context = context;
        }


        public Task<PcResponseDTO> CreateAsync(PcCreateDTO dto)
        {
            throw new NotImplementedException();
        }

        public Task<bool> DeleteAsync(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<PcResponseDTO>> GetAllAsync()
        {
            return await _context.Pcs.Select(p => new PcResponseDTO
            {
                Id = p.Id,
                Name = p.Name,
                Weight = p.Weight,
                Warranty = p.Warranty,
                CreatedAt = p.CreatedAt,
                Stock = p.Stock
            }).ToListAsync();
        }

        public async Task<IEnumerable<ComponentResponseDTO>> GetComponentsAsync(int id)
        {
            var pcExist = await _context.Pcs.AnyAsync(p => p.Id == id);
            if(!pcExist)
                return null;

            return await _context.PcComponents.Where(pc => pc.PcId == id)
                .Select(pc => new ComponentResponseDTO { 
                    Name = pc.Component.Name,
                    Type = pc.Component.ComponentType.Name,
                    Quantity = pc.Amount
                }).ToListAsync();
        }

        public Task<bool> UpdateAsync(int id, PcCreateDTO dto)
        {
            throw new NotImplementedException();
        }
    }
}
