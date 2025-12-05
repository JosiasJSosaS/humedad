using MongoDB.Driver;
using MQTTnet;
using MQTTnet.Client;
using MQTTnet.Extensions.ManagedClient;
using Newtonsoft.Json;
using System.Data;
using System.Text;

namespace humedad
{
    public partial class Form1 : Form
    {
        private static MqttFactory mqttFactory;
        private static MqttClientOptions mqttClientOptions;
        private IManagedMqttClient managedMqttClient;
        private static MongoClient mongoClient;
        private static IMongoDatabase mongoDatabase;
        private static IMongoCollection<ReceiveDataSave> receiveCollection;
        private static IMongoCollection<SendDataSave> sendCollection;

        public static async Task Publish(SendData send)
        {
            SendDataSave datosGuardar = new SendDataSave
            {
                fechaHora = DateTime.Now,
                datosBomba = send
            };
            
            await sendCollection.InsertOneAsync(datosGuardar);

            string payload = JsonConvert.SerializeObject(send);

            using var mqttClient = mqttFactory.CreateMqttClient();

            await mqttClient.ConnectAsync(mqttClientOptions, CancellationToken.None);

            var message = new MqttApplicationMessageBuilder()
                .WithTopic("topic/bomba")
                .WithPayload(payload)
                .Build();

            await mqttClient.PublishAsync(message, CancellationToken.None);

            await mqttClient.DisconnectAsync();
        }

        private Task SubscribeCallback(MqttApplicationMessageReceivedEventArgs e)
        {
            var allowedRows = 5;

            var payload = Encoding.UTF8.GetString(e.ApplicationMessage.Payload);

            ReceiveData? datosEntrada = JsonConvert.DeserializeObject<ReceiveData>(payload);

            if (datosEntrada == null)
            {
                MessageBox.Show("error al recibir los datos", "Error de datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return Task.CompletedTask;
            }

            ReceiveDataSave datosGuardar = new ReceiveDataSave
            {
                fechaHora = DateTime.Now,
                datosSensor = datosEntrada
            };

            receiveCollection.InsertOneAsync(datosGuardar);

            if (dataGridView1.InvokeRequired)
            {
                dataGridView1.Invoke(() => {
                    if (dataGridView1.Rows.Count == allowedRows)
                    {
                        dataGridView1.Rows.RemoveAt(0);
                    }

                    dataGridView1.Rows.Add(
                        datosEntrada.humedadSuelo.ToString("F2"),
                        datosEntrada.humedadAmbiente.ToString("F2"),
                        datosEntrada.sensacionTermica.ToString("F2"),
                        datosEntrada.temperatura.ToString("F2"),
                        DateTime.Now.ToString("HH:mm:ss")
                    );
                    }
                );
            } else
            {
                if (dataGridView1.Rows.Count == allowedRows)
                {
                    dataGridView1.Rows.RemoveAt(0);
                }
                dataGridView1.Rows.Add(
                    datosEntrada.humedadSuelo.ToString("F2"),
                    datosEntrada.humedadAmbiente.ToString("F2"),
                    datosEntrada.sensacionTermica.ToString("F2"),
                    datosEntrada.temperatura.ToString("F2"),
                    DateTime.Now.ToString("HH:mm:ss")
                );
            }


            return Task.CompletedTask;
        }

        public Form1()
        {
            mqttFactory = new MqttFactory();
            mqttClientOptions = new MqttClientOptionsBuilder()
                .WithTcpServer("localhost", 1883)
                .WithClientId("humedad_sys")
                .Build();

            mongoClient = new MongoClient("mongodb://localhost:27017/?tls=false");
            mongoDatabase = mongoClient.GetDatabase("humedaddb");
            receiveCollection = mongoDatabase.GetCollection<ReceiveDataSave>("receiveData");
            sendCollection = mongoDatabase.GetCollection<SendDataSave>("sendData");

            InitializeComponent();
        }

        private async void Form1_Load(Object sender, EventArgs e)
        {
            var options = new ManagedMqttClientOptionsBuilder()
                .WithAutoReconnectDelay(TimeSpan.FromSeconds(5))
                .WithClientOptions(mqttClientOptions)
                .Build();

            managedMqttClient = mqttFactory.CreateManagedMqttClient();

            managedMqttClient.ApplicationMessageReceivedAsync += SubscribeCallback;

            await managedMqttClient.StartAsync(options);

            await managedMqttClient.SubscribeAsync("topic/sensor");
        }

        private async void btnStart_Click(Object sender, EventArgs e)
        {

            await Publish(
                new SendData(
                    tiempo: numTiempo.Value!,
                    activacionForzada: true,
                    desactivacionForzada: false,
                    rangoHumedad: new RangoHumedad(0, 0)
                )
            );
        }

        private async void btnStop_Click(Object sender, EventArgs e)
        {

            await Publish(
                new SendData(
                    tiempo: 0,
                    activacionForzada: false,
                    desactivacionForzada: true,
                    rangoHumedad: new RangoHumedad(0, 0)
                )
            );
        }
        private async void btnEnviar_Click(Object sender, EventArgs e)
        {

            await Publish(
                new SendData(
                    tiempo: 0,
                    activacionForzada: false,
                    desactivacionForzada: false,
                    rangoHumedad: new RangoHumedad(numMinimo.Value, numMaximo.Value)
                )
            );
        }

        private void salirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void acercaDeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AcercaDe acercaDe = new AcercaDe();

            acercaDe.ShowDialog();
        }
    }
}
