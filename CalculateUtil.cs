using DemEkz1_First_try.Database;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DemEkz1_First_try.Util
{
    public class CalculateUtil
    {
        public static long CalculateQuantityOfMaterial(
            long tipProduckciaId,
            long tipMaterialaId,
            ulong quantityOfNeededProducts,
            float a,
            float b
        ) { 
            try
            {
                if (a < 0) 
                    throw new ArgumentException("Параметр 'a' должен быть больше нуля");
                if (b < 0)
                    throw new ArgumentException("Параметр 'b' должен быть больше нуля");

                if (quantityOfNeededProducts < 1)
                {
                    throw new ArgumentException("Параметр количества производимой продукции не может быть меньше единицы");
                }

                using (DemEkz1_ViPKSEntities Context = new DemEkz1_ViPKSEntities())
                {
                    TipProducta tipProducta = Context.TipProducta.Where(e => e.Id == tipProduckciaId).First();
                    TipMateriala tipMateriala = Context.TipMateriala.Where(e => e.Id == tipMaterialaId).First();

                    if (tipProducta == null)
                    {
                        throw new Exception("Сущность 'Тип продукта' по указанному ID не существует");
                    }

                    if (tipMateriala == null)
                    {
                        throw new Exception("Сущность 'Тип материала' по указанному ID не существует");
                    }

                    return (long) Math.Ceiling(
                        (a * b * tipProducta.KoeffTipaProdukcii) / ((float) tipMateriala.PercentBraka / 100.0)
                    );
                }
            }
            catch ( Exception ex) { 
                Console.WriteLine( ex.Message );
            }

            return -1L;
        }
    }
}
