#include <WiFi.h>
#include <PubSubClient.h>
#include <ArduinoJson.h>
#include <DHT.h>
#include <string>

#define PIN_DHT 4      // Pin digital para HW-036 (DHT11/DHT22)
#define DHT_TYPE DHT11  // Cambia a DHT22 si corresponde
#define HUMEDAD_SENSOR 35

#define RELAY_BOMBA 18
#define RELAY_VALVULA 21
#define LED_VERDE 22
#define LED_ROJO 23

// WiFi Credentials
const char* ssid = "Time";
const char* password = "megustaelpene";

// MQTT Broker Credentials
const char* mqttBrokerAddress = "192.168.137.1";
const char* topicSensor = "topic/sensor";
const char* topicBomba = "topic/bomba";
const int mqttPort = 1883;

enum ESTADO_ANTERIOR {
  ESTADO_RANGO = 1,
  ESTADO_INACTIVO = 2
};

char* entrada[256];

// Valores leidos

float humedadSuelo;
float humedadAmbiente;
float sensacionTermica;
float temperatura;

// Valores recibidos
float tiempoActiva = 0.0f;
float tiempoBomba = 0.0f;
bool activacionForzada = false;
bool desactivacionForzada = true;
float humedadMinimaBomba = 0.0f;
float humedadMaximaBomba = 0.0f;
bool bombaActiva = true;
ESTADO_ANTERIOR estadoAnterior = ESTADO_INACTIVO;

WiFiClient espClient;
PubSubClient client(espClient);
DHT dht(PIN_DHT, DHT_TYPE);

void callback(char*, byte*, unsigned int);

void activarBomba() {
  if (bombaActiva) return;
  bombaActiva = true;
  digitalWrite(LED_ROJO, LOW);
  digitalWrite(LED_VERDE, HIGH);
  digitalWrite(RELAY_VALVULA, HIGH);
  delay(2000);
  digitalWrite(RELAY_BOMBA, HIGH);
}

void desactivarBomba(){
  if (!bombaActiva) return; 
  bombaActiva = false;
  digitalWrite(LED_ROJO, HIGH);
  digitalWrite(LED_VERDE, LOW);
  digitalWrite(RELAY_VALVULA, LOW);
  digitalWrite(RELAY_BOMBA, LOW);
}

// the setup function runs once when you press reset or power the board
void setup() {
  Serial.begin(115200);

  WiFi.begin(ssid, password);
  while(WiFi.status() != WL_CONNECTED){
    delay(500);
    Serial.println("Connecting to WiFi...");
  }

  Serial.println("Connected to WiFi Succesfully.");
  client.setServer(mqttBrokerAddress, mqttPort);
  client.setKeepAlive(60);
  client.setCallback(callback);

  while(!client.connected()) {
    String clientId = "esp32-client-";
    clientId += String(WiFi.macAddress());

    Serial.printf("The Client %s connects to the Broker\n", clientId.c_str());
    if (client.connect(clientId.c_str(), "", "")){
      Serial.println("Mosquitto Broker Connected.");
    } else {
      Serial.print("Failed with state ");
      Serial.println(client.state());
      delay(2000);
    }

    client.subscribe(topicBomba);
  }

  pinMode(RELAY_BOMBA, OUTPUT);
  pinMode(RELAY_VALVULA, OUTPUT);
  pinMode(LED_VERDE, OUTPUT);
  pinMode(LED_ROJO, OUTPUT);
}

void callback(char* topic, byte* payload, unsigned int length) {
  Serial.printf("Message arrived in topic: %s\n", topicBomba);
  Serial.print("Message: ");
  for (int i = 0; i < length; i++) {
    
    Serial.print((char) payload[i]);
  }

  std::string input = reinterpret_cast<char*>(payload);

  JsonDocument doc;

  deserializeJson(doc, input);

  tiempoActiva = 0.0f;
  tiempoBomba = (float)doc["tiempo"] * 60.0f;
  activacionForzada = doc["activacionForzada"];
  desactivacionForzada = doc["desactivacionForzada"];
  
  if (!activacionForzada && !desactivacionForzada) {
    estadoAnterior = ESTADO_RANGO;
    humedadMinimaBomba = doc["rangoHumedad"]["minimo"];
    humedadMaximaBomba = doc["rangoHumedad"]["maximo"];
  }

  Serial.println();
  Serial.println("--------------------------");
}

// the loop function runs over and over again forever
void loop() {
  client.loop();
  delay(2000);

  temperatura = dht.readTemperature();
  humedadSuelo = (1.0f - ((float)analogRead(HUMEDAD_SENSOR) / 4095.0f)) * 100.0f;
  humedadAmbiente = dht.readHumidity();
  sensacionTermica = dht.computeHeatIndex(temperatura, humedadAmbiente, false);

  if (desactivacionForzada) {
    desactivarBomba();
  } else if (activacionForzada) {
    tiempoActiva += 2.0f;
    if (tiempoActiva < tiempoBomba) {
      activarBomba();
    } else {
      activacionForzada = false;
      if (estadoAnterior == ESTADO_INACTIVO)
        desactivacionForzada = true;
      desactivarBomba();
    }
  } else {
    if (humedadSuelo < humedadMinimaBomba) 
      activarBomba();
    if (humedadSuelo > humedadMaximaBomba)
      desactivarBomba();
  }

  JsonDocument doc;
  char output[256];

  doc["humedadSuelo"] = humedadSuelo;
  doc["humedadAmbiente"] = humedadAmbiente;
  doc["sensacionTermica"] = sensacionTermica;
  doc["temperatura"] = temperatura;

  serializeJson(doc, output);

  client.publish(topicSensor, output);
}
