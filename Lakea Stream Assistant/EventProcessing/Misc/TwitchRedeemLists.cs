using Lakea_Stream_Assistant.Models.Misc;
using Newtonsoft.Json.Linq;

namespace Lakea_Stream_Assistant.EventProcessing.Misc
{
    public class TwitchRedeemLists
    {
        private JSONIO json;
        private string listDirectory;
        private Dictionary<string, TwitchRedeem> redeems;
        private TopPointUser[] topPointSpenders;

        public TopPointUser[] TopPointScorers { get {  return topPointSpenders; } }

        public TwitchRedeemLists(string resourcePath)
        {
            json = new JSONIO();
            listDirectory = $"{resourcePath}\\TwitchUsers\\Lists\\";
            redeems = loadRedeemListFiles(listDirectory);
            topPointSpenders = loadTopPointsFile(listDirectory);
        }

        private Dictionary<string, TwitchRedeem> loadRedeemListFiles(string listDirectory)
        {
            Dictionary<string, TwitchRedeem> redeems = new Dictionary<string, TwitchRedeem>();
            string[] listFiles = Directory.GetFiles(listDirectory, "*.json");
            foreach (string listFile in listFiles)
            {
                if (!Path.GetFileName(listFile).Equals("top_point_spenders.json"))
                {
                    TwitchRedeem redeem = json.ReadJSONFile<TwitchRedeem>(listFile);
                    if (redeem.rankings.Length > 10)
                    {
                        Ranking[] newRanking = new Ranking[10];
                        for (int index = 0; index < 10;  index++)
                            newRanking[index] = redeem.rankings[index];
                        redeem.rankings = newRanking;
                    }
                    redeems.Add(redeem.id, redeem);
                }
            }
            return redeems;
        }

        private TopPointUser[] loadTopPointsFile(string listDirectory)
        {
            JArray array = JArray.Parse(File.ReadAllText($"{listDirectory}top_point_spenders.json"));
            int length = array.Count < 10 ? array.Count : 10;
            TopPointUser[] users = new TopPointUser[length];
            for (int index = 0; index < length; index++)
            {
                JObject obj = (JObject)array[index];
                users[index] = new TopPointUser();
                users[index].user_id = Convert.ToInt32(obj.GetValue("user_id").ToString());
                users[index].user_name = obj.GetValue("user_name").ToString();
                users[index].points_spent = long.Parse(obj.GetValue("points_spent").ToString());
                users[index].rank = Convert.ToInt32(obj.GetValue("rank").ToString());
            }
            return users;
        }

        public void RedeemUsed(TwitchUser user, Dictionary<string, string> data)
        {
            string redeemID = data["RedeemID"];
            string redeemName = data["RedeemTitle"];
            if (redeems.ContainsKey(redeemID))
                addRedeemToExistingList(user, redeemID, redeemName);
            else
                createRedeemList(user, redeemID, redeemName);
            updateTopScores(user);
        }

        private void addRedeemToExistingList(TwitchUser user, string redeemID, string redeemName)
        {
            Redeem userRedeem = getRedeemFromUserObject(user, redeemID);
            if (userRedeem == null)
                return;
            TwitchRedeem listRedeem = redeems[redeemID];
            if (userRedeem.RedemptionCount <= listRedeem.rankings[listRedeem.rankings.Length - 1].redemption_count)
                return;

            List<Ranking> rankings = listRedeem.rankings.ToList();
            bool added = false;
            foreach (Ranking ranking in rankings)
            {
                if (ranking.user_id == user.TwitchID)
                {
                    ranking.redemption_count++;
                    added = true;
                }
            }
            if (!added)
            {
                Ranking newRanking = new Ranking();
                newRanking.user_id = user.TwitchID;
                newRanking.user_name = user.TwitchUsername;
                newRanking.redemption_count = 1;
                newRanking.rank = int.MaxValue;
                rankings.Add(newRanking);
            }
            rankings = rankings.OrderByDescending(x => x.redemption_count).ToList();
            for (int index = 0; index < listRedeem.rankings.Length; index++)
            {
                listRedeem.rankings[index] = rankings[index];
                listRedeem.rankings[index].rank = index + 1;
            }
            json.WriteJSONFile($"{listDirectory}{listRedeem.id}.json", listRedeem);
        }

        private void createRedeemList(TwitchUser user, string redeemID, string redeemName)
        {
            Redeem userRedeem = getRedeemFromUserObject(user, redeemID);
            if (userRedeem == null)
                return;
            
            TwitchRedeem listRedeem = new TwitchRedeem();
            listRedeem.id = redeemID;
            listRedeem.name = redeemName;
            listRedeem.rankings = new Ranking[1];
            Ranking rank = new Ranking();
            rank.user_id = user.TwitchID;
            rank.user_name = user.TwitchUsername;
            rank.redemption_count = 1;
            rank.rank = 1;
            listRedeem.rankings[0] = rank;
            redeems.Add(listRedeem.id, listRedeem);
            json.WriteJSONFile($"{listDirectory}{listRedeem.id}.json", listRedeem);
        }

        private Redeem getRedeemFromUserObject(TwitchUser user, string redeemID)
        {
            foreach(Redeem redeem in user.ChannelPoints.Redeems)
                if (redeem.RedeemID == redeemID)
                    return redeem;
            return null;
        }

        private void updateTopScores(TwitchUser user)
        {
            if (user.ChannelPoints.TotalSpent < topPointSpenders[topPointSpenders.Length - 1].points_spent)
                return;
            List<TopPointUser> topScorers = topPointSpenders.ToList();
            bool added = false;
            foreach(TopPointUser scorer in topScorers)
            {
                if (scorer.user_id == user.TwitchID)
                {
                    scorer.points_spent = user.ChannelPoints.TotalSpent;
                    added = true;
                }
            }
            if (!added)
            {
                TopPointUser scorer = new TopPointUser();
                scorer.user_id = user.TwitchID;
                scorer.user_name = user.TwitchUsername;
                scorer.points_spent = user.ChannelPoints.TotalSpent;
                scorer.rank = int.MaxValue;
                topScorers.Add(scorer);
            }
            topScorers = topScorers.OrderByDescending(x => x.points_spent).ToList();
            for(int index = 0; index < topPointSpenders.Length; index++)
            {
                topPointSpenders[index] = topScorers[index];
                topPointSpenders[index].rank = index + 1;
            }
            json.WriteJSONFile($"{listDirectory}top_point_spenders.json", topPointSpenders);
        }
    }
}
