using LiteNetLib;

namespace NetworkPractice
{
    public class PlayerRosterEntry
    {
        public LiteNetLib.NetPeer? Peer { get; set; }
        public string name = "anon"; //todo, name generation
        public int? playerId;
        public string EntityId;

        public PlayerRosterEntry(LiteNetLib.NetPeer? peer, string entityId)
        {
            Peer = peer;
            EntityId = entityId;
        }
    }
}