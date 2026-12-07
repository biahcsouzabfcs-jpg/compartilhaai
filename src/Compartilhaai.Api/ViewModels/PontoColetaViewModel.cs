using System.ComponentModel.DataAnnotations;

namespace Compartilhaai.Api.ViewModels;

public class PontoColetaViewModel
{
    public long PontoColetaId { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Endereco { get; set; } = string.Empty;
    public string Cidade { get; set; } = string.Empty;
    public string Estado { get; set; } = string.Empty;
    public string Cep { get; set; } = string.Empty;
    public string HorarioFuncionamento { get; set; } = string.Empty;
    public bool Ativo { get; set; }
}

public class PontoColetaCreateViewModel
{
    [Required(ErrorMessage = "O nome do ponto de coleta é obrigatório.")]
    [StringLength(150)]
    public string Nome { get; set; } = string.Empty;

    [Required(ErrorMessage = "O endereço é obrigatório.")]
    [StringLength(250)]
    public string Endereco { get; set; } = string.Empty;

    [Required(ErrorMessage = "A cidade é obrigatória.")]
    [StringLength(100)]
    public string Cidade { get; set; } = string.Empty;

    [Required(ErrorMessage = "O estado (UF) é obrigatório.")]
    [StringLength(2, MinimumLength = 2, ErrorMessage = "Informe a sigla do estado com 2 letras.")]
    public string Estado { get; set; } = string.Empty;

    [Required(ErrorMessage = "O CEP é obrigatório.")]
    [StringLength(20)]
    public string Cep { get; set; } = string.Empty;

    [StringLength(100)]
    public string HorarioFuncionamento { get; set; } = "08:00 às 18:00";

    public bool Ativo { get; set; } = true;
}

public class PontoColetaPaginacaoViewModel
{
    public IEnumerable<PontoColetaViewModel> PontosColeta { get; set; } = new List<PontoColetaViewModel>();
    public int CurrentPage { get; set; }
    public int PageSize { get; set; }
    public bool HasPreviousPage => CurrentPage > 1;
    public bool HasNextPage => PontosColeta.Count() == PageSize;
    public string PreviousPageUrl => HasPreviousPage ? $"/api/PontoColeta?pagina={CurrentPage - 1}&tamanho={PageSize}" : "";
    public string NextPageUrl => HasNextPage ? $"/api/PontoColeta?pagina={CurrentPage + 1}&tamanho={PageSize}" : "";
}