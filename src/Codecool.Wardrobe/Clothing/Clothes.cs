using System;

namespace Codecool.Wardrobe.Clothing
{
    public class Clothes
    {
        public Guid Id { get; }
        public string BrandName { get;}
        public ClothesType Type { get; protected set; }

        public Clothes(string brandName)
        {
            Id = Guid.NewGuid();
            BrandName = brandName;
        }
    }
}
