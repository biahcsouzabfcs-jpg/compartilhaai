using System.ComponentModel.DataAnnotations;

namespace Compartilhaai.Api.ViewModels;

public class DescarteViewModel
{
    public long DescarteId { get; set; }
    public long EquipamentoId { get; set; }
    public string? NomeEquipamento { get; set; }
    public long PontoColetaId { get; set; }
    public string? NomePontoColeta { get; set; }
    public DateTime DataDescarte { get; set; }
    public string Status { get; set; } = string.Empty;
    public string? Observacao { get; set; }
    public double PesoEstimadoKg { get; set; }
}

public class DescarteCreateViewModel
{
    [Required(ErrorMessage = "O equipamento é obrigatório.")]
    [Range(1, long.MaxValue, ErrorMessage = "EquipamentoId inválido.")]
    public long EquipamentoId { get; set; }

    [Required(ErrorMessage = "O ponto de coleta é obrigatório.")]
    [Range(1, long.MaxValue, ErrorMessage = "PontoColetaId inválido.")]
    public long PontoColetaId { get; set; }

    [StringLength(500)]
    public string? Observacao { get; set; }

    [Range(0.01, 10000, ErrorMessage = "O peso estimado deve ser maior que zero.")]
    public double PesoEstimadoKg { get; set; }
}

public class DescartePaginacaoViewModel
{
    public IEnumerable<DescarteViewModel> Descartes { get; set; } = new List<DescarteViewModel>();
    public int CurrentPage { get; set; }
    public int PageSize { get; set; }
    public bool HasPreviousPage => CurrentPage > 1;
    public bool HasNextPage => Descartes.Count() == PageSize;
    public string PreviousPageUrl => HasPreviousPage ? $"/api/Descarte?pagina={CurrentPage - 1}&tamanho={PageSize}" : "";
    public string NextPageUrl => HasNextPage ? $"/api/Descarte?pagina={CurrentPage + 1}&tamanho={PageSize}" : "";
}