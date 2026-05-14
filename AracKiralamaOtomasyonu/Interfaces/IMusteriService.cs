using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AracKiralamaOtomasyonu.Models;

namespace AracKiralamaOtomasyonu.Interfaces
{
    public interface IMusteriService
    {
        void Ekle(Musteriler m);
        bool Sil(int id);
        void Guncelle(Musteriler m);
        List<Musteriler> Listele();

        Musteriler Ara(int id);
        List<Musteriler> Ara(string ad);
    }
}
