using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

internal class User
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    [Required] public string Login { get; set; }
    [Required] public string Email { get; set; }
    [Required] public string Pass { get; set; }

    public User() { }
    public User(string login, string email, string pass)
    {
        Login = login;
        Email = email;
        Pass = pass;
    }
}