using TransportionWebApi.BL.Interfaces;
using TransportionWebApi.Core.Constants;
using TransportionWebApi.Core.Exceptions;
using TransportionWebApi.Core.Interfaces;
using TransportionWebApi.Core.Interfaces.Repositories;
using TransportionWebApi.Entities.DTOs.Personnel;
using TransportionWebApi.Entities.Entities;

namespace TransportionWebApi.BL.Services
{
    public class PersonnelPreferenceService
        : IPersonnelPreferenceService
    {
        private readonly IGenericRepository<Personnel>
            _personnelRepository;

        private readonly ICurrentUserService
            _currentUserService;

        private readonly IUnitOfWork _unitOfWork;

        public PersonnelPreferenceService(
            IGenericRepository<Personnel> personnelRepository,
            ICurrentUserService currentUserService,
            IUnitOfWork unitOfWork)
        {
            _personnelRepository = personnelRepository;
            _currentUserService = currentUserService;
            _unitOfWork = unitOfWork;
        }

        public async Task<PreferredLanguageDto>
            GetLanguageAsync()
        {
            var personnel = await GetCurrentPersonnelAsync();

            return new PreferredLanguageDto
            {
                PreferredLanguage = personnel.PreferredLanguage
            };
        }

        public async Task<PreferredLanguageDto>
            UpdateLanguageAsync(
                UpdatePreferredLanguageDto request)
        {
            var personnel = await GetCurrentPersonnelAsync();

            var language = SupportedLanguages.Normalize(
                request.PreferredLanguage);

            if (language == null)
            {
                throw new ValidationException(
    ApiMessageKeys.UnsupportedLanguage);
            }

            if (personnel.PreferredLanguage != language)
            {
                personnel.PreferredLanguage = language;

                personnel.UpdatedDate = DateTime.UtcNow;

                personnel.UpdatedBy = personnel.Id;

                _personnelRepository.Update(personnel);

                await _unitOfWork.SaveChangesAsync();
            }

            return new PreferredLanguageDto
            {
                PreferredLanguage = personnel.PreferredLanguage
            };
        }

        private async Task<Personnel>
            GetCurrentPersonnelAsync()
        {
            var personnelId = _currentUserService.PersonnelId;

            if (!_currentUserService.IsAuthenticated ||
                !personnelId.HasValue ||
                personnelId.Value == Guid.Empty)
            {
                throw new UnauthorizedException(
    ApiMessageKeys.InvalidPersonnelIdentity);
            }

            var personnel = await _personnelRepository
                .GetByIdAsync(personnelId.Value);

            if (personnel == null ||
                !personnel.IsActive ||
                personnel.IsDeleted)
            {
                throw new UnauthorizedException(
    ApiMessageKeys.PersonnelAccountUnavailable);
            }

            return personnel;
        }
    }
}