// IEnrollable.cs
public interface IEnrollable
{
    void Enroll(student student);
    void Drop(student student);
    bool CanEnroll(student student);
    int GetAvailableSeats();
}