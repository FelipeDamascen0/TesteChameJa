using Microsoft.EntityFrameworkCore;
using TesteChameJa.Data;
using TesteChameJa.Models;

namespace TesteChameJa.Services
{
    public class ProdutosService
    {
        public ProdutosContext Context { get; set; }

        public ProdutosService(ProdutosContext context)
        {
            this.Context = context;
        }


        public List<Produto> MostrarProdutos()
        {
            try
            {
                return Context.Produtos
                              .AsNoTracking()
                              .ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao buscar produtos: {ex.Message}");
                return new List<Produto>();
            }
        }

        public Produto MostrarProduto(int id)
        {
            try
            {
                return Context.Produtos
                              .AsNoTracking()
                              .FirstOrDefault(p => p.Id == id);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao buscar produto: {ex.Message}");
                return null;
            }
        }

        public Produto CriarProduto(Produto produto)
        {
            try
            {
                var novoProduto = produto;
                this.Context.Produtos.Add(novoProduto);
                this.Context.SaveChanges();
                return novoProduto;
            }
            catch(Exception ex)
            {
                Console.WriteLine($"Erro ao buscar produtos: {ex.Message}");
                return null;
            }
        }

        public bool DeletarProduto(int id)
        {
            try
            {
                var produto = Context.Produtos.FirstOrDefault(p => p.Id == id);

                if (produto == null)
                    return false;

                Context.Produtos.Remove(produto);
                Context.SaveChanges();

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao deletar produto: {ex.Message}");
                return false;
            }
        }

        public bool AtualizarProduto(Produto produto)
        {
            try
            {
                var produtoExistente = Context.Produtos.FirstOrDefault(p => p.Id == produto.Id);

                if (produtoExistente == null)
                    return false;

                produtoExistente.Nome = produto.Nome;
                produtoExistente.Preco = produto.Preco;
                produtoExistente.Descricao = produto.Descricao;
                produtoExistente.Estoque = produto.Estoque;

                Context.Produtos.Update(produtoExistente);
                Context.SaveChanges();

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao atualizar produto: {ex.Message}");
                return false;
            }
        }
    }
}
