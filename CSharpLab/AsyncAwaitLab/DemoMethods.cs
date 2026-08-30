using System.Diagnostics;

namespace AsyncAwaitLab
{
    public class DemoMethods
    {
        private static List<string> PrepData()
        {
            List<string> websiteList = new List<string>();

            websiteList.Add("https://dictionary.cambridge.org");
            websiteList.Add("https://www.google.com");
            websiteList.Add("https://www.geeksforgeeks.org/");
            websiteList.Add("https://www.msn.com/");
            websiteList.Add("https://www.codeproject.com");

            return websiteList;
        }
        private static WebsiteDataModel DownloadWebsite(string websiteUrl)
        {
            WebsiteDataModel websiteData = new WebsiteDataModel();
            HttpClient client = new HttpClient();

            websiteData.WebsiteUrl = websiteUrl;
            //to work like a synchronous method
            websiteData.WebsiteData = client.GetStringAsync(websiteUrl).GetAwaiter().GetResult();

            return websiteData;
        }
        private static async Task<WebsiteDataModel> DownloadWebsiteAsync(string websiteUrl)
        {
            WebsiteDataModel websiteData = new WebsiteDataModel();
            HttpClient client = new HttpClient();

            websiteData.WebsiteUrl = websiteUrl;
            websiteData.WebsiteData = await client.GetStringAsync(websiteUrl);

            return websiteData;
        }
        public static List<WebsiteDataModel> RunDownloadSync()
        {
            List<string> websites = PrepData();
            List<WebsiteDataModel> websiteDataList = new List<WebsiteDataModel>();

            foreach(string site in websites)
            {
                websiteDataList.Add(DownloadWebsite(site));
            }

            return websiteDataList;
        }
        public static async Task RunDownloadAsync(IProgress<ProgressReportModel> progress, CancellationToken cancellationToken)
        {
            List<string> websites = PrepData();
            List<WebsiteDataModel> websiteDataList = new List<WebsiteDataModel>();
            ProgressReportModel report = new ProgressReportModel();

            foreach(string site in websites)
            {
                //Task.Run is used when we have a method we can't touch but we need to run it asynchnorously
                //Task.Run wraps around a call to make it asyn when it's not async
                WebsiteDataModel result = await Task.Run(() => DownloadWebsite(site));
                websiteDataList.Add(result);

                cancellationToken.ThrowIfCancellationRequested();

                report.SitesDownloaded = websiteDataList;
                report.PercentageComplete = (websiteDataList.Count * 100) / websites.Count;
                progress.Report(report);
            }
        }
        public static async Task<List<WebsiteDataModel>> RunDownloadParallelAsync()
        {
            List<string> websites = PrepData();
            List<Task<WebsiteDataModel>> tasks = new List<Task<WebsiteDataModel>>();

            foreach(string site in websites)
            {
                //Now we make a list of the tasks we want to be done
                //and will run them parallel by using Task.WhenAll
                tasks.Add(DownloadWebsiteAsync(site));
            }

            //Wait until all of the tasks are done
            WebsiteDataModel[] results = await Task.WhenAll(tasks);

            //We can't use progress in this method, because we don't know when each task will be done
            //We will be informed just when all of them are done

            return results.ToList();
        }
        public static async Task RunDownloadParallelAsyncV2(IProgress<ProgressReportModel> progress)
        {
            List<string> websites = PrepData();
            List<WebsiteDataModel> websiteList = new List<WebsiteDataModel>();
            ProgressReportModel report = new ProgressReportModel();

            //We use this so we can report progress for each website that is downloaded
            await Task.Run(() => 
            {
                //A regular foreach executes iterations sequentially on the current thread,
                //whereas Parallel.ForEach executes iterations concurrently, potentially using multiple threads
                Parallel.ForEach<string>(websites, (site) => { 
                    WebsiteDataModel result = DownloadWebsite(site);
                    websiteList.Add(result);

                    report.SitesDownloaded = websiteList;
                    report.PercentageComplete = (websiteList.Count * 100) / websites.Count;                    
                    progress.Report(report);
                });
            });
        }
    }
}
