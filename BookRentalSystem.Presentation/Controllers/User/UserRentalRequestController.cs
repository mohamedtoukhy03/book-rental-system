using BookRentalSystem.Business.DTOs;
using BookRentalSystem.Business.Services;
using BookRentalSystem.Presentation.Authorization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Security.Claims;

namespace BookRentalSystem.Presentation.Controllers.User
{
    [ApiController]
    [Route("api/user/rental-requests")]
    [Authorize(Policy = Policies.UserOnly)]
    public class UserRentalRequestController(IRentalRequestService rentalRequestService) : ControllerBase
    {
        [HttpPost]
        // Create a rental request for the logged in user
        public async Task<ActionResult<RentalRequestResponseDto>> RequestRental([FromBody] CreateRentalRequestDto createRentalRequestDto)
        {
            // Get user credentials from the token
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var result = await rentalRequestService.CreateRequestAsync(userId, createRentalRequestDto);
            return StatusCode(StatusCodes.Status201Created, result);
        }

        [HttpGet("my")]
        // Get the rental request of the logged in user 
        public async Task<ActionResult<IEnumerable<RentalRequestResponseDto>>> GetMyRentalRequests()
        {
            // Get user credentials from the token 
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier); // sub is mapped to NameIdentifier
            var requests = await rentalRequestService.GetUserRequestsAsync(userId);
            return Ok(requests);
        }
    }
}
