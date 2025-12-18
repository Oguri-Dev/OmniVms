namespace PTZManagement.Interfaces
{
    internal interface InterfaceDispositivos
    {
        void PauseCamarasfromCategory(int idcategoria);
        void ReanudeCamarasfromCategory(int idcategoria);
        void recargarInterfazDispositivos();
    }
}
