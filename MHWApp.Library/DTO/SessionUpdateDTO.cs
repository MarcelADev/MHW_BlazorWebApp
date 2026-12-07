using MHWApp.Library.Model;

namespace MHWApp.Library.DTO
{
    public class SessionUpdateDTO
    {
        public required Session UpdatedSession { get; set; }
        public List<Participator> RemoveParticipators { get; set; } = [];
        public List<Participator> AddParticipators { get; set; } = [];
    }
}
