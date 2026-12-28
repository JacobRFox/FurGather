using System.ComponentModel.DataAnnotations;
using FurGather.Api.Dtos;

namespace FurGather.Api.Tests;

public class UpdateProfileValidationTests
{
    [Theory]
    [InlineData(0, false)]
    [InlineData(2, false)]
    [InlineData(3, true)]
    [InlineData(50, true)]
    [InlineData(51, false)]
    public void Display_name_must_be_3_to_50_characters(int length, bool expected)
    {
        var model = new UpdateProfile { DisplayName = new string('a', length) };

        var valid = Validator.TryValidateObject(model, new ValidationContext(model), null, validateAllProperties: true);

        Assert.Equal(expected, valid);
    }
}
