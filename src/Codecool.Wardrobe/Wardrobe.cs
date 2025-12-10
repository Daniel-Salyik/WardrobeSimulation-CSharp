using System;
using System.Collections.Generic;
using System.Linq;
using Codecool.Wardrobe.Clothing;

namespace Codecool.Wardrobe
{
    public class Wardrobe
    {
        public int Limit { get; }

        private List<IHanger<Clothes>> _hangers = new ();
        public Wardrobe(int limit)
        {
            if (limit > 120)
            {
                throw new ArgumentOutOfRangeException(nameof(limit), "Maximum limit is 120.");
            }
            Limit = limit;
        }

        public void Put(IHanger<Clothes> hanger)
        {
            if (Count == Limit)
            {
                throw new ArgumentOutOfRangeException(paramName: Limit.ToString(), "The wardrobe currently is full.");
            }
            _hangers.Add(hanger);
            
        }

        public IHanger<Clothes> GetHanger(ClothesType type)
        {
            var hanger = _hangers.FirstOrDefault(hanger => hanger.HasSlotFor(type));
            if (hanger == null)
            {
                throw new InvalidOperationException("No empty hangers for your clothes");
            }

            _hangers.Remove(hanger);
            return hanger;
        }

        public Clothes GetClothes(Guid clothesId)
        {
            Clothes clothes;
            foreach (var hanger in _hangers)
            {
                clothes = hanger.TakeOff(clothesId);
                if (clothes != null)
                {
                    return clothes;
                } 
               
            } throw new InvalidOperationException("Clothes not found.");
        }

        public int Count => _hangers.Count;
    }
}
