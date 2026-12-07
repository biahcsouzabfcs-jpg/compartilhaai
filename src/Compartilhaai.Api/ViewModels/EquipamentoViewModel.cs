using System.ComponentModel.DataAnnotations;

namespace Compartilhaai.Api.ViewModels;

public class EquipamentoViewModel
{
    public long EquipamentoId { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Categoria { get; set; } = string.Empty;
    public string NumeroSerie { get; set; } = string.Empty;
    public string EstadoConservacao { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime DataCadastro { get; set; }
}

public class EquipamentoCreateViewModel
{
    [Required(ErrorMessage = "O nome do equipamento é obrigatório.")]
    [StringLength(150, ErrorMessage = "O nome não pode exceder 150 caracteres.")]
    public string Nome { get; set; } = string.Empty;

    [Required(ErrorMessage = "A categoria é obrigatória.")]
    [StringLength(100)]
    public string Categoria { get; set; } = string.Empty;

    [Required(ErrorMessage = "O número de série é obrigatório.")]
    [StringLength(100)]
    public string NumeroSerie { get; set; } = string.Empty;

    [Required(ErrorMessage = "O estado de conservação é obrigatório.")]
    [StringLength(50)]
    public string EstadoConservacao { get; set; } = string.Empty;
}

public class EquipamentoPaginacaoViewModel
{
    public IEnumerable<EquipamentoViewModel> Equipamentos { get; set; } = new List<EquipamentoViewModel>();
    public int CurrentPage { get; set; }
    public int PageSize { get; set; }
    public bool HasPreviousPage => CurrentPage > 1;
    public bool HasNextPage => Equipamentos.Count() == PageSize;
    public string PreviousPageUrl => HasPreviousPage ? $"/api/Equipamento?pagina={CurrentPage - 1}&tamanho={PageSize}" : "";
    public string NextPageUrl => HasNextPage ? $"/api/Equipamento?pagina={CurrentPage + 1}&tamanho={PageSize}" : "";
}