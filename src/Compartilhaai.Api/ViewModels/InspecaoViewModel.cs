using System.ComponentModel.DataAnnotations;

namespace Compartilhaai.Api.ViewModels;

public class InspecaoViewModel
{
    public long InspecaoId { get; set; }
    public long EquipamentoId { get; set; }
    public string? NomeEquipamento { get; set; }
    public string ResponsavelTecnico { get; set; } = string.Empty;
    public string Resultado { get; set; } = string.Empty;
    public string? LaudoTecnico { get; set; }
    public DateTime DataInspecao { get; set; }
}

public class InspecaoCreateViewModel
{
    [Required(ErrorMessage = "O equipamento é obrigatório.")]
    [Range(1, long.MaxValue, ErrorMessage = "EquipamentoId inválido.")]
    public long EquipamentoId { get; set; }

    [Required(ErrorMessage = "O responsável técnico é obrigatório.")]
    [StringLength(150)]
    public string ResponsavelTecnico { get; set; } = string.Empty;

    [Required(ErrorMessage = "O resultado da inspeção é obrigatório (AprovadoReuso, EncaminhadoReciclagem ou DescarteEspecial).")]
    [StringLength(50)]
    public string Resultado { get; set; } = string.Empty;

    [StringLength(500)]
    public string? LaudoTecnico { get; set; }

    [EmailAddress(ErrorMessage = "E-mail para notificação inválido.")]
    public string? EmailNotificacao { get; set; }
}

public class InspecaoPaginacaoViewModel
{
    public IEnumerable<InspecaoViewModel> Inspecoes { get; set; } = new List<InspecaoViewModel>();
    public int CurrentPage { get; set; }
    public int PageSize { get; set; }
    public bool HasPreviousPage => CurrentPage > 1;
    public bool HasNextPage => Inspecoes.Count() == PageSize;
    public string PreviousPageUrl => HasPreviousPage ? $"/api/Inspecao?pagina={CurrentPage - 1}&tamanho={PageSize}" : "";
    public string NextPageUrl => HasNextPage ? $"/api/Inspecao?pagina={CurrentPage + 1}&tamanho={PageSize}" : "";
}