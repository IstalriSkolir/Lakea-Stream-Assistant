
public class TopPoints
{
    public TopPointUser[] UsersByRank { get; set; }
}

public class TopPointUser
{
    public int user_id { get; set; }
    public string user_name { get; set; }
    public long points_spent { get; set; }
    public int rank { get; set; }
}
