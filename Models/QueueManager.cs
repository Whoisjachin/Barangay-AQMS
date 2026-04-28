using BrgyAQMS.Data;

namespace BrgyAQMS.Models;

public class QueueManager
{
    private static readonly Dictionary<int, QueueManager> Instances = new();

    public int BarangayID { get; private set; }
    public int CurrentNumber { get; private set; }

    private QueueManager(int barangayID)
    {
        BarangayID = barangayID;
        CurrentNumber = DatabaseManager.Instance.GetOrCreateQueueNumber(barangayID);
    }

    public static QueueManager GetInstance(int barangayID)
    {
        if (!Instances.ContainsKey(barangayID))
            Instances[barangayID] = new QueueManager(barangayID);

        var instance = Instances[barangayID];
        instance.CurrentNumber = DatabaseManager.Instance.GetOrCreateQueueNumber(barangayID);
        return instance;
    }

    public int GenerateNext()
    {
        CurrentNumber = DatabaseManager.Instance.IncrementQueue(BarangayID);
        return CurrentNumber;
    }

    public void ResetDaily()
    {
        DatabaseManager.Instance.ResetQueue(BarangayID);
        CurrentNumber = 0;
    }

    public void SetCurrent(int number)
    {
        CurrentNumber = number;
    }
}