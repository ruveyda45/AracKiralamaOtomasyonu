using System.Collections.Generic;
using AracKiralamaOtomasyonu.Models;

public interface IAracService
{
    void Ekle(Araclar arac);
    List<Araclar> Listele();
    Araclar Ara(int id);
    void Guncelle(Araclar arac);
    void Sil(int id);
}