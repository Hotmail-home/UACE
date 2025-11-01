using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Net;
using System.IO;
using System.Threading.Tasks;

namespace UACE.Web
{
    /// <summary>
    /// Web Scraping Engine - extracts content from web pages
    /// Handles various content types and structures
    /// </summary>
    public class WebScraper
    {
        // Configuration
        public int TimeoutSeconds { get; set; } = 30;
        public string UserAgent { get; set; } = "UACE-WebScraper/1.0 (Educational Purpose)";
        public int MaxRetries { get; set; } = 3;
        public bool FollowRedirects { get; set; } = true;
        public bool RespectRobotsTxt { get; set; } = true;

        // Content extraction settings
        public bool ExtractTitle { get; set; } = true;
        public bool ExtractMeta { get; set; } = true;
        public bool ExtractLinks { get; set; } = true;
        public bool ExtractImages { get; set; } = false;
        public bool CleanHTML { get; set; } = true;
        public bool PreserveStructure { get; set; } = false;

        // Filters
        public HashSet<string> AllowedDomains { get; set; } = new HashSet<string>();
        public HashSet<string> BlockedDomains { get; set; } = new HashSet<string>();
        public HashSet<string> AllowedContentTypes { get; set; } = new HashSet<string> 
        { 
            "text/html", "text/plain", "text/xml", "application/xml", "application/json" 
        };

        // Cache
        private Dictionary<string, CachedContent> contentCache;
        private Dictionary<string, RobotsTxt> robotsCache;

        // HTML patterns
        private  Regex titleRegex;
        private  Regex metaRegex;
        private  Regex linkRegex;
        private  Regex imageRegex;
        private  Regex scriptRegex;
        private  Regex styleRegex;
        private  Regex commentRegex;

        public WebScraper()
        {
            contentCache = new Dictionary<string, CachedContent>();
            robotsCache = new Dictionary<string, RobotsTxt>();
            
            InitializePatterns();
        }

        #region Pattern Initialization

        private void InitializePatterns()
        {
            // HTML tag patterns
            titleRegex = new Regex(@"<title[^>]*>(.*?)</title>", RegexOptions.IgnoreCase | RegexOptions.Singleline);
            metaRegex = new Regex(@"<meta[^>]*name\s*=\s*[""']([^""']*)[""'][^>]*content\s*=\s*[""']([^""']*)[""'][^>]*>|<meta[^>]*content\s*=\s*[""']([^""']*)[""'][^>]*name\s*=\s*[""']([^""']*)[""'][^>]*>", RegexOptions.IgnoreCase | RegexOptions.Singleline);
            linkRegex = new Regex(@"<a[^>]*href\s*=\s*[""']([^""']*)[""'][^>]*>(.*?)</a>", RegexOptions.IgnoreCase | RegexOptions.Singleline);
            imageRegex = new Regex(@"<img[^>]*src\s*=\s*[""']([^""']*)[""'][^>]*>", RegexOptions.IgnoreCase | RegexOptions.Singleline);
            scriptRegex = new Regex(@"<script[^>]*>.*?</script>", RegexOptions.IgnoreCase | RegexOptions.Singleline);
            styleRegex = new Regex(@"<style[^>]*>.*?</style>", RegexOptions.IgnoreCase | RegexOptions.Singleline);
            commentRegex = new Regex(@"<!--.*?-->", RegexOptions.Singleline);
        }

        #endregion

        #region Main Scraping Methods

        /// <summary>
        /// Scrapes content from a URL
        /// </summary>
        public async Task<ScrapedContent> ScrapeAsync(string url)
        {
            if (string.IsNullOrEmpty(url))
                throw new ArgumentException("URL cannot be null or empty");

            // Validate URL
            if (!IsValidUrl(url))
                throw new ArgumentException("Invalid URL format");

            // Check domain restrictions
            if (!IsDomainAllowed(url))
                throw new InvalidOperationException($"Domain not allowed: {GetDomain(url)}");

            // Check cache
            if (contentCache.ContainsKey(url))
            {
                var cached = contentCache[url];
                if (DateTime.Now - cached.Timestamp < TimeSpan.FromHours(1))
                {
                    return cached.Content;
                }
            }

            // Check robots.txt
            if (RespectRobotsTxt && !IsAllowedByRobots(url))
                throw new InvalidOperationException($"Access denied by robots.txt for {url}");

            // Scrape content
            var content = await ScrapeContentAsync(url);

            // Cache result
            contentCache[url] = new CachedContent
            {
                Url = url,
                Content = content,
                Timestamp = DateTime.Now
            };

            return content;
        }

