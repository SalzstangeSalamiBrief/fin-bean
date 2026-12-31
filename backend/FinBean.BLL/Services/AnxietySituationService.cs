using FinBean.Database.Models;
using FinBean.Database.Repositories;

namespace FinBean.Core.Services;

public class AnxietySituationService
{
    private readonly AnxietySituationRepository _anxietySituationRepository;

    public AnxietySituationService(AnxietySituationRepository anxietySituationRepository)
    {
        this._anxietySituationRepository = anxietySituationRepository;
    }

    public async Task<ICollection<AnxietySituation>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _anxietySituationRepository.GetAllAsync();
    }
}