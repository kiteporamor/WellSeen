namespace Domain.Models;

public class SessionDetailed
{
    public SessionDetailed(Session session, Movie movie, Hall hall, Cinema cinema)
    {
        Session = session;
        Movie = movie;
        Hall = hall;
        Cinema = cinema;
    }
    public Session Session { get; set; }
    public Movie Movie { get; set; }
    public Hall Hall { get; set; }
    public Cinema Cinema { get; set; }
}