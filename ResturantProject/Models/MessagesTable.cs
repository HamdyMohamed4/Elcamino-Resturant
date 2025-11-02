namespace ResturantProject.Models
{
    public class MessagesTable
    {
        
      public int Id { get; set; }
      public string UserName { get; set; }
      public string Email { get; set; }
      public string? Message { get; set; }
      public string? ProfileImg { get; set; }
      public DateTime? CreatedAt { get; set; } = DateTime.Now;
  
    }
}
