using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GestionStages.Controllers;

[ApiController]
[Route("api/offres-test")]
public class OffresAccessTestController : ControllerBase
{
    // Anyone can access this route, even without a JWT.
    [HttpGet("publiees")]
    [AllowAnonymous]
    public IActionResult GetPublishedOffers()
    {
        return Ok(new[]
        {
            new
            {
                Id = 1,
                Titre = "Stage développeur .NET",
                Statut = "Publiée"
            }
        });
    }

    // Only RH and Admin can see all offers.
    [HttpGet("toutes")]
    [Authorize(Roles = "RH,Admin")]
    public IActionResult GetAllOffers()
    {
        return Ok(new[]
        {
            new
            {
                Id = 1,
                Titre = "Stage développeur .NET",
                Statut = "Publiée"
            },
            new
            {
                Id = 2,
                Titre = "Stage développeur Vue.js",
                Statut = "Brouillon"
            }
        });
    }
}