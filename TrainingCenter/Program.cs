using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using TrainingCenter.Data;


//1)
//program başlarken belli konfigürasyonşar yapmalıyız. istediğimzi
//configürasdyonları json dosyasına yazdık
//bunları uygulanması içinde IConfiguration sınıfını kullanılıyourz
//ConfigurationBuilder ile konfigürasyonları adım adım yapıyoruz
//EF'nin herhangi bir DB'e bağlanması için bir adres bilgisine ihtiyacı var: 
//hangi sunucu, hangi veritabanı, hangi kimlik doğrulama.
// Bu bilgiye connection string denir.
//Bu kısım appsetting.json dosyasına eklediğimiz connection string'i alıp pragramda DBConecxt'e verilebilir yapmak için
//Sonraki adımda bunu alıyoruz ve DBContext'te kullanarak DB-program bağlantısını fisiksel oalrak yapılıyor
IConfiguration configuration = new ConfigurationBuilder()
    .SetBasePath(Directory.GetCurrentDirectory())
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
    .Build();
string? connectionString = configuration.GetConnectionString("DefaultConnection");

if (string.IsNullOrEmpty(connectionString))
{
    Console.WriteLine("Connection string bulunamadı");
}
//===========================================================


//2
//burada ise DBContext'in nasıl çalışacağını belirleriz. 
//Nitekim DBCOntext her bri sql provider'a göre farklı ayarlar ister
//EF COre'a gerekli şeyleri ver (configure etmek). Yani DBContext'e DB hakkında bilgi ver (hangi DB, hangi tablolar vs). 
//BU bilgileri DBContext'in  her objesi ayrı ayrı  kullanacak
//hatta UseSqlServer'de diyerek hangi sqlProvider'ı kullanacağını falanda söyliyoruz
var options = new DbContextOptionsBuilder<EFTestAppDBContext>()
    .UseSqlServer(connectionString)
    .Options;


//DBContext't için option ayarladık. Bunu bir DBContext objesi oluşturup kullanıyoruz
using var context = new EFTestAppDBContext(options);



void GetStudentNames()
{
    //query
    var studentsFiltered = context.Students.Where(s=>s.Status=="Active");

    //to list
    var students = studentsFiltered.ToList();

    //iterate
    foreach (var item in studentsFiltered)
    {
        Console.WriteLine(item.StudentId);
    }


    //count students in memory
    Console.WriteLine("number of students: " +students.Count);
}


GetStudentNames();