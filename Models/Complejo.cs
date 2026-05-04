namespace TP1bis.Models;
using TP1bis.Models;

public class Complejo
{
    private Dictionary<int, Cabaña> Cabañas = new Dictionary<int, Cabaña>();
    public Complejo(){
        CargaDatosManual();
    }

    public void CargaDatosManual()
    {
        List<string> fotos = new List<string>(){"cabaña1.png", "balconTerraza.png", "baño.png", "dormitorio.png", "comedor.png", "cocina.png"};
        List<string> ambientes = new List<string>(){"Cocina equipada", "Cuartos luminosos", "Comedor amplio", "Balcón terraza"};
        Cabaña cab1 = new Cabaña(1, "Super", "Realemente encantadora",4 ,fotos, ambientes);
        Cabañas.Add(1, cab1);

        fotos = new List<string>(){"cabaña2.png", "baño.png", "dormitorio.png", "comedor.png"};
        ambientes = new List<string>(){"Comedor espacioso", "Cuartos grandes", "Baño decorado"};
        Cabaña cab2 = new Cabaña(2, "Mega", "Placentera", 3, fotos, ambientes);
        Cabañas.Add(2, cab2);

        fotos = new List<string>(){"cabaña3.png", "baño.png", "dormitorio.png"};
        ambientes = new List<string>(){"Cuartos medianos", "Baño vintage"};
        Cabaña cab3 = new Cabaña(3, "Ultra", "Comfortable", 2, fotos, ambientes);
        Cabañas.Add(3, cab3);

        fotos = new List<string>(){"cabaña4.png", "balconTerraza.png", "baño.png", "dormitorio.png", "comedor.png", "cocina.png"};
        ambientes = new List<string>(){"Cocina equipada", "Cuartos luminosos", "Comedor amplio", "Balcón terraza"};
        Cabaña cab4 = new Cabaña(1, "Chetardo", "Realemente encantadora",4 ,fotos, ambientes);
        Cabañas.Add(4, cab4);

        fotos = new List<string>(){"cabaña5.png", "baño.png", "dormitorio.png", "comedor.png"};
        ambientes = new List<string>(){"Comedor espacioso", "Cuartos grandes", "Baño decorado"};
        Cabaña cab5 = new Cabaña(2, "Tranqui", "Placentera", 3, fotos, ambientes);
        Cabañas.Add(5, cab5);

        fotos = new List<string>(){"cabaña6.png", "baño.png", "dormitorio.png"};
        ambientes = new List<string>(){"Cuartos medianos", "Baño vintage"};
        Cabaña cab6 = new Cabaña(3, "Hiper", "Comfortable", 2, fotos, ambientes);
        Cabañas.Add(6, cab6);
    }
    public Dictionary<int, Cabaña> GetCabañas(){
        return this.Cabañas;
    }
    public Cabaña GetCabaña(int id){
        if(Cabañas.ContainsKey(id)) return Cabañas[id];
        else return null;
    }
}