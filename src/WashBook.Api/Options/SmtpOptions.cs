namespace WashBook.Api.Options;

    public class SmtpOptions
        {
            public string Host { get; set; } = "";
            public int Port { get; set; } = 587;
            public string User { get; set; } = "";
            public string Password { get; set; } = "";
            public string Sender { get; set; } = "";
            public string SenderName { get; set; } = "";
        }