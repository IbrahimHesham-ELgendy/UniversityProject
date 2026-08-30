namespace University.Application.DTOs.Classroom
{
    public class ClassroomDto
    {
        public int Id { get; set; }
        public string Building { get; set; } = string.Empty;
        public int Floor { get; set; }
        public string RoomNumber { get; set; } = string.Empty;
        public int Capacity { get; set; }
        public string FullRoomName { get; set; } = string.Empty;
    }
}
