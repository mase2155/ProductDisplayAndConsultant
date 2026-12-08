using Group1_VHVL_K64.Areas.Admins.Models;
using Group1_VHVL_K64.Tests;
using Group1_VHVL_K64.Tests.Helpers;
using Xunit;

namespace Group1_VHVL_K64.Tests.Models;

public class AdminCustomerInquiryFormViewModelTests
{
    [Fact]
    public void WhenAllFieldsAreValid_ThenValidationPasses()
    {
        AdminCustomerInquiryFormViewModel model = new AdminCustomerInquiryFormViewModel
        {
            FullName = SampleTestData.ValidFullName,
            Email = SampleTestData.ValidEmail,
            Phone = SampleTestData.ValidPhone,
            Content = "Tôi cần tư vấn bộ bàn ghế phòng khách gỗ sồi."
        };

        bool isValid = ViewModelValidationHelper.IsValid(model);

        Assert.True(isValid);
    }

    [Fact]
    public void WhenContentIsTooShort_ThenValidationFails()
    {
        AdminCustomerInquiryFormViewModel model = new AdminCustomerInquiryFormViewModel
        {
            FullName = SampleTestData.ValidFullName,
            Email = SampleTestData.ValidEmail,
            Phone = SampleTestData.ValidPhone,
            Content = "ngắn"
        };

        bool isValid = ViewModelValidationHelper.IsValid(model);

        Assert.False(isValid);
    }

    [Fact]
    public void WhenEmailIsInvalid_ThenValidationFails()
    {
        AdminCustomerInquiryFormViewModel model = new AdminCustomerInquiryFormViewModel
        {
            FullName = SampleTestData.ValidFullName,
            Email = "khong-phai-email",
            Phone = SampleTestData.ValidPhone,
            Content = "Tôi cần tư vấn bộ bàn ghế phòng khách gỗ sồi."
        };

        bool isValid = ViewModelValidationHelper.IsValid(model);

        Assert.False(isValid);
    }
}
