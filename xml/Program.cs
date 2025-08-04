

using xml;

var  ogrenciler = new List<Ogrenciler>
{
    new Ogrenciler{StudentId = "1", StudentName = "Ali" , ClassId = 1},
    new Ogrenciler{StudentId = "2", StudentName = "Ayşe" , ClassId = 2},
    new Ogrenciler{StudentId = "3" , StudentName = "Mehmet" , ClassId = 1}
};

var siniflar = new List<Siniflar>
{
    new Siniflar{ClassId = 1 , ClassName = "Matematik"},
    new Siniflar{ClassId = 2 , ClassName = "Türkçe"},
    new Siniflar{ClassId = 3 , ClassName = "Kimya"}
};

var sonuc = from sinif in siniflar
            join ogrenci in ogrenciler
            on sinif.ClassId equals ogrenci.ClassId into ogrenciGrubu
            select new
            {
                SinifAdi = sinif.ClassName,
                Ogrenciler = ogrenciGrubu
            };
foreach (var item in sonuc)
{
    Console.WriteLine("Sınıf:" + item.SinifAdi);
    foreach (var ogrenci in item.Ogrenciler)
    {
        Console.WriteLine("   Ögrenci:   " + ogrenci.StudentName);
    }
}