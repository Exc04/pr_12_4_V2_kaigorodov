using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace prakt_12_4_Kaigorodov
{
    class Flower
    {
        string name;
        string type;
        string shade;
        string country;
        double price;
        int stemLength;

        public Flower(string name, string type, string shade, string country, double price, int stemLength)
        {
            this.name = name;
            this.type = type;
            this.shade = shade;
            this.country = country;
            this.price = price;
            this.stemLength = stemLength;
        }

        public string Name { get { return name; } }
        public double Price { get { return price; } }

        public string GetFlowerInfo()
        {
            return $"Название: {name}\nТип: {type}\nОттенок: {shade}\nСтрана: {country}\nЦена: {price} руб\nДлина стебля: {stemLength} см";
        }

        public void CalculateBouquetCost(int count, out double total)
        {
            total = price * count;
        }

        public string GetStemLengthCategory()
        {
            if (stemLength < 30) return "Короткий";
            if (stemLength <= 60) return "Средний";
            return "Длинный";
        }

        public string GetPriceCategory()
        {
            if (price < 100) return "Бюджетный";
            if (price <= 300) return "Стандартный";
            return "Премиум";
        }

        public override string ToString()
        {
            return name;
        }
    }
}
