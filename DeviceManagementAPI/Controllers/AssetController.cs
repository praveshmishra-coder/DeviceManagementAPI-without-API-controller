using Microsoft.AspNetCore.Mvc;
using AutoMapper;
using DeviceManagementAPI.Services.Interfaces;
using DeviceManagementAPI.DTOs;
using DeviceManagementAPI.Models;

namespace DeviceManagementAPI.Controllers
{
    public class AssetController : ControllerBase
    {
        private readonly IAssetRepository _assetRepository;
        private readonly IMapper _mapper;
        private readonly ILogger<AssetController> _logger;

        public AssetController(
            IAssetRepository assetRepository,
            IMapper mapper,
            ILogger<AssetController> logger)
        {
            _assetRepository = assetRepository;
            _mapper = mapper;
            _logger = logger;
        }


        public async Task<IEnumerable<AssetResponseDTO>> GetAllAssets()
        {
            try
            {
                var assets = await _assetRepository.GetAllAssetsAsync();
                return _mapper.Map<IEnumerable<AssetResponseDTO>>(assets);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving assets.");
                throw;
            }
        }

        public async Task<AssetResponseDTO?> GetAssetById(int id)
        {
            try
            {
                var asset = await _assetRepository.GetAssetByIdAsync(id);
                if (asset == null)
                {
                    _logger.LogWarning("Asset with ID {Id} not found.", id);
                    return null;
                }

                return _mapper.Map<AssetResponseDTO>(asset);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving asset with ID {Id}.", id);
                throw;
            }
        }

        public async Task<AssetResponseDTO> AddAsset(AssetRequestDTO dto)
        {
            try
            {
                var asset = _mapper.Map<Asset>(dto);
                var newId = await _assetRepository.AddAssetAsync(asset);

                asset.AssetId = newId;
                _logger.LogInformation("Asset created with ID {Id}.", newId);

                return _mapper.Map<AssetResponseDTO>(asset);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding new asset.");
                throw;
            }
        }


        public async Task<bool> UpdateAsset(int id, AssetRequestDTO dto)
        {
            try
            {
                var existingAsset = await _assetRepository.GetAssetByIdAsync(id);
                if (existingAsset == null)
                {
                    _logger.LogWarning("Asset with ID {Id} not found for update.", id);
                    return false;
                }

                _mapper.Map(dto, existingAsset);
                await _assetRepository.UpdateAssetAsync(existingAsset);

                _logger.LogInformation("Asset with ID {Id} updated successfully.", id);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating asset with ID {Id}.", id);
                throw;
            }
        }

        public async Task<bool> DeleteAsset(int id)
        {
            try
            {
                var existingAsset = await _assetRepository.GetAssetByIdAsync(id);
                if (existingAsset == null)
                {
                    _logger.LogWarning("Asset with ID {Id} not found for deletion.", id);
                    return false;
                }

                await _assetRepository.DeleteAssetAsync(id);

                _logger.LogInformation("Asset with ID {Id} deleted successfully.", id);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting asset with ID {Id}.", id);
                throw;
            }
        }
    }
}
