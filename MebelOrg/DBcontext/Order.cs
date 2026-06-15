using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MebelOrg.DBcontext
{
    public partial class Zakaz
    {
        // Правильная цепочка: Пункт -> Улица -> Город
        public string FullAddress
        {
            get
            {
                // Проверяем всю цепочку на null, чтобы программа не вылетала
                var city = Pynkt_vidachi?.Street?.City?.name_city;
                var street = Pynkt_vidachi?.Street?.name_street;
                var house = Pynkt_vidachi?.number_street;

                return $"{city}, {street}, д.{house}";
            }
        }

        public string StatusName => Status?.name_status ?? "Не задан";
    }
}
