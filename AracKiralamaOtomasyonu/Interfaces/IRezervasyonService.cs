using System.Collections.Generic;
using AracKiralamaOtomasyonu.Models;

namespace AracKiralamaOtomasyonu.Interfaces
{
    public interface IRezervasyonService
    {
        void Ekle(Rezervasyonlar rezervasyon);

        List<Rezervasyonlar> Listele();

        void Sil(int id);

        void Guncelle(Rezervasyonlar rezervasyon);

        Rezervasyonlar Ara(int id);
    }
}