using EduHub.Ch02.Domain;
using Xunit;

namespace EduHub.Ch02.Tests;

public class ClubTests
{
    [Fact]
    public void Create_WithEmptyName_Throws()
    {
        // Arrange
        var emptyName = "   ";

        // Act
        var act = () => Club.Create(emptyName, "CLB thử nghiệm");

        // Assert
        Assert.Throws<ArgumentException>(act);
    }

    [Fact]
    public void AddMember_SameMemberTwice_Throws()
    {
        // Arrange
        var club = Club.Create("Tech Club", "CNTT");
        var member = Member.Create("Huỳnh Võ Minh Đoàn", "huynhvominhdoan01012001@gmail.com", "0024419249");
        club.AddMember(member);

        // Act
        var act = () => club.AddMember(member);

        // Assert
        Assert.Throws<InvalidOperationException>(act);
        Assert.Single(club.Members);
    }

    [Fact]
    public void AddMember_WithValidMember_AddsOnce()
    {
        // Arrange
        var club = Club.Create("Tech Club", "CNTT");
        var member = Member.Create("Huỳnh Võ Minh Đoàn", "huynhvominhdoan01012001@gmail.com", "0024419249");

        // Act
        club.AddMember(member);

        // Assert
        Assert.Equal(1, club.MemberCount());
        Assert.Equal(member.Id, club.Members[0].Id);
    }
}
