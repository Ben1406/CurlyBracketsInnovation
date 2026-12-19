public static class Globals
{
    public static string DbConnectionString()
    {
        return "server=mysql38.unoeuro.com;port=3306;user=lcvinderup_dk;password=3EEynn23B4eDyhDghByb;database=lcvinderup_dk_db;allowpublicKeyretrieval=true";
    }

    public static string ImageFilesPath()
    {
        string webFolder = Path.Combine(Directory.GetCurrentDirectory(), "website", "images");
        webFolder = webFolder.Replace(@"api\", "");

        #if DEBUG
            webFolder = @"C:\git\CurlyBracketsInnovation\LionsOrderSystem\website\images";
        #endif

        return webFolder;
    }
}
