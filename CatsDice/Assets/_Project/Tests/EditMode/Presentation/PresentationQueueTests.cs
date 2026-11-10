using System;
using System.Collections.Generic;
using System.Threading;
using CatsDice.Presentation.Run;
using CatsDice.Services.Async;
using CatsDice.Tests.EditMode.Support;
using NUnit.Framework;

namespace CatsDice.Tests.EditMode.Presentation
{
    [TestFixture]
    public sealed class PresentationQueueTests
    {
        [Test]
        public void PlayAsync_ThreeSteps_RunsThemInOrder()
        {
            var queue = new PresentationQueue();
            var order = new List<int>();
            PresentationStep[] steps = { Step(() => order.Add(1)), Step(() => order.Add(2)), Step(() => order.Add(3)) };

            ServicesTestKit.Sync(queue.PlayAsync(steps, CancellationToken.None));

            Assert.That(order, Is.EqualTo(new[] { 1, 2, 3 }));
            Assert.That(queue.IsPlaying, Is.False);
        }

        [Test]
        public void Skip_DuringABatch_CancelsTheRemainingSteps()
        {
            var queue = new PresentationQueue();
            bool secondSawCancel = false;
            bool wasPlaying = false;
            PresentationStep[] steps =
            {
                token =>
                {
                    wasPlaying = queue.IsPlaying;
                    queue.Skip();
                    return Awaitables.Completed();
                },
                token =>
                {
                    secondSawCancel = token.IsCancellationRequested;
                    token.ThrowIfCancellationRequested();
                    return Awaitables.Completed();
                },
            };

            ServicesTestKit.Sync(queue.PlayAsync(steps, CancellationToken.None));

            Assert.That(wasPlaying, Is.True);
            Assert.That(secondSawCancel, Is.True);
            Assert.That(queue.IsPlaying, Is.False);
        }

        [Test]
        public void PlayAsync_OuterTokenCancelled_Throws()
        {
            var queue = new PresentationQueue();
            using var source = new CancellationTokenSource();
            source.Cancel();
            PresentationStep[] steps =
            {
                token =>
                {
                    token.ThrowIfCancellationRequested();
                    return Awaitables.Completed();
                },
            };

            Assert.Throws<OperationCanceledException>(() => ServicesTestKit.Sync(queue.PlayAsync(steps, source.Token)));
            Assert.That(queue.IsPlaying, Is.False);
        }

        [Test]
        public void PlayAsync_WhileAlreadyPlaying_Throws()
        {
            var queue = new PresentationQueue();
            Exception? inner = null;
            PresentationStep[] steps =
            {
                token =>
                {
                    inner = Assert.Throws<InvalidOperationException>(() => ServicesTestKit.Sync(queue.PlayAsync(Array.Empty<PresentationStep>(), CancellationToken.None)));
                    return Awaitables.Completed();
                },
            };

            ServicesTestKit.Sync(queue.PlayAsync(steps, CancellationToken.None));

            Assert.That(inner, Is.Not.Null);
            Assert.That(queue.IsPlaying, Is.False);
        }

        [Test]
        public void PlayAsync_StepFaults_PropagatesAndStopsPlaying()
        {
            var queue = new PresentationQueue();
            PresentationStep[] steps = { token => throw new InvalidOperationException("boom") };

            Assert.Throws<InvalidOperationException>(() => ServicesTestKit.Sync(queue.PlayAsync(steps, CancellationToken.None)));
            Assert.That(queue.IsPlaying, Is.False);
        }

        [Test]
        public void Skip_WhenIdle_DoesNothing()
        {
            var queue = new PresentationQueue();

            queue.Skip();

            Assert.That(queue.IsPlaying, Is.False);
        }

        private static PresentationStep Step(Action action) => token =>
        {
            action();
            return Awaitables.Completed();
        };
    }
}
