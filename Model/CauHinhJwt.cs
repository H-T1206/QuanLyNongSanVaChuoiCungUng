namespace Model
{
    public class CauHinhJwt
    {
        public string Issuer { get; set; } = "";
        public string Audience { get; set; } = "";
        public string Key { get; set; } = "";
        public int AccessTokenPhut { get; set; } = 15;
        public int RefreshTokenNgay { get; set; } = 7;
    }
}