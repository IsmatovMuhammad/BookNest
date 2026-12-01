using Application.DTOs.Author;
using Application.Interfaces;
using Application.Responses;
using Domain.Filters;
using Domain.Models;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;


[ApiController]
[Route("api/[controller]")]
public class AuthorControllers(
    IAuthorService authorService,
    ILogger<AuthorControllers> logger
    ) : Controller
{
    private IAuthorService auth = authorService;
    
    [HttpGet]
    public async Task<ActionResult<ApiResponse<List<AuthorResponseDto>>>> GetAuthors(AuthorFilter authorFilter)
    {
        return await auth.GetAuthors(authorFilter);
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<bool>>> AddAuthor(AuthorCreateDto author)
    {
        return await auth.AddAuthor(author);
    }

    [HttpDelete]
    public async Task<ActionResult<ApiResponse<bool>>> DeleteAuthor(int id)
    {
        return await auth.DeleteAuthor(id);
    }

    [HttpPut]
    public async Task<ActionResult<ApiResponse<bool>>> UpdateAuthor(int id, AuthorUpdateDto author)
    {
        return await auth.UpdateAuthor(id, author);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ApiResponse<AuthorResponseDto>>> GetAuthor(AuthorFilter authorFilter, int id)
    {
        return await auth.GetAuthor(authorFilter, id);
    }
}