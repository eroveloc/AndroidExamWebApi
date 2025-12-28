namespace ExamWebApi.Application.Dtos;

public class UserDto : ResponseDto
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }
}
