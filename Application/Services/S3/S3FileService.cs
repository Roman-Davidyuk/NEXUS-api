using Amazon.S3;
using Amazon.S3.Model;
using Amazon.S3.Transfer;
using Microsoft.Extensions.Configuration;


namespace Application.Services.S3;

public class S3FileService : IS3FileService
{
    private readonly IAmazonS3 _s3Client;
    private readonly string _bucketName;
    private readonly string _publicUrl;

    public S3FileService(IAmazonS3 s3Client, IConfiguration configuration)
    {
        _s3Client = s3Client;

        _bucketName = configuration["Storage:BucketName"]!;
        _publicUrl = configuration["Storage:PublicUrl"]!;
    }

    public async Task<string> UploadAsync(Stream fileStream, string fileName, string contentType,
        CancellationToken cancellationToken)
    {
        var uploadRequest = new TransferUtilityUploadRequest
        {
            InputStream = fileStream,
            Key = fileName,
            BucketName = _bucketName,
            ContentType = contentType,
            DisablePayloadSigning = true
        };

        var transferUtility = new TransferUtility(_s3Client);
        await transferUtility.UploadAsync(uploadRequest, cancellationToken);

        return $"{_publicUrl}/{fileName}";
    }

    public async Task<Stream> DownloadAsync(string fileName, CancellationToken cancellationToken)
    {
        try
        {
            var response = await _s3Client.GetObjectAsync(_bucketName, fileName, cancellationToken);
            var memoryStream = new MemoryStream();
            await response.ResponseStream.CopyToAsync(memoryStream, cancellationToken);
            memoryStream.Position = 0;
            return memoryStream;
        }
        catch (AmazonS3Exception e) when (e.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            return Stream.Null;
        }
    }

    public async Task DeleteAsync(string fileName, CancellationToken cancellationToken)
    {
        var deleteRequest = new DeleteObjectRequest
        {
            BucketName = _bucketName,
            Key = fileName
        };

        await _s3Client.DeleteObjectAsync(deleteRequest, cancellationToken);
    }
}