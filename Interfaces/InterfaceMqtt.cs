namespace PTZManagement.Interfaces
{
    interface InterfaceMqtt
    {
        void setDataFromMqtt(string str, string topic);
    }
}
