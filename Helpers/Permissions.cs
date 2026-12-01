using System.Linq;
using E3_Barroc_Intens.Models.Enums;

namespace E3_Barroc_Intens.Helpers
{
    //Uitleg: 
    // Controleert wat de ingelogde gebruiker mag, op basis van zijn rol.
    //
    //
    // Deze helper gebruik je in een pagina om te bepalen of iemand mag BEWERKEN.
    //
    // Hoofden hebben de rol van hun eigen afdeling (met IsHead = true).
    // Het Hoofd Sales heeft dus Role.Sales en mag daardoor vanzelf de Sales-gegevens bewerken,
    // maar niet die van andere afdelingen.
    //
    // Gebruik in een pagina, bijvoorbeeld in OnNavigatedTo:
    //     bool canEdit = Permissions.HasRole(Role.Sales);
    //     saveButton.Visibility = canEdit ? Visibility.Visible : Visibility.Collapsed;
    //
    // Mogen meerdere rollen iets? Zet ze achter elkaar:
    //     Permissions.HasRole(Role.Sales, Role.Finance)
    public static class Permissions
    {
        // Geeft true als de ingelogde gebruiker één van de meegegeven rollen heeft.
        // Is er niemand ingelogd, dan altijd false.
        public static bool HasRole(params Role[] roles)
        {
            var user = Session.CurrentUser;
            return user != null && roles.Contains(user.Role);
        }
    }
}