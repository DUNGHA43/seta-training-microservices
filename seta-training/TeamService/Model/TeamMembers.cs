namespace TeamService.Model
{
    public class TeamMembers
    {
        public int TeamId { get; set; }
        public int UserId { get; set; }
        public string RoleTeam { get; set; }
        public DateTime? JoinedAt { get; set; }
    }
}
