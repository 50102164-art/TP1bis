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
        List<string> fotos = new List<string>(){"balconTerraza.png", "baño.png", "dormitorio.png", "comedor.png", "cocina.png"};
        List<string> ambientes = new List<string>(){"Bella cocina", "Cuartos luminosos", "Comedor amplio", "Balcón terraza"};
        Cabaña cab = new Cabaña(1, "Super", "Realemente encantadora",4 ,fotos, ambientes);
        Cabañas.Add(1, cab);

        List<string> fotos = new List<string>(){"baño.png", "dormitorio.png", "comedor.png"};
        List<string> ambientes = new List<string>(){"Gran cocina", "Cuartos grandes", "Baño decorado"};
        Cabaña cab = new Cabaña(2, "Mega", "Placentera", 3, fotos, ambientes);
        Cabañas.Add(2, cab);

        List<string> fotos = new List<string>(){"baño.png", "cocina.png", "dormitorio.png"};
        List<string> ambientes = new List<string>(){"Cuartos medianos", "Baño lindo"};
        Cabaña cab = new Cabaña(3, "Ultra", "Comfortable", 2, fotos, ambientes);
        Cabañas.Add(3, cab);
    }
    public Dictionary<int, Cabaña> GetCabañas(){
        return this.Cabañas;
    }
    public Cabaña GetCabaña(int id){
        if(Cabañas.ContainsKey(id)) return Cabañas[id];
        else return null;
    }
}