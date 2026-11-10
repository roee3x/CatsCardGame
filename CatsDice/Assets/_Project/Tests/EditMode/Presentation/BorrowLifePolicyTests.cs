using CatsDice.Core.Engine;
using CatsDice.Core.State;
using CatsDice.Meta.Profile;
using CatsDice.Meta.Runs;
using CatsDice.Meta.Store;
using CatsDice.Presentation.Run;
using CatsDice.Tests.EditMode.Support;
using NUnit.Framework;

namespace CatsDice.Tests.EditMode.Presentation
{
    [TestFixture]
    public sealed class BorrowLifePolicyTests
    {
        private static ActiveRun Run(RunOptions options) => new ActiveRun(new RunEngine(EngineTestKit.Setup(1, options)), RunTicket.Practice);

        [Test]
        public void Decide_RankedRun_IsNotAllowed()
        {
            Assert.That(new BorrowLifePolicy().Decide(Run(RunOptions.Ranked), MetaTestKit.Profile(), true), Is.EqualTo(BorrowOffer.NotAllowed));
        }

        [Test]
        public void Decide_AdReady_AsksToWatchTheAd()
        {
            Assert.That(new BorrowLifePolicy().Decide(Run(RunOptions.Default), MetaTestKit.Profile(), true), Is.EqualTo(BorrowOffer.WatchAd));
        }

        [Test]
        public void Decide_AdNotReady_SaysSo()
        {
            Assert.That(new BorrowLifePolicy().Decide(Run(RunOptions.Default), MetaTestKit.Profile(), false), Is.EqualTo(BorrowOffer.AdNotReady));
        }

        [Test]
        public void Decide_AdsRemoved_IsFreeEvenWithoutAnAd()
        {
            ProfileModel profile = MetaTestKit.Profile();
            profile.ApplyPurchase(ProductId.RemoveAds, "receipt-1", MetaTestKit.Day1);

            Assert.That(new BorrowLifePolicy().Decide(Run(RunOptions.Default), profile, false), Is.EqualTo(BorrowOffer.Free));
        }
    }
}
