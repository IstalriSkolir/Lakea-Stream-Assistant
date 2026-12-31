using Lakea_Stream_Assistant.Models.Events;
using Lakea_Stream_Assistant.Models.Events.EventLists;
using Lakea_Stream_Assistant.Singletons;
using Lakea_Stream_Assistant.Static;

namespace Lakea_Stream_Assistant.EventProcessing.Commands
{
    public class TopPointsCommand : CommandBase
    {
        public override EventItem Run(IncomingEvent eve)
        {
            string displayName = eve.Args["DisplayName"];
            Terminal.Output($"Lakea: Top Points Command -> {displayName}");
            Logs.Instance.NewLog(LogLevel.Info, $"Top Bits Command -> {displayName}");
            Dictionary<string, string> args = new Dictionary<string, string>();
            TopPointUser[] topScorers = Twitch.RedeemLists.TopPointScorers;
            string message = "Top Scorers! ";
            foreach (TopPointUser topScorer in topScorers)
                message += $"{topScorer.rank}. {topScorer.user_name} -> {topScorer.points_spent}, ";
            message = message.Substring(0, message.Length - 2);
            args.Add("Message", message);
            return new EventItem(eve.Source, EventType.Lakea_Command, EventTarget.Twitch, EventGoal.Twitch_Send_Chat_Message, "Top Points Command", "Lakea_Top_Points_Command", args: args);
        }
    }
}
