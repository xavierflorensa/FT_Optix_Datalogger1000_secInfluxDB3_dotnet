#region Using directives
using System;
using UAManagedCore;
using OpcUa = UAManagedCore.OpcUa;
using FTOptix.UI;
using FTOptix.DataLogger;
using FTOptix.HMIProject;
using FTOptix.NativeUI;
using FTOptix.Store;
using FTOptix.InfluxDBStoreRemote;
using FTOptix.RAEtherNetIP;
using FTOptix.Retentivity;
using FTOptix.CoreBase;
using FTOptix.InfluxDBStore;
using FTOptix.CommunicationDriver;
using FTOptix.Core;
using FTOptix.NetLogic;
using System.Threading.Tasks;
using InfluxDB3.Client;
using InfluxDB3.Client.Write;
#endregion

public class RuntimeNetLogic1 : BaseNetLogic
{
    public override void Start()
    {
        // Insert code to be executed when the user-defined logic is started
        const string host = "http://127.0.0.1:8181";
        const string token = "apiv3_33VhRYYjZdWdZQdum74hpF3tpX0pDNwmqpY7yOL_TCPTRM-KnEwbpYLr612L-T-9PDSZ0RJZsB38-LU5LYMFBQ";
        const string database = "OPTIX1";

        using var client = new InfluxDBClient(host, token: token, database: database);

        var point = PointData.Measurement("DataLogger1")
            .SetField("VariableToSample1", 25)
            .SetTimestamp(DateTime.UtcNow);

        client.WritePointAsync(point).GetAwaiter().GetResult();
    }

    public override void Stop()
    {
        // Insert code to be executed when the user-defined logic is stopped
    }
}
