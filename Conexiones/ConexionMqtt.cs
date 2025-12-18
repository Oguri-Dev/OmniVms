using PTZManagement.Interfaces;
using System;
using System.Text;
using uPLibrary.Networking.M2Mqtt;
using uPLibrary.Networking.M2Mqtt.Messages;

namespace PTZManagement.Conexiones
{
    internal class ConexionMqtt
    {
        public MqttClient client;
        public bool estadoconexion = false;
        public string clientId;
        public string ipbroker;
        public string user;
        public string password;
        public InterfaceMqtt listener;
        public int counterconexion;

        public ConexionMqtt(string ipbroker, string user, string password, InterfaceMqtt interfacemqtt)
        {
            this.ipbroker = ipbroker;
            this.user = user;
            this.password = password;
            this.listener = interfacemqtt;
        }

        public void suscribeToTopic(string topic)
        {
            if (estadoconexion)
            {
                string[] topicarray = new string[1];
                topicarray[0] = topic;
                byte[] qosLevels = { MqttMsgBase.QOS_LEVEL_AT_MOST_ONCE };
                client.Subscribe(topicarray, qosLevels);
            }
        }

        public void connectBroker()
        {
            try
            {
                client = new MqttClient(this.ipbroker);
                client.MqttMsgPublishReceived += client_MqttMsgPublishReceived;
                client.MqttMsgSubscribed += client_MqttMsgSuscribed;
                client.MqttMsgPublished += client_MqttMsgPublished;
                client.ConnectionClosed += client_ConnectionClosedEvent;
                clientId = Guid.NewGuid().ToString();
                client.Connect(this.clientId, this.user, this.password);
                if (client.IsConnected)
                {
                    estadoconexion = true;
                }
                else
                {
                    counterconexion++;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                estadoconexion = false;
            }
        }

        private void client_ConnectionClosedEvent(object sender, EventArgs e)
        {

        }

        private void client_MqttMsgPublished(object sender, MqttMsgPublishedEventArgs e)
        {

        }

        private void client_MqttMsgSuscribed(object sender, MqttMsgSubscribedEventArgs e)
        {

        }

        private void client_MqttMsgPublishReceived(object sender, MqttMsgPublishEventArgs e)
        {
            byte[] incomingaray = e.Message;
            var topic = e.Topic;
            var str = Encoding.Default.GetString(incomingaray);
            Console.WriteLine("mesage received ");
            listener.setDataFromMqtt(str, topic);
        }

        public void disconnectBroker()
        {
            client.Disconnect();
        }
    }
}
