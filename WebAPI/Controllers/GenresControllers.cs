using Application.DTOs.Genres;
using Application.Interfaces;
using Application.Responses;
using Domain.Filters;
using Domain.Models;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class GenresControllers(
    IGenreService genreService,
    ILogger<GenresControllers> logger 
    ) : Controller
{
    private IGenreService service = genreService;
    private ILogger<GenresControllers> _logger = logger;

    [HttpGet]
    public async Task<ActionResult<ApiResponse<List<GenresResponseDto>>>> GetGenres(GenreFilter genreFilter)
    {
        return await service.GetGenres(genreFilter);
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<bool>>> AddGenres(GenresCreateDto genres)
    {
        return await service.AddGenre(genres);
    }

    [HttpDelete]
    public async Task<ActionResult<ApiResponse<bool>>> DeletedGenres(int id)
    {
        return await service.DeleteGenre(id);
    }

    [HttpPut]
    public async Task<ActionResult<ApiResponse<bool>>> UpdateGenres(int id, GenresUpdateDto genres)
    {
        return await service.UpdateGenre(id, genres);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ApiResponse<GenresResponseDto>>> GetGenr(GenreFilter genreFilter, int id)
    {
        return await service.GetGenr(genreFilter, id);
    }
}