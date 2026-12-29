using System.Collections.Generic;
using System.Linq;
using FizzWare.NBuilder;
using Moq;
using NUnit.Framework;
using NzbDrone.Core.Download;
using NzbDrone.Core.History;
using NzbDrone.Core.Messaging.Events;
using NzbDrone.Core.Test.Framework;

namespace NzbDrone.Core.Test.Download.FailedDownloadServiceTests
{
    [TestFixture]
    public class MarkAsFailedFixture : CoreTest<FailedDownloadService>
    {
        private List<EpisodeHistory> _grabHistory;

        private void GivenGrabHistory(string downloadId)
        {
            _grabHistory = Builder<EpisodeHistory>.CreateListOfSize(2)
                                                  .All()
                                                  .With(h => h.EventType = EpisodeHistoryEventType.Grabbed)
                                                  .With(h => h.DownloadId = downloadId)
                                                  .BuildList();

            Mocker.GetMock<IHistoryService>()
                  .Setup(s => s.Get(_grabHistory.First().Id))
                  .Returns(_grabHistory.First());

            Mocker.GetMock<IHistoryService>()
                  .Setup(s => s.Find(downloadId, EpisodeHistoryEventType.Grabbed))
                  .Returns(_grabHistory);
        }

        [TestCase("download-id")]
        [TestCase(null)]
        public void should_skip_redownload_if_requested(string downloadId)
        {
            GivenGrabHistory(downloadId);

            Subject.MarkAsFailed(_grabHistory.First().Id, true);

            AssertDownloadFailed(true);
        }

        [TestCase("download-id")]
        [TestCase(null)]
        public void should_not_skip_redownload_by_default(string downloadId)
        {
            GivenGrabHistory(downloadId);

            Subject.MarkAsFailed(_grabHistory.First().Id);

            AssertDownloadFailed(false);
        }

        private void AssertDownloadFailed(bool skipRedownload)
        {
            Mocker.GetMock<IEventAggregator>()
                  .Verify(v => v.PublishEvent(It.Is<DownloadFailedEvent>(e => e.SkipRedownload == skipRedownload)), Times.Once());
        }
    }
}
