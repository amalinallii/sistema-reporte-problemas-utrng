using Microsoft.AspNetCore.Components;
using MyApp.Services;

namespace MyApp.Components;

public partial class LogoutButton
{
  
    [Inject] private NavigationManager Nav { get; set; } = default!;

   
}
