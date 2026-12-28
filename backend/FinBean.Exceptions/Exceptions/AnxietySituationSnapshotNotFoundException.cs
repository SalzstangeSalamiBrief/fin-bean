using System.Net;

namespace FinBean.Exceptions.Exceptions;

public class AnxietySituationSnapshotNotFoundException : FinBeanBaseException
{
    // TODO INTERNAL LOGGING IF ID DOES EXIST BUT NOT FOR THE CURRENT USER
    public AnxietySituationSnapshotNotFoundException(int id) : base(HttpStatusCode.NotFound,
        "Anxiety Situation Snapshot not found",
        string.Format("Anxiety Situation Snapshot with Id {0} was not found.", id))
    {
    }
}