namespace QUALIFY_FAPP_SURVEYJS_PROD.Models.DTOs
{
    public record BlobImageUploadRequest(string FileName, Stream FileStream, string SurveyIdentifier, 
        bool IsTemplate);
}
