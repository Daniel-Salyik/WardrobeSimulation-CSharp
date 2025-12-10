using System;
using Codecool.Wardrobe.Clothing;

namespace Codecool.Wardrobe
{
    public class PantHanger : IHanger<Clothes>
    {
        private Clothes _upperPart;
        private Clothes _lowerPart;
        public void Put(Clothes item)
        {
            if (item is UpperClothes && HasSlotFor(item.Type))
            {
                _upperPart = item;
            }
            else if(item is LowerClothes && HasSlotFor(item.Type))
            {
                _lowerPart = item;
            }
            else
            {
                throw new ArgumentOutOfRangeException($"No space for another {item.Type}");
                // Using ArgumentOutOfRangeException to match test requirements,
                // although InvalidOperationException might be more semantically appropriate

            }
        }

        public Clothes TakeOff()
        {
            if (_upperPart != null)
            {
                var dress = _upperPart;
                _upperPart = null;
                return dress;
            } else if (_upperPart == null && _lowerPart != null)
            {
                var dress = _lowerPart;
                _lowerPart = null;
                return dress;
            }

            return null;
        }

        public Clothes TakeOff(Guid id)
        {
            if (_upperPart != null && id == _upperPart.Id)
            {
                var dress = _upperPart;
                _upperPart = null;
                return dress;
            } else if (_upperPart == null && _lowerPart != null && id == _lowerPart.Id)
            {
                var dress = _lowerPart;
                _lowerPart = null;
                return dress;
            }
            return null;
        }

        public bool HasSlotFor(ClothesType type)
        {
            if ((type is ClothesType.Blouse || type is ClothesType.Shirt) && _upperPart == null)
            {
                return true;
            } else if ((type is ClothesType.Skirt || type is ClothesType.Trousers) && _lowerPart == null)
            {
                return true;
            }
            return false;
        }
    }
}
