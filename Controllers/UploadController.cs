using Amazon.S3;
using Amazon.S3.Model;
using Microsoft.AspNetCore.Mvc;

namespace cloudflare_storage.Controllers;

[Route("api/upload")]
[ApiController]
public class UploadController : ControllerBase
{
    private readonly AmazonS3Client _s3Client;
    private readonly string _bucketName;

    public UploadController(IConfiguration config)
    {
        var r2Settings = config.GetSection("R2");
        var accessKey = r2Settings["AccessKey"];
        var secretKey = r2Settings["SecretKey"];
        var endpoint = r2Settings["Endpoint"];
        _bucketName = r2Settings["Bucket"];

        var s3Config = new AmazonS3Config
        {
            ServiceURL = endpoint,
            ForcePathStyle = true
        };

        _s3Client = new AmazonS3Client(accessKey, secretKey, s3Config);
    }
    [HttpGet("generate-upload-url")]
    public IActionResult GenerateUploadUrl([FromQuery] string fileName)
    {
        if (string.IsNullOrWhiteSpace(fileName))
            return BadRequest("fileName query parameter is required.");

        var request = new GetPreSignedUrlRequest
        {
            BucketName = _bucketName,
            Key = fileName,
            Verb = HttpVerb.PUT,
            Expires = DateTime.UtcNow.AddMinutes(15) 
        };

        string url = _s3Client.GetPreSignedURL(request);

        return Ok(new { url });
    }
    [HttpGet("download")]
    public async Task<IActionResult> DownloadFile([FromQuery] string fileName)
    {
        if (string.IsNullOrWhiteSpace(fileName))
            return BadRequest("fileName query parameter is required.");

        var request = new GetPreSignedUrlRequest
        {
            BucketName = _bucketName,
            Key = fileName,
            Verb = HttpVerb.GET,
            Expires = DateTime.UtcNow.AddMinutes(15)
        };

        string url = _s3Client.GetPreSignedURL(request);

        return Ok(new { url });
    }
    [HttpGet("list")]
    public async Task<IActionResult> ListFiles()
    {
        var request = new ListObjectsV2Request
        {
            BucketName = _bucketName
        };

        var response = await _s3Client.ListObjectsV2Async(request);
        var files = response.S3Objects.Select(o => new { o.Key, o.Size, o.LastModified });

        return Ok(files);
    }
}