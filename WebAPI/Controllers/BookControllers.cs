using Application.DTOs.Book;
using Application.Interfaces;
using Application.Responses;
using Domain.Filters;
using Domain.Models;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;



[ApiController]
[Route("api/[controller]")]
public class BookControllers(
    IBookService service,
    ILogger<BookControllers> logger
    ) : ControllerBase
{
    private IBookService book = service;
    private ILogger<BookControllers> _logger = logger;

    [HttpGet]
    public async Task<ActionResult<ApiResponse<List<BookResponseDto>>>> GetBooks(BookFilter bookFilter)
    {
        return await book.GetBooks(bookFilter);
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<bool>>> AddBook(BookCreateDto book1)
    {
        return await book.AddBook(book1);
    }

    [HttpDelete]
    public async Task<ActionResult<ApiResponse<bool>>> DeleteBook(int id)
    {
        return await book.DeleteBook(id);
    }

    [HttpPut]
    public async Task<ActionResult<ApiResponse<bool>>> UpdateBook(int id, BookUpdateDto book1)
    {
        return await book.UpdateBook(id, book1);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ApiResponse<BookResponseDto>>> GetBook(BookFilter bookFilter, int id)
    {
        return await book.GetBook(bookFilter, id);
    }
}
