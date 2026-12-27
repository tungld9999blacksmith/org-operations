using HRM.Onboarding.Common.Ai;
using HRM.Onboarding.Domain.Mail;

namespace HRM.UnitTests.Onboarding;

public class AiAndMailTests
{
    [Theory]
    [InlineData("```json\n[{\"title\":\"Order laptop\",\"dayOffset\":-3}]\n```", "[{\"title\":\"Order laptop\",\"dayOffset\":-3}]")]
    [InlineData("[]", null)]
    [InlineData("Sorry, I cannot do that.", null)]
    [InlineData("[{\"title\":\"Order laptop\"}]", null)]
    [InlineData("[{\"title\":\"Order laptop\",\"dayOffset\":1.5}]", null)]
    [InlineData("[{\"title\":", null)]
    [InlineData("] [", null)]
    public void A_split_must_be_a_list_of_tasks(string reply, string? expected) =>
        Assert.Equal(expected, AiFeatures.Clean(AiFeatures.Find("prepTaskSplit")!, reply));

    [Fact]
    public void An_empty_text_is_not_a_suggestion()
    {
        Assert.Null(AiFeatures.Clean(AiFeatures.Find("ticketDraft")!, "  \n"));
        Assert.Null(AiFeatures.Find("unknown"));
    }

    [Fact]
    public void The_welcome_mail_has_the_facts_of_day_one_and_the_missing_documents()
    {
        var (subject, body) = MailTemplates.Render(MailTemplates.Welcome, new MailFacts("Nguyễn Hoàng Nam", "Software Engineer",
            new DateOnly(2026, 12, 1), new TimeOnly(9, 0), "Floor 5", "Trần Thu Hà", "https://portal.example", ["Curriculum vitae"]));

        Assert.Contains("Nguyễn Hoàng Nam", subject);
        foreach (var fact in new[] { "01/12/2026", "09:00", "Floor 5", "Trần Thu Hà", "https://portal.example", "- Curriculum vitae" })
        {
            Assert.Contains(fact, body);
        }
    }
}
