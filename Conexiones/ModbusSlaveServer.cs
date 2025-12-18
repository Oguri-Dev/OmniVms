using Modbus.Data;
using Modbus.Device;
using System;
using System.Net;
using System.Net.Sockets;
using System.Threading;
namespace PTZManagement

{
    internal class ModbusSlaveServer
    {
        Thread t;
        public ModbusSlaveServer()
        {
            t = new Thread(new ThreadStart(runSlave));
            Console.WriteLine("Starting up Local Slave Server");
            t.Start();
        }

        private void runSlave()
        {
            int port = 502;
            IPHostEntry ipEntry = Dns.GetHostEntry(Dns.GetHostName());
            IPAddress[] addr = ipEntry.AddressList;
            TcpListener tcpListener = new TcpListener(addr[1], port);
            tcpListener.Start();
            Modbus.Device.ModbusSlave slave = ModbusTcpSlave.CreateTcp(1, tcpListener);
            slave.ModbusSlaveRequestReceived += new EventHandler<ModbusSlaveRequestEventArgs>(Modbus_Request_Event);
            slave.DataStore = DataStoreFactory.CreateDefaultDataStore();
            slave.DataStore.DataStoreWrittenTo += new EventHandler<DataStoreEventArgs>(Modbus_DataStoreWriteTo);
            slave.Listen();
            try
            {
                Thread.Sleep(Timeout.Infinite);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
        }

        public void endSlave()
        {
            t.Interrupt();
        }

        private void Modbus_Request_Event(object sender, ModbusSlaveRequestEventArgs e)
        {
            Thread.Sleep(500);
            Modbus.Device.ModbusSlave _slave = sender as Modbus.Device.ModbusSlave;
            DataStore dataFromMaster = _slave.DataStore;
            Console.WriteLine("Posicion selectora");
            for (int i = 40020; i < 40030; i++)
            {
                Console.WriteLine("data address: " + i + ", value: " + dataFromMaster.HoldingRegisters[i]);
            }
            Console.WriteLine("  \n");
            Console.WriteLine("Estado selectora");
            for (int i = 40030; i < 40040; i++)
            {
                Console.WriteLine("data address: " + i + ", value:" + dataFromMaster.HoldingRegisters[i]);
            }
            Console.WriteLine(" \n");
            Console.WriteLine("Estado Dosificador");
            for (int i = 40040; i < 40050; i++)
            {
                Console.WriteLine("data address: " + i + ", value:" + dataFromMaster.HoldingRegisters[i]);
            }
            Console.WriteLine(" \n");
        }

        private void Modbus_DataStoreWriteTo(object sender, DataStoreEventArgs e)
        {
            switch (e.ModbusDataType)
            {
                case ModbusDataType.HoldingRegister:
                    for (int i = 0; i < e.Data.B.Count; i++)
                    {
                        //Set AO 
                        //e.Data.B[i] already write to slave.DataStore.HoldingRegisters[e.StartAddress + i + 1]
                        //e.StartAddressstarts from 0
                        //You can set AO value to hardware here
                    }
                    break;
                case ModbusDataType.Coil:
                    for (int i = 0; i < e.Data.A.Count; i++)
                    {
                        //set DO
                        //e.Data.A[i] already write to slave.DataStore.CoilDiscretes[e.StartAddress+i +1]
                        //e.StartAddressstarts from 0
                        //You can set DO value to hardware here
                    }
                    break;
            }
        }
    }
}