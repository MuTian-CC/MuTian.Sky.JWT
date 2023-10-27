namespace MuTian.Sky.JWT.Models
{
    public class ModelClaimValue<TKey>
    {

        public ModelClaimValue(TKey userId)
        {
            UserId = userId;
        }
        public TKey UserId { get; set; }
    }
}
