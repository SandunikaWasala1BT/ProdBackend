using QUALIFY_FAPP_SURVEYJS_PROD.Models.DTOs;

namespace QUALIFY_FAPP_SURVEYJS_PROD.Repository.BlobRepository
{
    public interface IBlobRepository
    {
        Task<string> UploadBlobFile(BlobImageUploadRequest request);
        Task GenerateBlobFolderFromTemplate(BlobFolderGenerateRequest request);
    }
}
