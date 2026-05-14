using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AracKiralamaOtomasyonu.Interfaces
{
    public interface IGelismisRezervasyonService : IRezervasyonService
    {
        decimal ToplamKazanc();
    }
}
