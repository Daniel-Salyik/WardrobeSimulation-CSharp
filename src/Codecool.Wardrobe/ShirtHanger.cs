using System;
using Codecool.Wardrobe.Clothing;

namespace Codecool.Wardrobe
{
    public class ShirtHanger : IHanger<Clothes>
    {
        private Clothes _hanger;

        
        public Clothes TakeOff()
        {
            if (_hanger != null)
            {
                Clothes dress = _hanger;
                _hanger = null;
                return dress;
            }
            return null;
        }

        public Clothes TakeOff(Guid id)
        {
            if (_hanger != null && _hanger.Id == id)
            {
                Clothes dress = _hanger;
                _hanger = null;
                return dress;
            }
            return null;
        }

        public void Put(Clothes item)
        {
            if (!HasSlotFor(item.Type))
            {
                throw new ArgumentOutOfRangeException();
            }
            _hanger = item;

        }
        public bool HasSlotFor(ClothesType type)
        {
            if (_hanger != null)
            {
                return false;
            }
            if (type == ClothesType.Blouse || type == ClothesType.Shirt)
            {
                return true;
            }
            return false;
        }
    }
}
