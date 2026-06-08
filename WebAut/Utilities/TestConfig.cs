namespace PlaywrightCSharp.Utilities;

public static class TestConfig
{
    public const string BaseUrl = "https://demoqa.com";
    public const int DefaultTimeout = 5000;
    public const int SlowMoDelay = 100;

    public static class TestData
    {
        public const string TestFirstName = "John";
        public const string TestLastName = "Doe";
        public const string TestEmail = "john.doe@example.com";
        public const string TestMobileNumber = "9876543210";
        public const string TestAddress = "123 Test Street, Test City";
        public const string TestGender = "Male";
    }
}
