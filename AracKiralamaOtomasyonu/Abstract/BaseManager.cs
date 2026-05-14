using System.Windows.Forms;

namespace AracKiralamaOtomasyonu.Abstract
{
    public abstract class BaseManager
    {
        public virtual void Bilgi()
        {
            MessageBox.Show("Base Manager");
        }
    }
}