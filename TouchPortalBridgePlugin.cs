using System;
using System.IO;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using GameReaderCommon;
using log4net;
using SimHub.Plugins;

namespace SimHubTouchPortalBridge
{
    [PluginDescription("Sends iRacing In Car / Out of Car status to Touch Portal")]
    [PluginAuthor("Custom")]
    [PluginName("Touch Portal Bridge")]
    public class TouchPortalBridgePlugin : IPlugin, IDataPlugin
    {
        private static readonly ILog Log = LogManager.GetLogger(typeof(TouchPortalBridgePlugin));

        public PluginManager PluginManager { get; set; }

        private TcpClient _client;
        private StreamWriter _writer;
        private CancellationTokenSource _cts;
        private readonly object _sendLock = new object();
        private string _lastStatus = "Out of Car";
        private bool _isConnected = false;

        public void Init(PluginManager pluginManager)
        {
            Log.Info("TouchPortalBridge: Initializing plugin...");
            _cts = new CancellationTokenSource();
            Task.Run(() => ConnectionLoopAsync(_cts.Token));
        }

        private async Task ConnectionLoopAsync(CancellationToken token)
        {
            while (!token.IsCancellationRequested)
            {
                if (!_isConnected)
                {
                    try
                    {
                        CleanupConnection();

                        var client = new TcpClient();
                        await client.ConnectAsync("127.0.0.1", 12136);

                        var stream = client.GetStream();
                        var writer = new StreamWriter(stream, new UTF8Encoding(false)) { AutoFlush = true };

                        lock (_sendLock)
                        {
                            _client = client;
                            _writer = writer;
                            _isConnected = true;
                        }

                        Log.Info("TouchPortalBridge: Connected to Touch Portal.");

                        SendJson("{\"type\":\"pair\",\"id\":\"simhub_iracing_bridge\"}");
                        SendStateUpdate(_lastStatus);
                    }
                    catch (Exception ex)
                    {
                        CleanupConnection();
                        Log.Debug(string.Format("TouchPortalBridge: Waiting for Touch Portal ({0})", ex.Message));
                    }
                }

                try
                {
                    await Task.Delay(3000, token);
                }
                catch (TaskCanceledException)
                {
                    break;
                }
            }
        }

        public void DataUpdate(PluginManager pluginManager, ref GameData data)
        {
            try
            {
                bool isInCar = data != null &&
                               data.GameRunning &&
                               string.Equals(data.GameName, "IRacing", StringComparison.OrdinalIgnoreCase) &&
                               data.NewData != null &&
                               !data.GameInMenu;

                string currentStatus = isInCar ? "In Car" : "Out of Car";

                if (currentStatus != _lastStatus)
                {
                    _lastStatus = currentStatus;
                    SendStateUpdate(currentStatus);
                }
            }
            catch (Exception ex)
            {
                Log.Error("TouchPortalBridge DataUpdate error: " + ex.Message);
            }
        }

        private void SendStateUpdate(string status)
        {
            string json = string.Format("{{\"type\":\"stateUpdate\",\"id\":\"sh_iracing_car_status\",\"value\":\"{0}\"}}", status);
            SendJson(json);
        }

        private void SendJson(string json)
        {
            lock (_sendLock)
            {
                if (!_isConnected || _writer == null)
                    return;

                try
                {
                    _writer.Write(json + "\n");
                }
                catch (Exception ex)
                {
                    Log.Warn("TouchPortalBridge: Connection lost (" + ex.Message + ")");
                    CleanupConnection();
                }
            }
        }

        private void CleanupConnection()
        {
            lock (_sendLock)
            {
                _isConnected = false;
                try { if (_writer != null) _writer.Dispose(); } catch { }
                try { if (_client != null) _client.Close(); } catch { }
                _writer = null;
                _client = null;
            }
        }

        public void End(PluginManager pluginManager)
        {
            if (_cts != null)
            {
                _cts.Cancel();
            }
            CleanupConnection();
        }
    }
}
