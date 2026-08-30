using System.Diagnostics;
using System.Threading.Tasks;

namespace AsyncAwaitLab
{
    public partial class AsyncAwaitForm : Form
    {
        CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();
        public AsyncAwaitForm()
        {
            InitializeComponent();
        }

        private void ReportWebsiteInfo(List<WebsiteDataModel> websiteData)
        {
            textBoxResult.Text = "";
            foreach(WebsiteDataModel website in websiteData)
            {
                textBoxResult.Text += $"{website.WebsiteUrl} downloaded: {website.WebsiteData.Length} characters long. {Environment.NewLine}";
            }
        }

        private void buttonSync_Click(object sender, EventArgs e)
        {
            progressBarDemo.Value = 0;
            progressBarDemo.Enabled = false;

            var watch = System.Diagnostics.Stopwatch.StartNew();

            List<WebsiteDataModel> results = DemoMethods.RunDownloadSync();
            ReportWebsiteInfo(results);

            watch.Stop();
            var elapsedMs = watch.ElapsedMilliseconds;

            textBoxResult.Text += $"Total execution time: {elapsedMs}";
        }
        private async void buttonAsync_Click(object sender, EventArgs e)
        {
            buttonCancel.Enabled = true;
            progressBarDemo.Enabled = true;

            IProgress<ProgressReportModel> progress = new SynchronousProgress<ProgressReportModel>(ReportProgress);

            var watch = System.Diagnostics.Stopwatch.StartNew();

            try
            {
                await DemoMethods.RunDownloadAsync(progress, cancellationTokenSource.Token);
            }
            catch(OperationCanceledException)
            {
                textBoxResult.Text += $"The async download was cancelled. {Environment.NewLine}";
            }

            watch.Stop();
            var elapsedMs = watch.ElapsedMilliseconds;

            textBoxResult.Text += $"Total execution time: {elapsedMs}";
        }
        private async void buttonParallelAsync_Click(object sender, EventArgs e)
        {
            progressBarDemo.Value = 0;
            progressBarDemo.Enabled = false;
            var watch = System.Diagnostics.Stopwatch.StartNew();

            List<WebsiteDataModel> results = await DemoMethods.RunDownloadParallelAsync();
            ReportWebsiteInfo(results);

            watch.Stop();
            var elapsedMs = watch.ElapsedMilliseconds;

            textBoxResult.Text += $"Total execution time: {elapsedMs}";
        }
        private async void buttonParallelAsyncV2_Click(object sender, EventArgs e)
        {
            progressBarDemo.Value = 0;
            progressBarDemo.Enabled = true;
            Progress<ProgressReportModel> progress = new Progress<ProgressReportModel>();
            progress.ProgressChanged += ReportProgress;

            var watch = System.Diagnostics.Stopwatch.StartNew();

            await DemoMethods.RunDownloadParallelAsyncV2(progress);

            watch.Stop();
            var elapsedMs = watch.ElapsedMilliseconds;

            textBoxResult.Text += $"Total execution time: {elapsedMs}";
        }
        private void ReportProgress(object? sender, ProgressReportModel e)
        {
            progressBarDemo.Value = e.PercentageComplete;
            ReportWebsiteInfo(e.SitesDownloaded);
        }
        private void buttonCancel_Click(object sender, EventArgs e)
        {
            cancellationTokenSource.Cancel();
            buttonAsync.Enabled = false;
            buttonCancel.Enabled = false;
        }
    }
}
