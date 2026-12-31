
public class TwitchRedeem
{
    public string id { get; set; }
    public string name { get; set; }
    public Ranking[] rankings { get; set; }
}

public class Ranking
{
    public int user_id { get; set; }
    public string user_name { get; set; }
    public int redemption_count { get; set; }
    public int rank { get; set; }
}
