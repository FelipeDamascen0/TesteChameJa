        using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using TesteChameJa.Models;
using TesteChameJa.Services;

namespace TesteChameJa.Controllers;

[ApiController]
[Route("[controller]")]
public class ProdutosController : ControllerBase
{

    private readonly ILogger<ProdutosController> _logger;
    public ProdutosService ProdutosService { get; set; }

    public ProdutosController(ILogger<ProdutosController> logger, ProdutosService produtosService)
    {
        this.ProdutosService = produtosService;
        _logger = logger;
    }

    [HttpGet("GetProdutos")]
    public IActionResult GetProdutos()
    {
        var produtos = ProdutosService.MostrarProdutos();

        if (produtos == null || produtos.Count == 0)
            return NotFound("Nenhum produto encontrado.");

        return Ok(produtos);
    }

    [HttpGet("GetProduto/{id}")]
    public IActionResult GetProduto(int id)
    {
        var produtos = ProdutosService.MostrarProduto(id);

        if (produtos == null)
            return NotFound("Nenhum produto encontrado.");

        return Ok(produtos);
    }

    [HttpDelete("DeletarProduto/{id}")]
    public IActionResult DeletarProduto(int id)
    {
        var resultado = ProdutosService.DeletarProduto(id);

        if (!resultado)
            return NotFound("Produto não encontrado ou erro ao deletar.");

        return Ok("Produto deletado com sucesso!");
    }

    [HttpPut("AtualizarProduto")]
    public IActionResult AtualizarProduto([FromBody] Produto produto)
    {
        var resultado = ProdutosService.AtualizarProduto(produto);

        if (!resultado)
            return NotFound("Produto não encontrado ou erro ao atualizar.");

        return Ok("Produto atualizado com sucesso!");
    }

    [HttpPost("CriarProduto")]
    public IActionResult CriarProduto(Produto novoProduto)
    {
        var produto = ProdutosService.CriarProduto(novoProduto);
        if (produto == null) return BadRequest("Ocorreu um erro ao criar um novo produto");

        return Ok(produto);

    }
}
