using Microsoft.EntityFrameworkCore;
using System.Runtime.InteropServices;
using Task7.Context;
using Task7.DTOs;
using Task7.Entities;

namespace Task7.Services
{
    public class PcService : IPcService
    {
        private readonly AppDbContext _context;
        public PcService(AppDbContext context)
        {
            _context = context;
        }


        public async Task<PcResponseDTO> CreateAsync(PcCreateDTO dto)
        {
            var pc = new Pc
            {
                Name = dto.Name,
                Weight = dto.Weight,
                Warranty = dto.Warranty,
                CreatedAt = dto.CreatedAt,
                Stock = dto.Stock
            };

            _context.Add(pc);
            await _context.SaveChangesAsync();

            return new PcResponseDTO
            {
                Id = pc.Id,
                Name = pc.Name,
                Weight = pc.Weight,
                Warranty = pc.Warranty,
                CreatedAt = pc.CreatedAt,
                Stock = pc.Stock
            };

        }

        public async Task<bool> DeleteAsync(int id)
        {
            var pc = await _context.Pcs.FindAsync(id);

            if (pc == null)
                return false;

            _context.Remove(pc);
            await _context.SaveChangesAsync();

            return true;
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

        public async Task<bool> UpdateAsync(int id, PcCreateDTO dto)
        {
            var pc = await _context.Pcs.FindAsync(id);
            if (pc == null)
                return false;

            pc.Name = dto.Name;
            pc.Weight = dto.Weight;
            pc.Warranty = dto.Warranty;
            pc.CreatedAt = dto.CreatedAt;
            pc.Stock = dto.Stock;

            await _context.SaveChangesAsync();
            return true;
        }
    }
}
