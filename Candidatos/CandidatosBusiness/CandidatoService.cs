using CandidatosModel;

namespace CandidatosBusiness;
public class CandidatoService : ICandidatoService
{
    private static readonly List<CandidatoModel> _candidatos = [];
    public List<CandidatoModel> ListarTodos() => _candidatos;
    public CandidatoModel? ObterPorId(string id) => _candidatos.FirstOrDefault(c => c.Id == id);
    public CandidatoModel Criar(CandidatoModel candidato)
    {
        _candidatos.Add(candidato);
        return candidato;
    }
    public bool Atualizar(CandidatoModel candidato)
    {
        var existente = ObterPorId(candidato.Id!);
        if (existente == null) return false;
        existente.Nome = candidato.Nome;
        existente.Partido = candidato.Partido;
        existente.Idade = candidato.Idade;
        return true;
    }
    public bool Remover(string id)
    {
        var candidato = ObterPorId(id);
        if (candidato == null) return false;
        _candidatos.Remove(candidato);
        return true;
    }
}