using Amazon.S3;
using Amazon.S3.Model;
using Microsoft.Extensions.Options;

public class R2Settings
{
    public string Endpoint { get; set; }
    public string Bucket { get; set; }
    public string AccessKey { get; set; }
    public string SecretKey { get; set; }
}

public class R2Service
{
    private readonly AmazonS3Client _client;
    private readonly string _bucket;

    public R2Service(IOptions<R2Settings> options)
    {
        var r2 = options.Value;
        _bucket = r2.Bucket;

        var config = new AmazonS3Config
        {
            ServiceURL = r2.Endpoint,
            ForcePathStyle = true,
        };

        _client = new AmazonS3Client(r2.AccessKey, r2.SecretKey, config);
    }

    // Kiçik fayllar üçün upload
    public async Task UploadFileAsync(string key, Stream fileStream, string contentType)
    {
        using var ms = new MemoryStream();
        await fileStream.CopyToAsync(ms);
        ms.Position = 0;

        var request = new PutObjectRequest
        {
            BucketName = _bucket,
            Key = key,
            InputStream = ms,
            ContentType = contentType
        };

        await _client.PutObjectAsync(request);
    }

    public async Task<byte[]> GetFileAsync(string key)
    {
        var request = new GetObjectRequest
        {
            BucketName = _bucket,
            Key = key
        };

        using var response = await _client.GetObjectAsync(request);
        using var ms = new MemoryStream();
        await response.ResponseStream.CopyToAsync(ms);
        return ms.ToArray();
    }
}