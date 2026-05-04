namespace TP1bis.Models;
using TP1bis.Models;

public class Cabaña{
    private int id;
    private string nombre;
    private string descripcion;
    private int capacidad;
    private List<string> fotos;
    private List<string> ambientes;

    public Cabaña(int id, string Nombre, string descripcion, int capacidad, List<string> fotos, List<string> ambientes)
    {
        this.id = id;
        this.nombre = Nombre;
        this.descripcion = descripcion;
        this.capacidad = capacidad;
        this.fotos = fotos;
        this.ambientes = ambientes;
    }
    public string GetFotoCabaña(){
        if(fotos.Count >= 1) return fotos[0];
        else return null;
    }
    public int GetID(){
        return id;
    }
    public string GetNombre(){
        return nombre;
    }
    public string GetDescripcion(){
        return descripcion;
    }
    public int GetCapacidad(){
        return capacidad;
    }
    public List<string> GetFotos(){
        return fotos;
    }
    public List<string> GetAmbientes(){
        return ambientes;
    }
}