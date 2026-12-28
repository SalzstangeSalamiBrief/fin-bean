using FinBean.Core.Models.AnxietySituationSnapshot;
using FinBean.Database.Models;
using FinBean.Database.Repositories;
using FinBean.Exceptions.Exceptions;

namespace FinBean.Core.Services;

public class AnxietySituationSnapshotService
{
    private readonly AnxietySituationSnapshotRepository _anxietySituationSnapshotRepository;

    public AnxietySituationSnapshotService(AnxietySituationSnapshotRepository anxietySituationSnapshotRepository)
    {
        _anxietySituationSnapshotRepository = anxietySituationSnapshotRepository;
    }
    
    public async Task<ICollection<AnxietySituationSnapshot>> GetAnxietySituationSnapshotsAsync(CancellationToken cancellationToken = default)
    {
        return await _anxietySituationSnapshotRepository.GetAllAsync(cancellationToken);
    }

    public async Task<ICollection<AnxietySituationSnapshot>> GetAnxietySituationSnapshotsByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await _anxietySituationSnapshotRepository.GetAllByUserId(userId, cancellationToken);
    }
    
    public async Task<AnxietySituationSnapshot> GetAnxietySituationSnapshotByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var result = await _anxietySituationSnapshotRepository.GetByIdAsync(id, cancellationToken);
        if (result == null)
        {
            throw new AnxietySituationSnapshotNotFoundException(id);
        }

        return result;
    }
    
    public async Task<AnxietySituationSnapshot> GetMyAnxietySituationSnapshotByIdAsync(GetMyAnxietySituationSnapshotsByIdInput input, CancellationToken cancellationToken = default)
    {
        var result = await _anxietySituationSnapshotRepository.GetByUserIdAndId(input.UserId, input.Id, cancellationToken);
        if (result == null)
        {
            throw new AnxietySituationSnapshotNotFoundException(input.Id);
        }

        return result;
    }

    public async Task<AnxietySituationSnapshot> CreateSnapshotAsync(CreateAnxietySituationSnapshotInput input, CancellationToken cancellationToken = default)
    {
        var snapshotToCreate = input.ToAnxietySituationSnapshot();
        var result = await _anxietySituationSnapshotRepository.AddAsync(snapshotToCreate, cancellationToken);
        return result;
    }

    public async Task<AnxietySituationSnapshot> UpdateSnapshotAsync(UpdateAnxietySituationSnapshotInput input, CancellationToken cancellationToken = default)
    {
        var entityToUpdate = await _anxietySituationSnapshotRepository.GetByIdAsync(input.Id, cancellationToken);
        if (entityToUpdate == null)
        {
            throw new AnxietySituationSnapshotNotFoundException(input.Id);
        }
        
        input.MergeIntoAnxietySituationSnapshot(entityToUpdate);
        await _anxietySituationSnapshotRepository.UpdateAsync(entityToUpdate, cancellationToken);
        var updateResult =  await _anxietySituationSnapshotRepository.GetByIdAsync(input.Id, cancellationToken);
        if (updateResult == null)
        {
            throw new AnxietySituationSnapshotNotFoundException(input.Id);
        }
        
        return updateResult;
    }
    
    public async Task<AnxietySituationSnapshot> UpdateMySnapshotAsync(UpdateMyAnxietySituationSnapshotInput input, CancellationToken cancellationToken = default)
    {
        var entityToUpdate = await _anxietySituationSnapshotRepository.GetByUserIdAndId(input.UserId, input.Id, cancellationToken);
        if (entityToUpdate == null)
        {
            throw new AnxietySituationSnapshotNotFoundException(input.Id);
        }
        
        input.MergeIntoAnxietySituationSnapshot(entityToUpdate);
        var updateResult =  await _anxietySituationSnapshotRepository.GetByUserIdAndId(input.UserId, input.Id, cancellationToken);
        if (updateResult == null)
        {
            throw new AnxietySituationSnapshotNotFoundException(input.Id);
        }
        
        return updateResult;
    }

    public async Task DeleteSnapshotAsync(DeleteAnxietySituationSnapshotInput input, CancellationToken cancellationToken = default)
    {
        var entityToDelete = await _anxietySituationSnapshotRepository.GetByIdAsync(input.Id, cancellationToken);
        if (entityToDelete == null)
        {
            throw new AnxietySituationSnapshotNotFoundException(input.Id);
        }
        
        await _anxietySituationSnapshotRepository.DeleteAsync(entityToDelete, cancellationToken);
    }
    
    public async Task DeleteMySnapshotAsync(DeleteMyAnxietySituationSnapshotInput input, CancellationToken cancellationToken = default)
    {
        var entityToDelete = await _anxietySituationSnapshotRepository.GetByUserIdAndId(input.UserId, input.Id, cancellationToken);
        if (entityToDelete == null)
        {
            throw new AnxietySituationSnapshotNotFoundException(input.Id);
        }
        
        await _anxietySituationSnapshotRepository.DeleteAsync(entityToDelete, cancellationToken);
    }
}