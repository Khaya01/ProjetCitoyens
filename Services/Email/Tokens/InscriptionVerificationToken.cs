public class InscriptionVerificationToken
{
    public int InscriptionId { get; set; }

    public string Email { get; set; } = string.Empty;

    public DateTime Expiration { get; set; }
}