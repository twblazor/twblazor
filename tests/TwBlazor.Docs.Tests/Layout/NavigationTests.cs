using Bunit;
using TwBlazor.Docs.Layout;

namespace TwBlazor.Docs.Tests.Layout;

public class NavigationTests : DocsTestBase
{
    [Fact]
    public void Sidebar_ListsThemeAsATopLevelLink_BetweenGetStartedAndTheComponents()
    {
        // Arrange & Act
        var cut = TestContext.Render<Navigation>();

        // Assert
        var hrefs = cut.FindAll("a").Select(a => a.GetAttribute("href")).ToList();
        var getStarted = hrefs.IndexOf("/get-started");
        var theme = hrefs.IndexOf("/theme");
        var firstComponent = hrefs.IndexOf("/breadcrumb");

        Assert.True(getStarted >= 0 && theme > getStarted);
        Assert.True(firstComponent < 0 || theme < firstComponent);
    }

    [Fact]
    public void Sidebar_GroupsTheIntroductionPagesUnderAnExpandedGetStartedDropdown()
    {
        // Arrange & Act
        var cut = TestContext.Render<Navigation>();

        // Assert
        var toggle = cut.FindAll("nav[aria-label='sidebar navigation'] button[aria-expanded]").First(b => b.TextContent.Trim() == "Get Started");
        Assert.Equal("true", toggle.GetAttribute("aria-expanded"));

        var panel = cut.Find("#" + toggle.GetAttribute("aria-controls"));
        Assert.Equal(
            ["/get-started", "/tailwind-blazor", "/why-twblazor"],
            panel.QuerySelectorAll("a").Select(a => a.GetAttribute("href")));
    }

    [Fact]
    public void Sidebar_LinksToTheTailwindAndWhyTwBlazorGuides_BeforeTheComponents()
    {
        // Arrange & Act
        var cut = TestContext.Render<Navigation>();

        // Assert
        var hrefs = cut.FindAll("a").Select(a => a.GetAttribute("href")).ToList();
        var firstComponent = hrefs.IndexOf("/breadcrumb");
        Assert.True(hrefs.IndexOf("/tailwind-blazor") >= 0);
        Assert.True(hrefs.IndexOf("/why-twblazor") >= 0);
        Assert.True(firstComponent < 0 || hrefs.IndexOf("/why-twblazor") < firstComponent);
    }

    [Fact]
    public void Sidebar_GroupsThemeAndClassMerge_UnderConfiguration()
    {
        // Arrange & Act
        var cut = TestContext.Render<Navigation>();

        // Assert
        var toggle = cut.Find("#configuration");
        Assert.Contains("Configuration", toggle.TextContent);

        var hrefs = cut.FindAll("a").Select(a => a.GetAttribute("href")).ToList();
        Assert.Contains("/theme", hrefs);
        Assert.Contains("/class-merge", hrefs);
        Assert.True(hrefs.IndexOf("/theme") < hrefs.IndexOf("/class-merge"));
    }

    [Fact]
    public void Sidebar_ListsLocalization_UnderConfiguration_AfterClassMerge()
    {
        // Arrange & Act
        var cut = TestContext.Render<Navigation>();

        // Assert
        var hrefs = cut.FindAll("a").Select(a => a.GetAttribute("href")).ToList();
        Assert.Contains("/localization", hrefs);
        Assert.True(hrefs.IndexOf("/class-merge") < hrefs.IndexOf("/localization"));
    }

    [Fact]
    public void Sidebar_GroupsConfiguringLocalizationAndTheRtlProvider_UnderLocalization()
    {
        // Arrange & Act
        var cut = TestContext.Render<Navigation>();

        // Assert
        var toggle = cut.Find("#localization");
        Assert.Contains("Localization", toggle.TextContent);
        Assert.Null(toggle.GetAttribute("href"));

        // Only the sidebar: the footer links to the same pages.
        var links = cut.FindAll("nav[aria-label='sidebar navigation'] a").ToList();
        var configuring = links.Single(a => a.GetAttribute("href") == "/localization");
        var provider = links.Single(a => a.GetAttribute("href") == "/direction-provider");
        Assert.Contains("Configuring localization", configuring.TextContent);
        Assert.Contains("RTL Provider", provider.TextContent);
        Assert.True(links.IndexOf(configuring) < links.IndexOf(provider));
    }

    [Fact]
    public void Sidebar_ListsAiAgentsAndSkills_AsTheLastTopLevelLink_WithARobotIcon()
    {
        // Arrange & Act
        var cut = TestContext.Render<Navigation>();

        // Assert
        var sidebarLinks = cut.FindAll("nav[aria-label='sidebar navigation'] a");
        var aiAgents = sidebarLinks[^1];
        Assert.Equal("/ai-agents", aiAgents.GetAttribute("href"));
        Assert.Contains("AI Agents & Skills", aiAgents.TextContent);
        Assert.NotNull(aiAgents.QuerySelector("i.bi-robot"));
        Assert.True(sidebarLinks.ToList().FindIndex(a => a.GetAttribute("href") == "https://twblazor.github.io/twblazor/") < sidebarLinks.Count - 1);
    }

    [Fact]
    public void Sidebar_HasNoSeparateThemeBuilderEntry()
    {
        // Arrange & Act
        var cut = TestContext.Render<Navigation>();

        // Assert
        Assert.DoesNotContain(cut.FindAll("a"), a => a.GetAttribute("href") == "/theme-builder");
        Assert.DoesNotContain("Theme customisation", cut.Markup);
    }

    [Fact]
    public void Sidebar_ShowsNoNewBadge_OnASectionThatIsNotNew_OrItsComponents()
    {
        // Arrange & Act
        var cut = TestContext.Render<Navigation>();

        // Assert
        var toggle = cut.Find("nav[aria-label='sidebar navigation'] button#chat");
        Assert.Empty(toggle.QuerySelectorAll("[aria-label='New']"));

        var panel = cut.Find("#" + toggle.GetAttribute("aria-controls"));
        Assert.NotEmpty(panel.QuerySelectorAll("a"));
        Assert.Empty(panel.QuerySelectorAll("[aria-label='New']"));
    }

    [Fact]
    public void Sidebar_ShowsANewBadge_OnANewComponentOutsideANewSection()
    {
        // Arrange & Act
        var cut = TestContext.Render<Navigation>();

        // Assert
        Assert.Single(cut.FindAll("a[href='/otp'] [aria-label='New']"));
        Assert.Empty(cut.FindAll("a[href='/numeric'] [aria-label='New']"));
        Assert.Empty(cut.FindAll("a[href='/card'] [aria-label='New']"));
    }
}
