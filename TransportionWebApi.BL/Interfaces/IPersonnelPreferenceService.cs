using TransportionWebApi.Entities.DTOs.Personnel;

namespace TransportionWebApi.BL.Interfaces
{
    public interface IPersonnelPreferenceService
    {
        Task<PreferredLanguageDto> GetLanguageAsync();

        Task<PreferredLanguageDto> UpdateLanguageAsync(
            UpdatePreferredLanguageDto request);
    }
}