        /// <summary>
        /// Scrapes content from a URL (synchronous version)
        /// </summary>
        public ScrapedContent Scrape(string url)
        {
            return ScrapeAsync(url).GetAwaiter().GetResult();
        }

        /// <summary>
        /// Scrapes multiple URLs
        /// </summary>
        public async Task<List<ScrapedContent>> ScrapeMultipleAsync(IEnumerable<string> urls)
        {
            var tasks = urls.Select(url => ScrapeAsync(url));
            var results = await Task.WhenAll(tasks);
            return results.ToList();
        }

        #endregion

        #region Content Extraction

        /// <summary>
        /// Main content extraction method
        /// </summary>
        private async Task<ScrapedContent> ScrapeContentAsync(string url)
        {
            try
            {
                // Download HTML
                string html = await DownloadHTMLAsync(url);

                // Extract content
                var content = new ScrapedContent
                {
                    Url = url,
                    Title = ExtractTitle ? ExtractTitleFromHTML(html) : string.Empty,
                    MainContent = ExtractMainContent(html),
                    MetaData = ExtractMeta ? ExtractMetaData(html) : new Dictionary<string, string>(),
                    Links = ExtractLinks ? ExtractLinksFromHTML(html) : new List<string>(),
                    Images = ExtractImages ? ExtractImagesFromHTML(html) : new List<string>(),
                    ContentType = DetectContentType(html),
                    Language = DetectLanguage(html),
                    WordCount = CountWords(html),
                    CharacterCount = html.Length,
                    ScrapedAt = DateTime.Now
                };

                return content;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Failed to scrape content from {url}: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Downloads HTML from URL
        /// </summary>
        private async Task<string> DownloadHTMLAsync(string url)
        {
            var request = WebRequest.Create(url) as HttpWebRequest;
            if (request == null)
                throw new InvalidOperationException("Failed to create HTTP request");

            // Configure request
            request.UserAgent = UserAgent;
            request.Timeout = TimeoutSeconds * 1000;
            request.AllowAutoRedirect = FollowRedirects;
            request.Method = "GET";

            // Add headers
            request.Headers.Add("Accept", "text/html,application/xhtml+xml,application/xml;q=0.9,*/*;q=0.8");
            request.Headers.Add("Accept-Language", "en-US,en;q=0.5");
            request.Headers.Add("Accept-Encoding", "gzip, deflate");

            try
            {
                using (var response = await request.GetResponseAsync() as HttpWebResponse)
                {
                    if (response == null)
                        throw new InvalidOperationException("No response received");

                    // Check content type
                    string contentType = response.ContentType?.ToLower() ?? string.Empty;
                    if (!IsContentTypeAllowed(contentType))
                        throw new InvalidOperationException($"Content type not allowed: {contentType}");

                    // Read response
                    using (var stream = response.GetResponseStream())
                    using (var reader = new StreamReader(stream))
                    {
                        return await reader.ReadToEndAsync();
                    }
                }
            }
            catch (WebException ex)
            {
                throw new InvalidOperationException($"HTTP request failed: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Extracts title from HTML
        /// </summary>
        private string ExtractTitleFromHTML(string html)
        {
            var match = titleRegex.Match(html);
            return match.Success ? CleanText(match.Groups[1].Value) : string.Empty;
        }

        /// <summary>
        /// Extracts main content from HTML
        /// </summary>
        private string ExtractMainContent(string html)
        {
            if (CleanHTML)
            {
                // Remove scripts, styles, and comments
                html = scriptRegex.Replace(html, "");
                html = styleRegex.Replace(html, "");
                html = commentRegex.Replace(html, "");

                // Remove HTML tags
                var tagRegex = new Regex(@"<[^>]*>");
                html = tagRegex.Replace(html, " ");

                // Clean up whitespace
                html = Regex.Replace(html, @"\s+", " ");
                html = html.Trim();
            }

            return html;
        }

        /// <summary>
        /// Extracts meta data from HTML
        /// </summary>
        private Dictionary<string, string> ExtractMetaData(string html)
        {
            var metaData = new Dictionary<string, string>();

            var matches = metaRegex.Matches(html);
            foreach (Match match in matches)
            {
                string name = match.Groups[1].Success ? match.Groups[1].Value : match.Groups[4].Value;
                string content = match.Groups[2].Success ? match.Groups[2].Value : match.Groups[3].Value;

                if (!string.IsNullOrEmpty(name) && !string.IsNullOrEmpty(content))
                {
                    metaData[name.ToLower()] = CleanText(content);
                }
            }

            return metaData;
        }

        /// <summary>
        /// Extracts links from HTML
        /// </summary>
        private List<string> ExtractLinksFromHTML(string html)
        {
            var links = new List<string>();
            var matches = linkRegex.Matches(html);

            foreach (Match match in matches)
            {
                string href = match.Groups[1].Value;
                if (!string.IsNullOrEmpty(href))
                {
                    // Convert relative URLs to absolute
                    string absoluteUrl = ConvertToAbsoluteUrl(href, GetBaseUrl(html));
                    if (!string.IsNullOrEmpty(absoluteUrl))
                    {
                        links.Add(absoluteUrl);
                    }
                }
            }

            return links.Distinct().ToList();
        }

        /// <summary>
        /// Extracts images from HTML
        /// </summary>
        private List<string> ExtractImagesFromHTML(string html)
        {
            var images = new List<string>();
            var matches = imageRegex.Matches(html);

            foreach (Match match in matches)
            {
                string src = match.Groups[1].Value;
                if (!string.IsNullOrEmpty(src))
                {
                    // Convert relative URLs to absolute
                    string absoluteUrl = ConvertToAbsoluteUrl(src, GetBaseUrl(html));
                    if (!string.IsNullOrEmpty(absoluteUrl))
                    {
                        images.Add(absoluteUrl);
                    }
                }
            }

            return images.Distinct().ToList();
        }

        #endregion

        #region Utility Methods

        /// <summary>
        /// Validates URL format
        /// </summary>
        private bool IsValidUrl(string url)
        {
            return Uri.TryCreate(url, UriKind.Absolute, out Uri uriResult) && 
                   (uriResult.Scheme == Uri.UriSchemeHttp || uriResult.Scheme == Uri.UriSchemeHttps);
        }

        /// <summary>
        /// Checks if domain is allowed
        /// </summary>
        private bool IsDomainAllowed(string url)
        {
            string domain = GetDomain(url);

            // Check blocked domains
            if (BlockedDomains.Contains(domain))
                return false;

            // Check allowed domains (if specified)
            if (AllowedDomains.Count > 0 && !AllowedDomains.Contains(domain))
                return false;

            return true;
        }

        /// <summary>
        /// Extracts domain from URL
        /// </summary>
        private string GetDomain(string url)
        {
            try
            {
                var uri = new Uri(url);
                return uri.Host;
            }
            catch
            {
                return string.Empty;
            }
        }

        /// <summary>
        /// Checks if content type is allowed
        /// </summary>
        private bool IsContentTypeAllowed(string contentType)
        {
            return AllowedContentTypes.Any(allowed => contentType.Contains(allowed));
        }

        /// <summary>
        /// Checks robots.txt compliance
        /// </summary>
        private bool IsAllowedByRobots(string url)
        {
            try
            {
                string domain = GetDomain(url);
                if (!robotsCache.ContainsKey(domain))
                {
                    robotsCache[domain] = FetchRobotsTxt(domain);
                }

                var robots = robotsCache[domain];
                return robots.IsAllowed(url, UserAgent);
            }
            catch
            {
                // If robots.txt can't be fetched or parsed, allow access
                return true;
            }
        }

        /// <summary>
        /// Fetches and parses robots.txt
        /// </summary>
        private RobotsTxt FetchRobotsTxt(string domain)
        {
            try
            {
                string robotsUrl = $"https://{domain}/robots.txt";
                var request = WebRequest.Create(robotsUrl);
                request.Timeout = 10000;

                using (var response = request.GetResponse())
                using (var stream = response.GetResponseStream())
                using (var reader = new StreamReader(stream))
                {
                    string content = reader.ReadToEnd();
                    return new RobotsTxt(content);
                }
            }
            catch
            {
                return new RobotsTxt(""); // Empty robots.txt allows everything
            }
        }

        /// <summary>
        /// Converts relative URL to absolute
        /// </summary>
        private string ConvertToAbsoluteUrl(string relativeUrl, string baseUrl)
        {
            if (string.IsNullOrEmpty(relativeUrl))
                return string.Empty;

            // Already absolute
            if (relativeUrl.StartsWith("http://") || relativeUrl.StartsWith("https://"))
                return relativeUrl;

            // Protocol-relative
            if (relativeUrl.StartsWith("//"))
                return "https:" + relativeUrl;

            // Root-relative
            if (relativeUrl.StartsWith("/"))
            {
                if (string.IsNullOrEmpty(baseUrl))
                    return string.Empty;
                return baseUrl.TrimEnd('/') + relativeUrl;
            }

            // Relative to current page
            if (!string.IsNullOrEmpty(baseUrl))
            {
                return baseUrl.TrimEnd('/') + "/" + relativeUrl;
            }

            return relativeUrl;
        }

        /// <summary>
        /// Gets base URL from HTML
        /// </summary>
        private string GetBaseUrl(string html)
        {
            var baseRegex = new Regex(@"<base[^>]*href\s*=\s*[""']([^""']*)[""']", RegexOptions.IgnoreCase);
            var match = baseRegex.Match(html);
            
            if (match.Success)
                return match.Groups[1].Value;

            // Try to extract from URL (simplified)
            return string.Empty;
        }

        /// <summary>
        /// Cleans text content
        /// </summary>
        private string CleanText(string text)
        {
            if (string.IsNullOrEmpty(text))
                return string.Empty;

            // Decode HTML entities (simplified)
            // In a real implementation, you would use System.Web.HttpUtility.HtmlDecode
            // For now, just return the text as-is

            // Remove extra whitespace
            text = Regex.Replace(text, @"\s+", " ");
            text = text.Trim();

            return text;
        }

        /// <summary>
        /// Detects content type
        /// </summary>
        private string DetectContentType(string html)
        {
            if (html.Contains("<html") || html.Contains("<HTML"))
                return "html";
            else if (html.Contains("{") && html.Contains("}"))
                return "json";
            else if (html.Contains("<") && html.Contains(">"))
                return "xml";
            else
                return "text";
        }

        /// <summary>
        /// Detects language of content
        /// </summary>
        private string DetectLanguage(string html)
        {
            // Check HTML lang attribute
            var langRegex = new Regex(@"lang\s*=\s*[""']([^""']*)[""']", RegexOptions.IgnoreCase);
            var match = langRegex.Match(html);
            if (match.Success)
            {
                string lang = match.Groups[1].Value.ToLower();
                if (lang.StartsWith("ar")) return "ar";
                if (lang.StartsWith("en")) return "en";
            }

            // Simple heuristic based on character analysis
            int arabicChars = html.Count(c => c >= 0x0600 && c <= 0x06FF);
            int englishChars = html.Count(c => (c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z'));

            if (arabicChars > englishChars)
                return "ar";
            else if (englishChars > 0)
                return "en";

            return "unknown";
        }

        /// <summary>
        /// Counts words in text
        /// </summary>
        private int CountWords(string text)
        {
            if (string.IsNullOrEmpty(text))
                return 0;

            // Simple word count
            var words = Regex.Split(text, @"\s+");
            return words.Count(w => !string.IsNullOrEmpty(w));
        }

        #endregion

        #region Cache Management

        /// <summary>
        /// Clears content cache
        /// </summary>
        public void ClearCache()
        {
            contentCache.Clear();
            robotsCache.Clear();
        }

        /// <summary>
        /// Gets cache statistics
        /// </summary>
        public CacheStatistics GetCacheStatistics()
        {
            return new CacheStatistics
            {
                CachedPages = contentCache.Count,
                CachedRobotsTxt = robotsCache.Count,
                TotalCacheSize = contentCache.Values.Sum(c => c.Content.ToString().Length) +
                               robotsCache.Values.Sum(r => r.ToString().Length)
            };
        }

        #endregion
    }

    #region Supporting Classes

    /// <summary>
    /// Represents scraped web content
    /// </summary>
    public class ScrapedContent
    {
        public string Url { get; set; }
        public string Title { get; set; }
        public string MainContent { get; set; }
        public Dictionary<string, string> MetaData { get; set; }
        public List<string> Links { get; set; }
        public List<string> Images { get; set; }
        public string ContentType { get; set; }
        public string Language { get; set; }
        public int WordCount { get; set; }
        public int CharacterCount { get; set; }
        public DateTime ScrapedAt { get; set; }

        public override string ToString()
        {
            return $"ScrapedContent from {Url}\n" +
                   $"Title: {Title}\n" +
                   $"Content Type: {ContentType}\n" +
                   $"Language: {Language}\n" +
                   $"Words: {WordCount}, Characters: {CharacterCount}\n" +
                   $"Links: {Links.Count}, Images: {Images.Count}\n" +
                   $"Scraped at: {ScrapedAt}";
        }
    }

    /// <summary>
    /// Represents cached content
    /// </summary>
    public class CachedContent
    {
        public string Url { get; set; }
        public ScrapedContent Content { get; set; }
        public DateTime Timestamp { get; set; }
    }

    /// <summary>
    /// Simple robots.txt parser
    /// </summary>
    public class RobotsTxt
    {
        private Dictionary<string, List<string>> disallowedPaths;
        private Dictionary<string, List<string>> allowedPaths;

        public RobotsTxt(string content)
        {
            disallowedPaths = new Dictionary<string, List<string>>();
            allowedPaths = new Dictionary<string, List<string>>();
            Parse(content);
        }

        private void Parse(string content)
        {
            string currentUserAgent = "*";
            var lines = content.Split('\n');

            foreach (string line in lines)
            {
                string trimmed = line.Trim();
                if (string.IsNullOrEmpty(trimmed) || trimmed.StartsWith("#"))
                    continue;

                if (trimmed.ToLower().StartsWith("user-agent:"))
                {
                    currentUserAgent = trimmed.Substring(11).Trim();
                    if (!disallowedPaths.ContainsKey(currentUserAgent))
                        disallowedPaths[currentUserAgent] = new List<string>();
                    if (!allowedPaths.ContainsKey(currentUserAgent))
                        allowedPaths[currentUserAgent] = new List<string>();
                }
                else if (trimmed.ToLower().StartsWith("disallow:"))
                {
                    string path = trimmed.Substring(9).Trim();
                    if (!disallowedPaths.ContainsKey(currentUserAgent))
                        disallowedPaths[currentUserAgent] = new List<string>();
                    disallowedPaths[currentUserAgent].Add(path);
                }
                else if (trimmed.ToLower().StartsWith("allow:"))
                {
                    string path = trimmed.Substring(6).Trim();
                    if (!allowedPaths.ContainsKey(currentUserAgent))
                        allowedPaths[currentUserAgent] = new List<string>();
                    allowedPaths[currentUserAgent].Add(path);
                }
            }
        }

        public bool IsAllowed(string url, string userAgent)
        {
            string path = new Uri(url).AbsolutePath;

            // Check specific user agent
            if (disallowedPaths.ContainsKey(userAgent))
            {
                foreach (string disallowed in disallowedPaths[userAgent])
                {
                    if (path.StartsWith(disallowed))
                        return false;
                }
            }

            // Check wildcard
            if (disallowedPaths.ContainsKey("*"))
            {
                foreach (string disallowed in disallowedPaths["*"])
                {
                    if (path.StartsWith(disallowed))
                        return false;
                }
            }

            return true;
        }
    }

    /// <summary>
    /// Cache statistics
    /// </summary>
    public class CacheStatistics
    {
        public int CachedPages { get; set; }
        public int CachedRobotsTxt { get; set; }
        public long TotalCacheSize { get; set; }

        public override string ToString()
        {
            return $"Cache Statistics:\n" +
                   $"Cached Pages: {CachedPages}\n" +
                   $"Cached Robots.txt: {CachedRobotsTxt}\n" +
                   $"Total Cache Size: {TotalCacheSize:N0} bytes";
        }
    }

    #endregion
}