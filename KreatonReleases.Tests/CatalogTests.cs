using KreatonReleases;

namespace KreatonReleases.Tests;

public class CatalogTests
{
    const string Page = """
        <header><p class="kicker">Kreaton · Windows applications</p><h1>Windows Applications</h1><p class="lead">Free apps.</p></header>
        <article class="card c3">
          <img class="icon" src="images/clipboardcollector.png" alt="">
          <h2><a class="main-link" href="https://github.com/kreaton/ClipboardCollector">ClipboardCollector</a></h2>
          <span class="orig">Copy into one document</span>
          <p>Gather everything you copy into one document.</p>
          <ul class="tags"><li>Clipboard</li><li>Markdown</li></ul>
          <a href="https://youtu.be/abc">Video</a>
        </article>
        """;

    [Fact]
    public void Parse_reads_the_header_and_cards()
    {
        var (header, cards) = CatalogService.Parse(Page);

        Assert.Equal("Windows Applications", header?.Title);
        var card = Assert.Single(cards);
        Assert.Equal("ClipboardCollector", card.Entry.Repo);
        Assert.Equal("Copy into one document", card.Entry.Tagline);
        Assert.Equal(["Clipboard", "Markdown"], card.Entry.Tags);
        Assert.Equal("images/clipboardcollector.png", card.Icon);
    }

    [Fact]
    public void A_program_without_a_card_has_its_icon_beside_the_page() =>
        Assert.Equal("https://kreaton.github.io/WindowsApps/images/mp3tagfromapi.png",
            CatalogService.PlainIcon(new Uri("https://kreaton.github.io/WindowsApps/"), "Mp3TagFromApi").AbsoluteUri);
}
