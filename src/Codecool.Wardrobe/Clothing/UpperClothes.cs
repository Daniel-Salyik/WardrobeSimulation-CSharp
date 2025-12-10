using System;

namespace Codecool.Wardrobe.Clothing
{
    public class UpperClothes : Clothes
    {
        public UpperClothes(string brandName, ClothesType type) : base(brandName)
        {
            if (type != ClothesType.Blouse && type != ClothesType.Shirt)
            {
                throw new ArgumentException($"UpperClothes can only be created with {ClothesType.Blouse} and {ClothesType.Shirt}");
            }

            Type = type;
        }
    }
}
