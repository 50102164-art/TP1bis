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
        List<string> ambientes = new List<string>(){"Bella cocina", "Cuartos luminosos", "Comedor amplio", "Balcón terraza"};
        Cabaña cab1 = new Cabaña(1, "Super", "Realemente encantadora",4 ,fotos, ambientes);
        Cabañas.Add(1, cab1);

        fotos = new List<string>(){"cabaña2.png", "baño.png", "dormitorio.png", "comedor.png"};
        ambientes = new List<string>(){"Gran comedor", "Cuartos grandes", "Baño decorado"};
        Cabaña cab2 = new Cabaña(2, "Mega", "Placentera", 3, fotos, ambientes);
        Cabañas.Add(2, cab2);

        fotos = new List<string>(){"cabaña3.png", "baño.png", "dormitorio.png"};
        ambientes = new List<string>(){"Cuartos medianos", "Baño lindo"};
        Cabaña cab3 = new Cabaña(3, "Ultra", "Comfortable", 2, fotos, ambientes);
        Cabañas.Add(3, cab3);
    }
    public Dictionary<int, Cabaña> GetCabañas(){
        return this.Cabañas;
    }
    public Cabaña GetCabaña(int id){
        if(Cabañas.ContainsKey(id)) return Cabañas[id];
        else return null;
    }
}