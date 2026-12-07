using MHWApp.Library.Model;

namespace MHWApp.Library.DTO
{
    public class SessionCreateDTO
    {
        public required Session NewSession { get; set; }
        public List<Participator> Participators { get; set; } = [];
    }
}
