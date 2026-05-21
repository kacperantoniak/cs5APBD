using cs5APBD.Data;
using cs5APBD.Models.DTOs;
using cs5APBD.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace cs5APBD.Services
{
    public class PCService : IPCService
    {
        private readonly AppDbContext _context;

        public PCService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<PcResponseDto>> GetAllPcsAsync()
        {
            return await _context.PCs
                .Select(p => new PcResponseDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Weight = p.Weight,
                    Warranty = p.Warranty,
                    CreatedAt = p.CreatedAt,
                    Stock = p.Stock
                })
                .ToListAsync();
        }

        public async Task<PcWithComponentsDto?> GetPcWithComponentsAsync(int id)
        {
            var pc = await _context.PCs
                .Include(p => p.PCComponents)
                    .ThenInclude(pc => pc.Component)
                        .ThenInclude(c => c.Manufacturer)
                .Include(p => p.PCComponents)
                    .ThenInclude(pc => pc.Component)
                        .ThenInclude(c => c.Type)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (pc == null) return null;

            return new PcWithComponentsDto
            {
                Id = pc.Id,
                Name = pc.Name,
                Weight = pc.Weight,
                Warranty = pc.Warranty,
                CreatedAt = pc.CreatedAt,
                Stock = pc.Stock,
                Components = [.. pc.PCComponents.Select(pcComp => new ComponentInPcDto
                {
                    Amount = pcComp.Amount,
                    Component = new ComponentDetailDto
                    {
                        Code = pcComp.Component.Code,
                        Name = pcComp.Component.Name,
                        Description = pcComp.Component.Description,
                        Manufacturer = new ManufacturerDto
                        {
                            Id = pcComp.Component.Manufacturer.Id,
                            Abbreviation = pcComp.Component.Manufacturer.Abbreviation,
                            FullName = pcComp.Component.Manufacturer.FullName,
                            FoundationDate = pcComp.Component.Manufacturer.FoundationDate
                        },
                        Type = new ComponentTypeDto
                        {
                            Id = pcComp.Component.Type.Id,
                            Abbreviation = pcComp.Component.Type.Abbreviation,
                            Name = pcComp.Component.Type.Name
                        }
                    }
                })]
            };
        }

        public async Task<PcResponseDto> CreatePcAsync(CreatePcRequestDto dto)
        {
            var pc = new PC
            {
                Name = dto.Name,
                Weight = dto.Weight,
                Warranty = dto.Warranty,
                CreatedAt = dto.CreatedAt,
                Stock = dto.Stock
            };

            _context.PCs.Add(pc);
            await _context.SaveChangesAsync();

            return new PcResponseDto
            {
                Id = pc.Id,
                Name = pc.Name,
                Weight = pc.Weight,
                Warranty = pc.Warranty,
                CreatedAt = pc.CreatedAt,
                Stock = pc.Stock
            };
        }

        public async Task<PcResponseDto?> UpdatePcAsync(int id, UpdatePcRequestDto dto)
        {
            var pc = await _context.PCs.FindAsync(id);
            if (pc == null) return null;

            pc.Name = dto.Name;
            pc.Weight = dto.Weight;
            pc.Warranty = dto.Warranty;
            pc.CreatedAt = dto.CreatedAt;
            pc.Stock = dto.Stock;

            await _context.SaveChangesAsync();

            return new PcResponseDto
            {
                Id = pc.Id,
                Name = pc.Name,
                Weight = pc.Weight,
                Warranty = pc.Warranty,
                CreatedAt = pc.CreatedAt,
                Stock = pc.Stock
            };
        }

        public async Task<bool> DeletePcAsync(int id)
        {
            var pc = await _context.PCs.FindAsync(id);
            if (pc == null) return false;

            _context.PCs.Remove(pc);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}