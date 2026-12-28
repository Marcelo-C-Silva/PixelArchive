using PixelArchive.Application.DTOs;
using PixelArchive.Application.Services;

namespace PixelArchive.Tests;

public class TimelineTests
{
    [Fact]
    public void Milestones_are_in_chronological_order()
    {
        var years = Timeline.Milestones.Select(m => m.Year).ToList();
        Assert.Equal(years.Order(), years);
    }

    [Fact]
    public void Each_milestone_links_to_what_its_kind_promises()
    {
        Assert.All(Timeline.Milestones, m =>
        {
            Assert.Equal(m.Kind == MilestoneKind.Game, m.GameId is not null);
            Assert.Equal(m.Kind == MilestoneKind.Console, m.Generation is not null);
        });
    }
}
