using EduHub.Ch02.Domain;
using Xunit;

namespace EduHub.Ch02.Tests;

public class MemberTests
{
    [Fact]
    public void Create_WithInvalidEmail_Throws()
    {
        // Arrange
        var badEmail = "khong-co-at";

        // Act
        var act = () => Member.Create("Huỳnh Võ Minh Đoàn", badEmail, "0024419249");

        // Assert
        Assert.Throws<ArgumentException>(act);
    }

    [Fact]
    public void Deactivate_ChangesStatusAndActiveFlag()
    {
        // Arrange
        var member = Member.Create("Huỳnh Võ Minh Đoàn", "huynhvominhdoan01012001@gmail.com", "0024419249");
        Assert.True(member.IsActive());

        // Act
        member.Deactivate();

        // Assert
        Assert.Equal(MemberStatus.Inactive, member.Status);
        Assert.False(member.IsActive());
    }
}
