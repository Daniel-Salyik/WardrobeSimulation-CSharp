using System;

namespace Codecool.Wardrobe.Clothing
{
    public class LowerClothes : Clothes
    {
        public LowerClothes(string brandName, ClothesType type) : base(brandName)
        {
            if (type != ClothesType.Skirt && type != ClothesType.Trousers)
            {
                throw new ArgumentException($"LowerClothes only can be created with {ClothesType.Trousers} and {ClothesType.Skirt}");
            }
            Type = type;
        }
    }
}
