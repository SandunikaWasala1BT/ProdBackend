using Microsoft.Xrm.Sdk;
using QUALIFY_FAPP_SURVEYJS_PROD.Models.DTOs;

namespace QUALIFY_FAPP_SURVEYJS_PROD.Repository.DataverseRespository
{
    public interface IDataverseRepository
    {
        Task<Entity?> GetSurveyJsonAsync(string surveyidentifier);
        Task<IEnumerable<FontStyleDto>> GetSurveyFontStyesAsync(string surveyidentifier);
        Task<bool> IsLicenseBlocksConfiguredInDataverse(string newOriginUrl);
    }
}
