using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;

namespace MebelOrg.DBcontext
{
    public partial class Tovar
    {
        public string getPhoto
        {
            get
            {
                // Если фото пустое, берем заглушку
                if (string.IsNullOrEmpty(Photo)) return "/Resources/picture.png";

                // Если фото есть, ищем его в папке Resources
                string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", Photo);
                if (File.Exists(path)) return path;

                return "/Resources/picture.png";
            }
        }
        public decimal costWithDiscount 
        {  get
            {
                if (Sale > 0)
                {
                    return (decimal)price - ((decimal)price * (decimal)Sale / 100);
                    
                }
                return (decimal)price;
            }
        }
        public string BackgroundColor
        {
            get
            {
                if (kolvo == 0) return "#808080"; // Серый если нет на складе
                if (Sale > 15) return "#008080"; // Бирюзовый
                return "#FFFFFF";
            }
        }
        public string PriceDecoration => Sale > 0 ? "Strikethrough" : "None";
        public string VisibilityDiscount => Sale > 0 ? "Visible" : "Collapsed";
    }
}
