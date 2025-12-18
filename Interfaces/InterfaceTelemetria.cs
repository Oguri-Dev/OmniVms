
using PTZManagement.Clases;
using System.Drawing;

namespace PTZManagement.Interfaces
{
    interface InterfaceTelemetria
    {
        void addTelemetriaTomain(Telemetria telemetria);
        void adjustTelemetria(Point p);
        void editTelemetria(Telemetria telemetria);
        void reloadOsd();
        void removeTelemetria(int ideliminar);
        void updateEstiloTelemetria(Telemetria telemetria);
    }
}
