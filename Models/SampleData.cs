namespace PWD.Models
{
    public class SampleData
    {
        public List<Product> Products { get; set; } = new List<Product>()
        {
            new Product{ID=1,Name="Huawia" , Image= "1.jpg",Price=1212,Description="Phone"},
            new Product{ID=2,Name="Shaome" , Image= "4.jpg",Price=454,Description="TV"},
            new Product{ID=3,Name="Nokia" , Image= "3.jpg",Price=23112,Description="SmartPhone"},
            new Product{ID=4,Name="Iphoen" , Image= "1.jpg",Price=454,Description="LTV"},
            new Product{ID=5,Name="LG" , Image= "2.jpg",Price=78787,Description="Watch"},
            new Product{ID=6,Name="Iphoen2" , Image= "4.jpg",Price=65554,Description="Phone"},
            new Product{ID=7,Name="Iphoen3" , Image= "3.jpg",Price=4554,Description="NileSate"},
        };



    }
}
