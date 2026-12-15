public static class Globals
{
    public static string dbConnectionString()
    {
        return "server=mysql38.unoeuro.com;port=3306;user=lcvinderup_dk;password=3EEynn23B4eDyhDghByb;database=lcvinderup_dk_db;allowpublicKeyretrieval=true";
    }

    public static string imageFilesPath()
    {
        string webFolder = Path.Combine(Directory.GetCurrentDirectory(), "website", "images");
        webFolder = webFolder.Replace(@"api\", "");

        #if DEBUG
            webFolder = @"C:\git\CurlyBracketsInnovation\LionsOrderSystem\website\images";
        #endif

        return webFolder;
    }

    public static string templateFilesPath()
    {
        string webFolder = Path.Combine(Directory.GetCurrentDirectory(), "Reports");

        #if DEBUG
            webFolder = @"C:\git\CurlyBracketsInnovation\LionsOrderSystemWebApi\WebApi\Reports\";
        #endif

        return webFolder;
    }
}
